# Izvještaj – Projektni zadatak II (Verifikacija i validacija softvera)

* **Ime i prezime studenta:** Amina Kunić
* **Broj indeksa:** 19853
* **Tim / Grupa:** Grupa2, Tim2
* **Analizirana metoda:** RezervacijaController.Moje(string? status)

## 0. Proširenje metode

Nije potrebno: ciklomatska kompleksnost originalne metode je 9 (≥ 7), pa metoda nije mijenjana.

## 1. McCabe metrika i kontrolni graf 

**Početni Git commit hash (baseline):** bcd41f9

### 1.1. Poređenje ručnog proračuna i IDE alata

| Metrika | Ručni proračun | Rezultat IDE alata (Code Metrics) | Napomena / Razlika |
| :--- | :---: | :---: | :--- |
| **Ciklomatska kompleksnost ($V(G)$)** | 9 | 9 | Identično |
| **Broj linija koda (LOC)** | - | 42 | - |
| **Indeks održavanja (MI)** | - | 51 | - |
| **Dubina nasljeđivanja / Coupling** | - | 18 | - |

### 1.2. Kontrolni graf i IDE Code Metrics
* **Rukom nacrtan kontrolni graf (CFG):** 
  ![Kontrolni graf](dodatak_izvjestaju/AminaKunic/01-metrike.png)
* **Screenshot IDE Code Metrics alata:**
  ![Code Metricks](dodatak_izvjestaju/AminaKunic/02-CodeMetricks.png)
* **Raspisane putanje u kontrolom grafu:** 

| Putanja | Čvorovi |
| :---: | :--- |
| P1 | 1-3-18 |
| P2 | 1-2-3-18 |
| P3 | 1-2-4-5-6-18 |
| P4 | 1-2-4-5-7-8-13-15-17-18 |
| P5 | 1-2-4-5-7-8-13-15-16-17-18 |
| P6 | 1-2-4-5-7-8-13-14-17-18 |
| P7 | 1-2-4-5-7-8-9-12-17-18 |
| P8 | 1-2-4-5-7-8-9-10-12-17-18 |
| P9 | 1-2-4-5-7-8-9-10-11-12-17-18 |

### 1.3. Diskusija kvaliteta koda
 **Kratka analiza (maksimalno 3 rečenice):** MI = 51 je u zelenoj zoni, ali CC = 9 znači da je za bazne putanje potrebno najmanje 9 testova. Metoda spaja autorizaciju, dohvat, filtriranje i sortiranje, a filter je dupliran s metodom Index, što otežava održavanje.

---

## 2. White-box testiranje

 **Git commit hash sa implementiranim testovima:** 9f535c3

### 2.1. Primijenjene tehnike i pokrivenost (Code Coverage)

| Tehnika testiranja | Primjenjiva? | Obrazloženje | Naziv unit test metoda (prefiks Moje_) |
| :--- | :---: | :--- | :--- |
| **Statement coverage** | Da | / | Administrator, KorisnikNePostoji, BezFiltera, Otkazane, Zavrsene, AktivneStatusAktivna |
| **Branch (Decision) coverage** | Da | / | prethodni + AktivneStatusOtkazana |
| **Condition coverage** | Da | Uslovi A\|\|B i C\|\|D\|\|E | Administrator, Operater, AktivneStatus* |
| **MCDC coverage** | Da | Svaki uslov samostalno mijenja ishod | A\|\|B: Administrator, Operater, BezFiltera; C\|\|D\|\|E: AktivneStatus* |
| **Multiple condition** | Djelimično | status ima jednu vrijednost, pa C, D, E ne mogu biti istovremeno tačni; zbog kratkog spoja B se ne evaluira kad je A tačan | isti kao MCDC |
| **Loop coverage** | Djelimično | Nema eksplicitne petlje; testirana je LINQ iteracija s 0, 1 i 5 elemenata | PraznaLista, AktivneStatus*, BezFiltera |
| **Data flow coverage** | Da | def-use za status, korisnik, rezervacije | NepoznatStatus, KorisnikNePostoji, BezFiltera |
| **Path coverage** | Da, za 0 ili 1 element | S više elemenata broj putanja kroz lambdu raste s veličinom kolekcije | P1–P9 (tabela 2.2) |

### 2.2. Dizajnirani testni slučajevi (Pregled)

| ID | Naziv unit test metode | Ulaz | Očekivano | Putanja |
| :--- | :--- | :--- | :--- | :--- |
| TC-01 | Moje_Administrator_PreusmjeravaNaIndex | uloga Administrator | Redirect Index | P1 |
| TC-02 | Moje_Operater_PreusmjeravaNaIndex | uloga Operater | Redirect Index | P2 |
| TC-03 | Moje_KorisnikNePostoji_VracaUnauthorized | korisnik null | Unauthorized | P3 |
| TC-04 | Moje_BezFiltera_VracaSveSortiranoOdNajnovije | null | 5,4,3,2,1 | P4 |
| TC-05 | Moje_Otkazane_VracaSamoOtkazane | Otkazane | 5 | P5 |
| TC-06 | Moje_Zavrsene_VracaSamoZavrsene | Zavrsene | 4 | P6 |
| TC-07 | Moje_AktivneStatusAktivna_UkljucujeRezervaciju | Aktivne, Aktivna | 1 | P7 |
| TC-08 | Moje_AktivneStatusProduzena_UkljucujeRezervaciju | Aktivne, Produzena | 1 | P8 |
| TC-09 | Moje_AktivneStatusKreirana_UkljucujeRezervaciju | Aktivne, Kreirana | 1 | P9 |
| TC-10 | Moje_AktivneStatusOtkazana_NeUkljucujeRezervaciju | Aktivne, Otkazana | prazno | P9 (E = false) |
| TC-11 | Moje_PraznaLista_VracaPraznuListu | Aktivne, [] | prazno | 8-12-17 (0 iteracija) |
| TC-12 | Moje_NepoznatStatus_NeFiltriraICuvaStatus | Nepoznat | sve, ViewBag postavljen | P4 |

### 2.3. Dokaz izvršavanja i pokrivenosti
 **Screenshot Test Runner-a i Code Coverage alata:**
  ![Testovi](dodatak_izvjestaju/AminaKunic/03-testovi.png)
  ![Code coverage](dodatak_izvjestaju/AminaKunic/04-CodeCoverage.png)

---

## 3. Code Tuning (Optimizacija performansi)

 **Alat korišten za mjerenje:** BenchmarkDotNet (15 iteracija po 4096 poziva)


### 3.1. Pregled primijenjenih tehnika i rezultata mjerenja

| Faza / Tehnika tuninga | Git Commit Hash | Opis izmjene (1 rečenica) | Vrijeme izvršavanja ($\mu s$ / $ms$) | Alocirana memorija (B / KB) | McCabe ($V(G)$) | Indeks održavanja (MI) |
| :--- | :---: | :--- | :---: | :---: | :---: | :---: |
| **0. Baseline (prije tuninga)** | `bcd41f9` | Početno stanje metode | `27.28 µs` | `21.67 KB` | `9` | `51` |
| **1. Uklanjanje međukoraka ToList()** | `3b6e4f8` | Filtrirana kolekcija se materijalizuje samo jednom, nakon sortiranja. | `26.21 µs` | `17.84 KB` | `9` | `50` |
| **2. Pattern matching** | `abc40f7` | 	Svojstvo StatusRezervacije čita se jednom umjesto do tri puta. | `26.65 µs` | `17.84 KB` | `7` | `51` |
| **3. Switch izraz** | `4afc6e0` | 	Lanac if/else if zamijenjen je switch izrazom. | `26.60 µs` | `17.85 KB` | `4` | `54` |

### 3.2. Diskusija (Performanse vs. Kvalitet koda)
 **Git commit hash sa implementiranim promjenama:** `4afc6e0`
 **Kratka analiza (maksimalno 4 rečenice):** Tuning 1 smanjio je alociranu memoriju s 21.67 KB na 17.84 KB (oko 18%) jer se filtrirani podaci više ne kopiraju u međulistu prije sortiranja. Razlike u vremenu (26.21 do 27.28 µs) reda su veličine greške mjerenja, pa se ne može tvrditi da je metoda značajno brža. McCabe je pao s 9 na 7 jer su dva operatora || zamijenjena jednim "or" obrascem, a zatim na 4 jer alat grane switch izraza ne broji kao zasebne if odluke, iako se ponašanje metode nije promijenilo. MI je porastao s 51 na 54 uglavnom zbog kraćeg i jednostavnijeg koda u verziji sa switch izrazom.

---

## 4. Refaktoring

 **Finalni Git commit hash (nakon refaktoringa):** 26b3a81

### 4.1. Pregled refaktoring koraka po checklisti

| Redni br. | Naziv refaktoring tehnike | Stavka iz checkliste (Predavanje 8-1) | Kratki opis promjene u kodu |
| :---: | :--- | :--- | :--- |
| **1.** | `Replace Magic Number with Named Constant` | `Data Level: Replace a magic number with a named constant` | `Uvedene konstante za uloge, filtere i naslov` |
| **2.** | `Move Boolean Expression into Function` | `Statement Level: Move a complex boolean expression into a well-named boolean function` | `Izdvojeni uslovi u JeOsoblje() i JeUToku()` |
| **3.** | `Extract Routine` | `Routine Level: Extract a routine` | `Filtriranje i sortiranje izdvojeni u FiltrirajPoStatusu() i FiltrirajISortiraj()` |

### 4.2. Poređenje metrika (Poslije tuninga vs. Poslije refaktoringa)

| Metrika (Code Metrics) | Poslije Code Tuninga (Faza 3) | Poslije Refaktoringa (Faza 4) | Promjena ($\Delta$) |
| :--- | :---: | :---: | :---: |
| **Ciklomatska kompleksnost ($V(G)$)** | `4` | `3` | `-1` |
| **Broj linija koda (LOC)** | `34` | `19` | `-15` |
| **Indeks održavanja (MI)** | `54` | `62` | `+8` |

 **Screenshot finalnog stanja Code Metrics alata:**
   ![Metrike nakon refaktoringa](dodatak_izvjestaju/AminaKunic/08-refaktoringCodeMetricks.png)

### 4.3. Zaključak o refaktoringu
 **Kratka analiza (maksimalno 3 rečenice):** Metoda je postala čitljivija jer sada opisuje samo tok izvršavanja, a detalji filtriranja i provjere uloga nalaze se u jasno imenovanim metodama. CC je pao s 4 na 3, LOC s 34 na 19, Class Coupling s 19 na 14, a MI porastao s 54 na 62. Logika nije nestala nego je raspoređena u manje cjeline, a sva 32 regresijska testa potvrđuju da je ponašanje ostalo isto.
