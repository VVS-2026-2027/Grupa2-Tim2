# Izvještaj – Projektni zadatak II (Verifikacija i validacija softvera)

* **Ime i prezime studenta:** Ajša Brka
* **Broj indeksa:** 20041
* **Tim / Grupa:** Tim 2 / Grupa 2
* **Analizirana metoda:** `AccountController.Login(LoginViewModel model)`


> **Napomena za studente:** Popunjavajte isključivo polja označena u uglastim zagradama `[...]`. Držite se ograničenja broja rečenica - duži generički tekstovi se neće čitati niti bodovati. Svi dokazi (slike, logovi) moraju biti commitovani u repozitorij u folderu `/dodatak_izvjestaju/ime_studenta`.

---

## 0. Proširenje metode

U slučaju da je kompleksnost odabrane metode manja od 7, potrebno je proširiti i obrazložiti na koji je način to urađeno. Metoda mora da se kompajlira.

Proširenje nije potrebno jer originalna metoda ima ciklomatsku kompleksnost 8.

## 1. McCabe metrika i kontrolni graf

**Početni Git commit hash (baseline):** `bcd41f9`

### 1.1. Poređenje ručnog proračuna i IDE alata

| Metrika | Ručni proračun | Rezultat IDE alata (Code Metrics) | Napomena / Razlika |
| :--- | :---: | :---: | :--- |
| **Ciklomatska kompleksnost ($V(G)$)** | 25 − 19 + 2 = 8 | 8 | Identično; 7 odluka + 1 = 8. |
| **Broj linija koda (LOC)** | - | 54 | - |
| **Indeks održavanja (MI)** | - | 50 | - |
| **Dubina nasljeđivanja / Coupling** | - | 3 (klasa) / 12 (metoda) | - |

### 1.2. Kontrolni graf i IDE Code Metrics
* **Rukom nacrtan kontrolni graf (CFG):**
  ![Kontrolni graf izrađen u draw.io](dodatak_izvjestaju/AjsaBrka/Login_KontrolniGraf.png)
* **Screenshot IDE Code Metrics alata:**
  ![Code Metrics originalne metode](dodatak_izvjestaju/AjsaBrka/01-metrike-original.png)
* **Raspisane putanje u kontrolom grafu:**
  * P1: 1 → 2 → 11 → 19
  * P2: 1 → 2 → 3 → 4 → 12 → 19
  * P3: 1 → 2 → 3 → 4 → 5 → 13 → 19
  * P4: 1 → 2 → 3 → 4 → 5 → 6 → 7 → 14 → 19
  * P5: 1 → 2 → 3 → 4 → 5 → 6 → 7 → 8 → 15 → 19
  * P6: 1 → 2 → 3 → 4 → 5 → 6 → 7 → 8 → 9 → 16 → 19
  * P7: 1 → 2 → 3 → 4 → 5 → 6 → 7 → 8 → 9 → 10 → 17 → 19
  * P8: 1 → 2 → 3 → 4 → 5 → 6 → 7 → 8 → 9 → 10 → 18 → 19

### 1.3. Diskusija kvaliteta koda
 **Kratka analiza (maksimalno 3 rečenice):** Kompleksnost 8 zahtijeva najmanje osam baznih putanja za testiranje metode. MI od 50 ukazuje na prihvatljivu održivost, uz prostor za uklanjanje ponovljene obrade grešaka. Coupling od 12 povećava zahtjevnost izolovanog testiranja, zbog čega su Identity zavisnosti simulirane pomoću Moq biblioteke.

---

## 2. White-box testiranje

 **Git commit hash sa implementiranim testovima:** `2fd6b7c`

### 2.1. Primijenjene tehnike i pokrivenost (Code Coverage)

| Tehnika testiranja | Primjenjiva? (Da/Ne) | Obrazloženje (ako nije primjenjiva) |Naziv unit test metoda u kodu |
| :--- | :---: | :--- | :---: |
| **Statement coverage** | Da | 100% pokrivenost linija | TC-01–TC-10 (nazivi u tabeli 2.2) |
| **Branch (Decision) coverage** | Da | 100% pokrivenost grana | TC-01–TC-10 |
| **Condition coverage** | Da | Svaki od 7 uslova poprima T i F | TC-01–TC-10 |
| **MCDC coverage** | Da | Odluke imaju po jedan uslov; nezavisan utjecaj je obuhvaćen T/F testovima, bez zasebnog mjerenja | TC-01–TC-10 |
| **Loop coverage** | Ne | Metoda ne sadrži petlje | - |
| **Data flow coverage** | Da | Ručna DEF–USE analiza varijabli model, korisnik i result; Moq Verify i Assert.AreSame | TC-01–TC-12, posebno `Login_ValidanModel_ProsljedjujeTacnePodatke` |
| **Path coverage** | Da | 8/8 putanja originalne metode | TC-01–TC-10 |

### 2.2. Dizajnirani testni slučajevi (Pregled)

| ID testa | Naziv unit test metode u kodu | Ulazni parametri | Očekivani izlaz / ponašanje | Koju granu / putanju pokriva (čvorovi sa CFG-a) |
| :--- | :--- | :--- | :--- | :--- |
| **TC-01** | `Login_NevalidanModel_VracaView` | Nevalidan ModelState | View sa istim modelom, bez poziva servisa | P1: 1 → 2 → 11 → 19 |
| **TC-02** | `Login_KorisnikNePostoji_VracaGresku` | Validan model, korisnik = null | View; Neispravan email ili lozinka. | P2: 1 → 2 → 3 → 4 → 12 → 19 |
| **TC-03** | `Login_NeaktivanNalog_VracaGresku` | Validan model, neaktivan korisnik | View; Korisnički nalog nije aktivan. | P3: 1 → 2 → 3 → 4 → 5 → 13 → 19 |
| **TC-04** | `Login_UspjesnaPrijava_PreusmjeravaPoUlozi` | Aktivan administrator, Success | Korisnik/Index | P4: 1 → 2 → 3 → 4 → 5 → 6 → 7 → 14 → 19 |
| **TC-05** | `Login_UspjesnaPrijava_PreusmjeravaPoUlozi` | Aktivan operater, Success | ParkingMjesto/Index | P4 |
| **TC-06** | `Login_UspjesnaPrijava_PreusmjeravaPoUlozi` | Aktivan registrovani korisnik, Success | Home/Index | P4 |
| **TC-07** | `Login_ZakljucanNalog_VracaGresku` | Aktivan korisnik, LockedOut | View; Korisnički nalog je privremeno zaključan. | P5: 1 → 2 → 3 → 4 → 5 → 6 → 7 → 8 → 15 → 19 |
| **TC-08** | `Login_PrijavaNijeDozvoljena_VracaGresku` | Aktivan korisnik, NotAllowed | View; Prijava trenutno nije dozvoljena za ovaj nalog. | P6: 1 → 2 → 3 → 4 → 5 → 6 → 7 → 8 → 9 → 16 → 19 |
| **TC-09** | `Login_PotrebnaDodatnaPotvrda_VracaGresku` | Aktivan korisnik, TwoFactorRequired | View; Za ovaj nalog je potrebna dodatna potvrda prijave. | P7: 1 → 2 → 3 → 4 → 5 → 6 → 7 → 8 → 9 → 10 → 17 → 19 |
| **TC-10** | `Login_NeispravnaLozinka_VracaGresku` | Aktivan korisnik, Failed | View; Neispravan email ili lozinka. | P8: 1 → 2 → 3 → 4 → 5 → 6 → 7 → 8 → 9 → 10 → 18 → 19 |
| **TC-11** | `Login_ValidanModel_ProsljedjujeTacnePodatke` | Validan model, ZapamtiMe = true | Tačan email, lozinka i true proslijeđeni Identity servisu | P4, DEF–USE (1 → 3, 1 → 6) |
| **TC-12** | `Login_ValidanModel_ProsljedjujeTacnePodatke` | Validan model, ZapamtiMe = false | Tačan email, lozinka i false proslijeđeni Identity servisu | P4, DEF–USE (1 → 3, 1 → 6) |

### 2.3. Dokaz izvršavanja i pokrivenosti
 **Screenshot Test Runner-a i Code Coverage alata:**

  12/12 uspješno izvršenih testova; izolovana pokrivenost metode Login: 100% linija i 100% grana.

  ![White-box testovi](dodatak_izvjestaju/AjsaBrka/02-whitebox-testovi.png)

  ![Izolovana pokrivenost Login metode](dodatak_izvjestaju/AjsaBrka/05-whitebox-izolovana-pokrivenost.png)

  [Code Coverage](dodatak_izvjestaju/AjsaBrka/03-whitebox-coverage.png) · [Pokrivenost koda 1](dodatak_izvjestaju/AjsaBrka/04-whitebox-kod-1.png) · [Pokrivenost koda 2](dodatak_izvjestaju/AjsaBrka/04-whitebox-kod-2.png)

---

## 3. Code Tuning (Optimizacija performansi)

 **Alat korišten za mjerenje:** BenchmarkDotNet 0.15.8 (Release, MemoryDiagnoser, Moq; 3 pokretanja, 5 warmup i 15 mjernih iteracija, 524288 poziva po iteraciji). Redoslijed rezultata u tabeli: neispravna lozinka / nevalidan model / uspješna prijava; vrijeme je prosjek u µs, memorija u B.

 [Benchmark rezultati](dodatak_izvjestaju/AjsaBrka/07-codetuning-benchmark-rezultati.png) · [Izvještaj mjerenja](dodatak_izvjestaju/AjsaBrka/PametniParkingSistem.Benchmarks.LoginBenchmarks-report-github.md) · [Code Metrics](dodatak_izvjestaju/AjsaBrka/08-codetuning-code-metrics.png) · [54/54 regresijskih testova](dodatak_izvjestaju/AjsaBrka/06-codetuning-regresijski-testovi.png)


### 3.1. Pregled primijenjenih tehnika i rezultata mjerenja

| Faza / Tehnika tuninga | Git Commit Hash | Opis izmjene (1 rečenica) | Vrijeme izvršavanja ($\mu s$ / $ms$) | Alocirana memorija (B / KB) | McCabe ($V(G)$) | Indeks održavanja (MI) |
| :--- | :---: | :--- | :---: | :---: | :---: | :---: |
| **0. Baseline (prije tuninga)** | `2fd6b7c` | Početno stanje metode | 3.88449 / 0.10172 / 3.20133 | 1152 / 360 / 1120 | 8 | 50 |
| **1. Caching Repeated Expressions (Login1)** | `146749b` | Vrijednost model.Email pohranjena je u lokalnu varijablu email. | 3.35675 / 0.10688 / 2.77212 | 1152 / 360 / 1120 | 8 | 50 |
| **2. Eliminating Redundant Operations (Login2)** | `146749b` | Uz dodatne provjere ponovo se koristi pronađeni korisnik pri autentikaciji, umjesto ponovnog traženja. | 3.28352 / 0.10389 / 2.87102 | 1512 / 360 / 1480 | 10 | 48 |
| **3. Fast Path Optimization (Login3)** | `146749b` | Nevalidan model obrađuje se prije poziva pomoćne asinhrone metode Login3Async. | 3.03051 / 0.09870 / 2.96399 | 1512 / 360 / 1480 | 2 (Login3), 9 (Login3Async) | 82 (Login3), 49 (Login3Async) |

### 3.2. Diskusija (Performanse vs. Kvalitet koda)
 **Git commit hash sa implementiranim promjenama:** `146749b`

 **Kratka analiza (maksimalno 4 rečenice):** Login1 ostvaruje 13,41% kraće prosječno vrijeme uspješne prijave bez povećanja memorije ili kompleksnosti. Login3 je najbrži kod neispravne lozinke (21,98% kraće vrijeme), ali Login2 i Login3 alociraju dodatnih 360 B u scenarijima sa validnim modelom. Dodatne provjere u Login2 povećavaju CC na 10 i smanjuju MI na 48, dok je dio kompleksnosti Login3 prenesen u Login3Async. Zbog simuliranih Identity servisa, varijabilnosti rezultata i upozorenja MinIterationTime, rezultati nisu dokaz produkcijskog ubrzanja.

---

## 4. Refaktoring

 **Finalni Git commit hash (nakon refaktoringa):** `08c6692`

### 4.1. Pregled refaktoring koraka po checklisti

| Redni br. | Naziv refaktoring tehnike | Stavka iz checkliste (Predavanje 8-1) | Kratki opis promjene u kodu |
| :---: | :--- | :--- | :--- |
| **1.** | Rename Variable | Preimenovanje varijable jasnijim nazivom (Data-Level Refactorings) | result je preimenovan u rezultatPrijave (`2facb79`); [66/66 testova](dodatak_izvjestaju/AjsaBrka/09-refaktoring-rename-variable-testovi.png). |
| **2.** | Extract Method | Izdvajanje dijela koda u zasebnu metodu (Routine-Level Refactorings) | Izdvojena metoda ObradiNeuspjesnuPrijavu (`6206640`); [66/66 testova](dodatak_izvjestaju/AjsaBrka/10-refaktoring-extract-method-testovi.png). |
| **3.** | Remove Duplicate Code | Uklanjanje dupliciranog koda iz uslovnih grana (Statement-Level Refactorings) | Objedinjeno dodavanje poruke o grešci i vraćanje pogleda (`97865c5`); [66/66 testova](dodatak_izvjestaju/AjsaBrka/11-refaktoring-remove-duplicated-code-testovi.png). |

### 4.2. Poređenje metrika (Poslije tuninga vs. Poslije refaktoringa)

| Metrika (Code Metrics) | Poslije Code Tuninga (Faza 3) | Poslije Refaktoringa (Faza 4) | Promjena ($\Delta$) |
| :--- | :---: | :---: | :---: |
| **Ciklomatska kompleksnost ($V(G)$)** | 8 (Login1) | 5 (LoginRefactored); pomoćna metoda 4 | −3 (glavna metoda) |
| **Broj linija koda (LOC)** | 56 (Login1) | 39 (LoginRefactored); pomoćna metoda 27 | −17 (glavna metoda) |
| **Indeks održavanja (MI)** | 50 (Login1) | 57 (LoginRefactored); pomoćna metoda 64 | +7 (glavna metoda) |

 **Screenshot finalnog stanja Code Metrics alata:**

  ![Finalne Code Metrics](dodatak_izvjestaju/AjsaBrka/12-refaktoring-code-metrics.png)

  [Završno regresijsko testiranje – 844/844](dodatak_izvjestaju/AjsaBrka/13-zavrsno-regresijsko-testiranje.png)

### 4.3. Zaključak o refaktoringu
 **Kratka analiza (maksimalno 3 rečenice):** Refaktorisanjem verzije Login1 povećan je MI glavne metode sa 50 na 57, uz smanjenje CC sa 8 na 5 i LOC sa 56 na 39. Dio logike izdvojen je u zasebnu metodu, pa ukupan broj odluka ostaje 7, a zbir LOC iznosi 66. Uspješno izvršavanje 66/66 regresijskih testova nakon svakog koraka i 844/844 završnih testova potvrđuje očuvanje ponašanja u testiranim scenarijima.
