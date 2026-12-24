# Izvještaj – Projektni zadatak II (Verifikacija i validacija softvera)

* **Ime i prezime studenta:** Sarah Mrakić
* **Broj indeksa:** 20143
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
 **Kratka analiza (maksimalno 3 rečenice):** CC = 7 je umjerena kompleksnost (ispod preporučenih 10) i znači 7 nezavisnih puteva za testiranje, dok je MI = 41 zelen u Visual Studiju, ali je po pragovima s predavanja (ispod 65) metoda teška za održavanje. Metoda u jednom tijelu spaja dohvat podataka, izračun statistike i provjeru uloga korisnika, a class coupling 25 pokazuje jaku vezanost za modele, servise i Identity. Mnogo `ViewBag` naredbi i magičnih brojeva (3, 5) i naziva uloga otežava čitanje i izmjene.

---

## 2. White-box testiranje

 **Git commit hash sa implementiranim testovima:** 8ae5287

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

 **Alat korišten za mjerenje:** BenchmarkDotNet 0.15.8 s `[MemoryDiagnoser]`, 5 warmup i 15 mjerenih iteracija po 512 poziva, za 100, 1000 i 10000 stavki (`HomeIndexBenchmarks.cs`). U tabeli su vrijednosti za 10000 stavki, jer su mjerenja za 100 i 1000 stavki imala preveliko rasipanje; cijeli ispis je u [05-benchmark.txt](dodatak_izvjestaju/SarahMrakic/05-benchmark.txt).
  ![Rezultati benchmarka](dodatak_izvjestaju/SarahMrakic/05-benchmark.png)

### 3.1. Pregled primijenjenih tehnika i rezultata mjerenja

| Faza / Tehnika tuninga | Git Commit Hash | Opis izmjene (1 rečenica) | Vrijeme izvršavanja ($\mu s$ / $ms$) | Alocirana memorija (B / KB) | McCabe ($V(G)$) | Indeks održavanja (MI) |
| :--- | :---: | :--- | :---: | :---: | :---: | :---: |
| **0. Baseline (prije tuninga)** | bcd41f9 | Početno stanje metode `Index()` | 1291.73 μs | 786.87 KB | 7 | 41 |
| **1. Spajanje petlji (loop jamming)** | 8ae5287 | `Index1`: tri `Count` prolaza kroz rezervacije i `Any`+`Average` kroz recenzije zamijenjeni po jednim prolazom. | 1064.94 μs | 786.71 KB | 12 | 39 |
| **2. Odabir N najnovijih bez sortiranja** | 8ae5287 | `Index2`: `OrderByDescending().Take(N)` zamijenjen metodom `ZadnjihN` koja drži samo N najnovijih stavki. | 807.30 μs | 4.46 KB | 12 | 39 |
| **3. Petlje umjesto LINQ lanaca** | 8ae5287 | `Index3`: `Sum`, `Where().Take()` i `OrderBy().FirstOrDefault()` zamijenjeni petljama s ranim prekidom i linearnim traženjem. | 599.01 μs | 4.01 KB | 21 | 36 |

### 3.2. Diskusija (Performanse vs. Kvalitet koda)
 **Git commit hash sa implementiranim promjenama:** 8ae5287
 **Kratka analiza (maksimalno 4 rečenice):** Vrijeme je palo sa 1291.73 μs na 599.01 μs (oko 54% manje), a memorija sa 786.87 KB na 4.01 KB. Spajanje petlji je skratilo samo vrijeme, dok je memoriju skoro u potpunosti smanjila druga tehnika, jer se više ne sortiraju cijele liste. McCabe je porastao sa 7 na 21 jer svaka petlja, `case` i `if` dodaju tačku odlučivanja koju je LINQ ranije skrivao, pa je prešao granicu od 20 (velika kompleksnost). Indeks održavanja je zato pao sa 41 na 36, a metoda je narasla sa 61 na 101 liniju.

---

## 4. Refaktoring

 **Finalni Git commit hash (nakon refaktoringa):** 8ae5287

### 4.1. Pregled refaktoring koraka po checklisti

| Redni br. | Naziv refaktoring tehnike | Stavka iz checkliste (Predavanje 8-1) | Kratki opis promjene u kodu |
| :---: | :--- | :--- | :--- |
| **1.** | Extract Method | Slajd 24, Routine Level: *Extract a routine* | Statistika i podaci o korisniku izdvojeni u `PopuniStatistikuRecenzija`, `PopuniStatistikuRezervacija`, `PopuniStatistikuSistema` i `PopuniPodatkeKorisnikaAsync`. |
| **2.** | Extract Method (pomoćne računice) | Slajd 24, Routine Level: *Extract a routine* | Petlje izdvojene u `IzracunajUkupnuZaradu`, `PrvaMjestaVanFunkcije` i `NajranijaAktivna`. |
| **3.** | Decompose Conditional | Slajd 21, Statement Level: *Move a complex boolean expression into a well-named boolean function* | Uslov od 4 dijela zamijenjen metodom `JeObicanPrijavljeniKorisnik()`. |
| **4.** | Replace Magic Number with Constant | Slajd 18, Data Level: *Replace a magic number with a named constant* | Uvedene konstante `BrojZadnjihRecenzija`, `BrojStavkiNaPocetnoj`, `UlogaAdministrator` i `UlogaOperater`. |
| **5.** | Guard Clause (rani izlaz) | Slajd 21, Statement Level: *Return as soon as you know the answer* | Umjesto ugniježđenog `if (korisnik != null)`, metoda `PopuniPodatkeKorisnikaAsync` odmah izlazi ako korisnika nema. |

### 4.2. Poređenje metrika (Poslije tuninga vs. Poslije refaktoringa)

| Metrika (Code Metrics) | Poslije Code Tuninga (Faza 3) | Poslije Refaktoringa (Faza 4) | Promjena ($\Delta$) |
| :--- | :---: | :---: | :---: |
| **Ciklomatska kompleksnost ($V(G)$)** | 21 | 2 | -19 |
| **Broj linija koda (LOC)** | 101 | 24 | -77 |
| **Indeks održavanja (MI)** | 36 | 60 | +24 |

 **Screenshot finalnog stanja Code Metrics alata:**
  ![Code Metrics poslije refaktoringa](dodatak_izvjestaju/SarahMrakic/04-CodeMetrics-final.png)

### 4.3. Zaključak o refaktoringu
 **Kratka analiza (maksimalno 3 rečenice):** CC glavne metode je pao sa 21 na 2, a MI porastao sa 36 na 60, jer metoda sada samo poziva manje metode i čita se kao opis koraka. Složenost nije nestala, nego je raspoređena u manje metode koje se lakše razumiju i testiraju. Ponašanje je nepromijenjeno, što potvrđuju regresijski testovi `CodeTuning_HomeIndexTests`.
