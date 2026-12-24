# Izvještaj – Projektni zadatak II (Verifikacija i validacija softvera)

* **Ime i prezime studenta:** Sara Bajrić
* **Broj indeksa:** 19750
* **Tim / Grupa:** Grupa2, Tim2
* **Analizirana metoda:** `RecenzijaController.Create(int, Recenzija)` 


> **Napomena za studente:** Popunjavajte isključivo polja označena u uglastim zagradama `[...]`. Držite se ograničenja broja rečenica - duži generički tekstovi se neće čitati niti bodovati. Svi dokazi (slike, logovi) moraju biti commitovani u repozitorij u folderu `/dodatak_izvjestaju/ime_studenta`.

---

## 0. Proširenje metode

Nije bilo potrebno: ciklomatska kompleksnost originalne metode je 7.

## 1. McCabe metrika i kontrolni graf 

**Početni Git commit hash (baseline):** `bcd41f9`

### 1.1. Poređenje ručnog proračuna i IDE alata

| Metrika | Ručni proračun | Rezultat IDE alata (Code Metrics) | Napomena / Razlika |
| :--- | :---: | :---: | :--- |
| **Ciklomatska kompleksnost ($V(G)$)** | 7 | 7 | Identično |
| **Broj linija koda (LOC)** | - | 46 (izvršnih 23) | - |
| **Indeks održavanja (MI)** | - | 49 | - |
| **Dubina nasljeđivanja / Coupling** | - | Coupling 21 | Dubina nasljeđivanja se ne računa za metodu |

### 1.2. Kontrolni graf i IDE Code Metrics
* **Rukom nacrtan kontrolni graf (CFG):**
  ![CFG](dodatak_izvjestaju/sara_bajric/00-cfg.jpg)

  V(G) = E − N + 2 = 19 − 14 + 2 = 7
* **Screenshot IDE Code Metrics alata:**
  ![Code Metrics](dodatak_izvjestaju/sara_bajric/01-metrike-original.png)
* **Raspisane putanje u kontrolom grafu:** D1-D6 su odluke, E1-E6 rani izlazi, S snimanje, X kraj.
  * P1: D1 → E1 → X
  * P2: D1 → D2 → E2 → X
  * P3: D1 → D2 → D3 → E3 → X
  * P4: D1 → D2 → D3 → D4 → E4 → X
  * P5: D1 → D2 → D3 → D4 → D5 → E5 → X
  * P6: D1 → D2 → D3 → D4 → D5 → D6 → E6 → X
  * P7: D1 → D2 → D3 → D4 → D5 → D6 → S → X

### 1.3. Diskusija kvaliteta koda
 **Kratka analiza (maksimalno 3 rečenice):** MI od 49 je u zelenoj zoni, pa je metoda održiva, a CC od 7 znači da je za bazne putanje dovoljno 7 testova. Coupling od 21 pokazuje zavisnost od mnogo tipova, zbog čega testovi trebaju tri mock objekta. Provjere, validacija i snimanje nalaze se u istoj metodi, što otežava izmjene.

---

## 2. White-box testiranje

 **Git commit hash sa implementiranim testovima:** `3412138`

### 2.1. Primijenjene tehnike i pokrivenost (Code Coverage)

| Tehnika testiranja | Primjenjiva? (Da/Ne) | Obrazloženje (ako nije primjenjiva) |Naziv unit test metoda u kodu |
| :--- | :---: | :--- | :---: |
| **Statement coverage** | Da | / | TC-01 do TC-07 |
| **Branch (Decision) coverage** | Da | / | TC-01 do TC-07 |
| **Condition coverage** | Ne | Nema složenih uslova, svodi se na branch coverage | / |
| **MCDC coverage** | Ne | Nema složenih uslova, svodi se na branch coverage | / |
| **Loop coverage** | Ne | Nema petlji | / |
| **Data flow coverage** | Da | / (korisnik, rezervacija, rezervacijaId, recenzija) | TC-06, TC-07 i ostali |
| **Path coverage** | Da | Nema petlji, postoji tačno 7 putanja | TC-01 do TC-07 |

### 2.2. Dizajnirani testni slučajevi (Pregled)

| ID testa | Naziv unit test metode u kodu | Ulazni parametri | Očekivani izlaz / ponašanje | Koju granu / putanju pokriva (čvorovi sa CFG-a) |
| :--- | :--- | :--- | :--- | :--- |
| **TC-01** | `Create_KorisnikNePostoji_VracaUnauthorized` | korisnik = null | UnauthorizedResult | D1-E1-X |
| **TC-02** | `Create_RezervacijaNePostoji_VracaNotFound` | rezervacijaId = 99 | NotFoundResult | D1-D2-E2-X |
| **TC-03** | `Create_TudjaRezervacija_VracaForbid` | tuđa rezervacija | ForbidResult | D1-D2-D3-E3-X |
| **TC-04** | `Create_RezervacijaNijeZavrsena_PreusmjeravaSGreskom` | status Aktivna | Greška i redirect na detalje | D1-...-D4-E4-X |
| **TC-05** | `Create_RecenzijaVecPostoji_PreusmjeravaSGreskom` | recenzija već postoji | Greška i redirect na detalje | D1-...-D5-E5-X |
| **TC-06** | `Create_NevalidanModel_VracaViewSaIstimModelom` | greška u ModelState | View s istim modelom | D1-...-D6-E6-X |
| **TC-07** | `Create_ValidniPodaci_CuvaRecenzijuIPreusmjerava` | ispravni podaci, Ocjena = 5 | AddAsync jednom, redirect | D1-...-D6-S-X |

### 2.3. Dokaz izvršavanja i pokrivenosti
 **Screenshot Test Runner-a i Code Coverage alata:**
  ![Testovi](dodatak_izvjestaju/sara_bajric/02-whitebox-testovi.png)
  ![Coverage](dodatak_izvjestaju/sara_bajric/03-whitebox-coverage.png)

  `RecenzijaController`: 100% linija i grana (svi testovi projekta).

---

## 3. Code Tuning (Optimizacija performansi)

 **Alat korišten za mjerenje:** BenchmarkDotNet, 3 pokretanja × 15 iteracija × 16384 poziva


### 3.1. Pregled primijenjenih tehnika i rezultata mjerenja

| Faza / Tehnika tuninga | Git Commit Hash | Opis izmjene (1 rečenica) | Vrijeme izvršavanja ($\mu s$ / $ms$) | Alocirana memorija (B / KB) | McCabe ($V(G)$) | Indeks održavanja (MI) |
| :--- | :---: | :--- | :---: | :---: | :---: | :---: |
| **0. Baseline (prije tuninga)** | `bcd41f9` | Početno stanje metode | 4,180 µs | 1,9 KB | 7 | 49 |
| **1. Lokalna varijabla** | `54cf048` | `korisnik.Id` se čita jednom i sprema u varijablu. | 4,179 µs | 1,9 KB | 7 | 49 |
| **2. Izbjegavanje dinamičkog vezivanja** | `54cf048` | `ViewBag` je zamijenjen sa `ViewData`. | 4,106 µs | 1,9 KB | 7 | 49 |
| **3. RouteValueDictionary** | `54cf048` | Anonimni objekat je zamijenjen rječnikom ruta. | 4,631 µs | 2,03 KB | 7 | 49 |

Vrijednosti su za scenario uspješnog dodavanja; svi scenariji:

![Benchmark](dodatak_izvjestaju/sara_bajric/06-benchmark.png)

### 3.2. Diskusija (Performanse vs. Kvalitet koda)
 **Git commit hash sa implementiranim promjenama:** `54cf048`
 **Kratka analiza (maksimalno 4 rečenice):** Razlike u vremenu su unutar greške mjerenja, pa tuning nije dao mjerljivo ubrzanje. Prve dvije tehnike nisu promijenile alokacije, a treća ih je povećala na putanjama s preusmjeravanjem, pa nije zadržana. McCabe metrika i MI nisu se promijenili jer grananje nije mijenjano.

---

## 4. Refaktoring

 **Finalni Git commit hash (nakon refaktoringa):** `54cf048`

### 4.1. Pregled refaktoring koraka po checklisti

| Redni br. | Naziv refaktoring tehnike | Stavka iz checkliste (Predavanje 8-1) | Kratki opis promjene u kodu |
| :---: | :--- | :--- | :--- |
| **1.** | Replace Magic Number (string literali) | Data Level: *Replace a magic number with a named constant* (vrijedi i za string literale); smell: kod je ponovljen | Tekstovi i nazivi su zamijenjeni konstantama, a vraćen je anonimni objekat. |
| **2.** | Replace Expression with Routine | Data Level: *Replace an expression with a routine*; smell: kod je ponovljen | Ponovljeni redirect je izdvojen u `PreusmjeriNaRezervaciju`. |
| **3.** | Extract Routine (Extract Method) | Routine Level: *Extract a routine*; smell: rutina je preduga | Provjere, snimanje i greška izdvojeni su u zasebne metode. |

### 4.2. Poređenje metrika (Poslije tuninga vs. Poslije refaktoringa)

| Metrika (Code Metrics) | Poslije Code Tuninga (Faza 3) | Poslije Refaktoringa (Faza 4) | Promjena ($\Delta$) |
| :--- | :---: | :---: | :---: |
| **Ciklomatska kompleksnost ($V(G)$)** | 7 | 3 | -4 |
| **Broj linija koda (LOC)** | 47 | 18 | -29 |
| **Indeks održavanja (MI)** | 49 | 65 | +16 |

 **Screenshot finalnog stanja Code Metrics alata:**
  ![Code Metrics](dodatak_izvjestaju/sara_bajric/05-code-metrics.png)
  ![Regresijski testovi, 49/49](dodatak_izvjestaju/sara_bajric/04-regresijski-testovi.png)

### 4.3. Zaključak o refaktoringu
 **Kratka analiza (maksimalno 3 rečenice):** Glavna metoda se sada čita kao tri koraka: provjera prava, validacija i snimanje. CC je pao sa 7 na 3, a MI porastao sa 49 na 65. Dio složenosti prešao je u `ProvjeriPravoNaRecenzijuAsync` (CC 6).
