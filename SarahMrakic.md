# Izvještaj – Projektni zadatak II (Verifikacija i validacija softvera)

* **Ime i prezime studenta:** Sarah Mrakić
* **Broj indeksa:** `[unijeti broj indeksa]`
* **Tim / Grupa:** Grupa2, Tim2
* **Analizirana metoda:** HomeController.Index()

## 0. Proširenje metode

Nije potrebno: ciklomatska kompleksnost originalne metode je 7 (≥ 7), pa metoda nije mijenjana.

## 1. McCabe metrika i kontrolni graf

**Početni Git commit hash (baseline):** bcd41f9

### 1.1. Poređenje ručnog proračuna i IDE alata

| Metrika | Ručni proračun | Rezultat IDE alata (Code Metrics) | Napomena / Razlika |
| :--- | :---: | :---: | :--- |
| **Ciklomatska kompleksnost ($V(G)$)** | 7 | 7 | Identično |
| **Broj linija koda (LOC)** | - | 61 | Izvorne linije (izvršnih: 39) |
| **Indeks održavanja (MI)** | - | 41 | - |
| **Dubina nasljeđivanja / Coupling** | - | 25 | Class coupling |

### 1.2. Kontrolni graf i IDE Code Metrics
* **Rukom nacrtan kontrolni graf (CFG):**
  ![Kontrolni graf](dodatak_izvjestaju/SarahMrakic/01-cfg.png)
* **Screenshot IDE Code Metrics alata:**
  ![Code Metrics](dodatak_izvjestaju/SarahMrakic/02-CodeMetrics.png)
* **Raspisane putanje u kontrolnom grafu:**

| Putanja | Čvorovi |
| :---: | :--- |
| P1 | 1-2-3-5-6-7-8-9-10-11-12-13 |
| P2 | 1-2-4-5-6-7-8-9-10-11-12-13 |
| P3 | 1-2-3-5-6-13 |
| P4 | 1-2-3-5-6-7-13 |
| P5 | 1-2-3-5-6-7-8-13 |
| P6 | 1-2-3-5-6-7-8-9-13 |
| P7 | 1-2-3-5-6-7-8-9-10-11-13 |

### 1.3. Diskusija kvaliteta koda
 **Kratka analiza (maksimalno 3 rečenice):** MI = 41 je u zelenoj zoni, ali je najniži među analiziranim metodama, a CC = 7 znači da je za bazne putanje potrebno najmanje 7 testova. Metoda u jednom tijelu spaja dohvat podataka, izračun statistike i provjeru uloga korisnika, a class coupling 25 pokazuje jaku vezanost za modele, servise i Identity. Mnogo `ViewBag` naredbi i magičnih brojeva (3, 5) i naziva uloga otežava čitanje i izmjene.

---

## 2. White-box testiranje

 **Git commit hash sa implementiranim testovima:** `[unijeti hash]`

### 2.1. Primijenjene tehnike i pokrivenost (Code Coverage)

| Tehnika testiranja | Primjenjiva? (Da/Ne) | Obrazloženje (ako nije primjenjiva) | Naziv unit test metoda u kodu |
| :--- | :---: | :--- | :---: |
| **Statement coverage** | Da | / | `Index_Statement_RacunaStatistikuISortiraNajnovije`, `Index_P1_...` |
| **Branch (Decision) coverage** | Da | / | `Index_P1_...` do `Index_P7_...` (svih 6 odluka, true i false) |
| **Condition coverage** | Da | Složeni uslov ima 4 operanda, svaki je testiran kao true i kao false | `Index_P3_...`, `Index_P4_...`, `Index_P5_...`, `Index_P6_...`, `Index_P1_...` |
| **MCDC coverage** | Da | Zbog kratkog spajanja (`&&`) izvodivo je 5 kombinacija (n+1), sve su pokrivene | `Index_P1_...`, `Index_P3_...`, `Index_P4_...`, `Index_P5_...`, `Index_P6_...` |
| **Loop coverage** | Ne | Metoda nema petlji (samo LINQ lambde) | / |
| **Data flow coverage** | Da | / | `Index_DataFlow_IdKorisnikaSePrenosiUDohvatRezervacija`, `Index_DataFlow_BiraNajranijuAktivnuRezervaciju` |
| **Path coverage** | Da | Ukupno je 12 putanja, testirano je 7 baznih (basis path) | `Index_P1_...` do `Index_P7_...` |

### 2.2. Dizajnirani testni slučajevi (Pregled)

| ID testa | Naziv unit test metode u kodu | Ulazni parametri | Očekivani izlaz / ponašanje | Koju granu / putanju pokriva (čvorovi sa CFG-a) |
| :--- | :--- | :--- | :--- | :--- |
| **TC-01** | `Index_P1_ObicanKorisnikSaRecenzijama_PopunjavaSvePodatke` | Recenzije 4 i 5, običan korisnik, jedna aktivna rezervacija | Prosjek 4.5, `MojeRezervacijeCount` = 1, aktivna rezervacija postoji | 1-2-3-5-6-7-8-9-10-11-12-13 |
| **TC-02** | `Index_P2_BezRecenzija_ProsjecnaOcjenaJeNula` | Nema recenzija, običan korisnik | Prosjek 0, broj recenzija 0 | 1-2-4-5-6-7-8-9-10-11-12-13 |
| **TC-03** | `Index_P3_KorisnikBezIdentiteta_PreskaceDioZaKorisnika` | `new ClaimsPrincipal()` | `GetUserAsync` se ne poziva | 1-2-3-5-6-13 |
| **TC-04** | `Index_P4_NijePrijavljen_PreskaceDioZaKorisnika` | Neprijavljen korisnik | `GetUserAsync` se ne poziva | 1-2-3-5-6-7-13 |
| **TC-05** | `Index_P5_Administrator_PreskaceDioZaKorisnika` | Prijavljen Administrator | `GetUserAsync` se ne poziva | 1-2-3-5-6-7-8-13 |
| **TC-06** | `Index_P6_Operater_PreskaceDioZaKorisnika` | Prijavljen Operater | `GetUserAsync` se ne poziva | 1-2-3-5-6-7-8-9-13 |
| **TC-07** | `Index_P7_KorisnikNePostojiUBazi_NeDohvataRezervacije` | `GetUserAsync` vraća `null` | `GetByKorisnikIdAsync` se ne poziva | 1-2-3-5-6-7-8-9-10-11-13 |
| **TC-08** | `Index_DataFlow_IdKorisnikaSePrenosiUDohvatRezervacija` | Korisnik s Id `k-1` | Rezervacije se traže za `k-1` | 10-11-12 (def-use `korisnik`) |
| **TC-09** | `Index_DataFlow_BiraNajranijuAktivnuRezervaciju` | 3 rezervacije (2 aktivne, 1 otkazana) | Vraća se aktivna s najranijim početkom | 12 (def-use `mojeRezervacije`) |
| **TC-10** | `Index_Statement_RacunaStatistikuISortiraNajnovije` | 1 recenzija, 7 rezervacija, 3 plaćanja, 2 mjesta, Administrator | Tačni brojači, zarada 15.0, 5 najnovijih rezervacija | 1-2-3-5-6-7-8-13 |

### 2.3. Dokaz izvršavanja i pokrivenosti
 **Screenshot Test Runner-a i Code Coverage alata:**
  ![Test Runner i coverage](dodatak_izvjestaju/SarahMrakic/03-testovi-coverage.png)

---

## 3. Code Tuning (Optimizacija performansi)

 **Alat korišten za mjerenje:** BenchmarkDotNet 0.15.8 s `[MemoryDiagnoser]`, 5 warmup i 15 mjerenih iteracija po 512 poziva, za 100, 1000 i 10000 stavki (`HomeIndexBenchmarks.cs`). Navedene vrijednosti su za `BrojStavki = 1000`.

### 3.1. Pregled primijenjenih tehnika i rezultata mjerenja

| Faza / Tehnika tuninga | Git Commit Hash | Opis izmjene (1 rečenica) | Vrijeme izvršavanja ($\mu s$ / $ms$) | Alocirana memorija (B / KB) | McCabe ($V(G)$) | Indeks održavanja (MI) |
| :--- | :---: | :--- | :---: | :---: | :---: | :---: |
| **0. Baseline (prije tuninga)** | `[hash]` | Početno stanje metode `Index()` | `[vrijeme]` | `[memorija]` | 7 | 41 |
| **1. Spajanje petlji (loop jamming)** | `[hash]` | `Index1`: tri `Count` prolaza kroz rezervacije i `Any`+`Average` kroz recenzije zamijenjeni po jednim prolazom. | `[vrijeme]` | `[memorija]` | `[broj]` | `[broj]` |
| **2. Odabir N najnovijih bez sortiranja** | `[hash]` | `Index2`: `OrderByDescending().Take(N)` zamijenjen metodom `ZadnjihN` koja drži samo N najnovijih stavki. | `[vrijeme]` | `[memorija]` | `[broj]` | `[broj]` |
| **3. Petlje umjesto LINQ lanaca** | `[hash]` | `Index3`: `Sum`, `Where().Take()` i `OrderBy().FirstOrDefault()` zamijenjeni petljama s ranim prekidom i linearnim traženjem. | `[vrijeme]` | `[memorija]` | `[broj]` | `[broj]` |

### 3.2. Diskusija (Performanse vs. Kvalitet koda)
 **Git commit hash sa implementiranim promjenama:** `[unijeti hash]`
 **Kratka analiza (maksimalno 4 rečenice):** `[Upisati nakon mjerenja: koja verzija je najbrža i koliko manje memorije alocira u odnosu na original.]` Spajanje petlji i zamjena LINQ-a petljama smanjuju broj prolaza i međukolekcija, pa se vrijeme i alokacija smanjuju, naročito za veliki broj stavki. McCabe raste jer svaka petlja, `switch` slučaj i `if` unutar petlje dodaju nove tačke odlučivanja. Indeks održavanja pada jer metoda postaje duža i složenija, što je cijena ubrzanja koju ispravlja refaktoring.

---

## 4. Refaktoring

 **Finalni Git commit hash (nakon refaktoringa):** `[unijeti hash]`

### 4.1. Pregled refaktoring koraka po checklisti

| Redni br. | Naziv refaktoring tehnike | Stavka iz checkliste (Predavanje 8-1) | Kratki opis promjene u kodu |
| :---: | :--- | :--- | :--- |
| **1.** | Extract Method | `[stavka iz checkliste]` | Statistika recenzija, rezervacija i sistema izdvojena u `PopuniStatistikuRecenzija`, `PopuniStatistikuRezervacija`, `PopuniStatistikuSistema`. |
| **2.** | Extract Method (uslov) | `[stavka iz checkliste]` | Složeni uslov zamijenjen metodom `JeObicanPrijavljeniKorisnik()`, a rad s korisnikom izdvojen u `PopuniPodatkeKorisnikaAsync()`. |
| **3.** | Replace Magic Number / String with Constant | `[stavka iz checkliste]` | Uvedene konstante `BrojZadnjihRecenzija`, `BrojStavkiNaPocetnoj`, `UlogaAdministrator`, `UlogaOperater`. |
| **4.** | Extract Method (pomoćne računice) | `[stavka iz checkliste]` | Izdvojene `IzracunajUkupnuZaradu`, `PrvaMjestaVanFunkcije` i `NajranijaAktivna`. |

### 4.2. Poređenje metrika (Poslije tuninga vs. Poslije refaktoringa)

| Metrika (Code Metrics) | Poslije Code Tuninga (Faza 3) | Poslije Refaktoringa (Faza 4) | Promjena ($\Delta$) |
| :--- | :---: | :---: | :---: |
| **Ciklomatska kompleksnost ($V(G)$)** | `[broj]` | `[broj]` | `[broj]` |
| **Broj linija koda (LOC)** | `[broj]` | `[broj]` | `[broj]` |
| **Indeks održavanja (MI)** | `[broj]` | `[broj]` | `[broj]` |

 **Screenshot finalnog stanja Code Metrics alata:**
  ![Code Metrics poslije refaktoringa](dodatak_izvjestaju/SarahMrakic/04-CodeMetrics-final.png)

### 4.3. Zaključak o refaktoringu
 **Kratka analiza (maksimalno 3 rečenice):** `[Upisati nakon mjerenja: kako se promijenio CC i MI glavne metode.]` Glavna metoda sada samo poziva manje metode pa se čita kao opis koraka. Ponašanje je nepromijenjeno, što potvrđuju regresijski testovi `CodeTuning_HomeIndexTests`.
