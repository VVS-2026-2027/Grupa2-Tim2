# Izvještaj – Projektni zadatak II (Verifikacija i validacija softvera)

* **Ime i prezime studenta:** Samra Salkica
* **Broj indeksa:** 19932
* **Tim / Grupa:** Grupa2, Tim2
* **Analizirana metoda:** `RezervacijaController.DeleteConfirmed(int id)`

---

## 0. Proširenje metode

Nije potrebno: ciklomatska kompleksnost originalne metode je 10 (≥ 7), pa metoda nije mijenjana.

## 1. McCabe metrika i kontrolni graf

**Početni Git commit hash (baseline):** `bcd41f9`

### 1.1. Poređenje ručnog proračuna i IDE alata

| Metrika | Ručni proračun | Rezultat IDE alata (Code Metrics) | Napomena / Razlika |
| :--- | :---: | :---: | :--- |
| **Ciklomatska kompleksnost ($V(G)$)** | 10 | 10 | Identično |
| **Broj linija koda (LOC)** | - | 53 (izvršnih 19) | - |
| **Indeks održavanja (MI)** | - | 50 | - |
| **Dubina nasljeđivanja / Coupling** | - | Coupling 21 | Dubina nasljeđivanja se ne računa za metodu |

### 1.2. Kontrolni graf i IDE Code Metrics
* **Kontrolni graf (CFG):**
  ![Kontrolni graf](dodatak_izvjestaju/SamraSalkica/00-cfg.png)

  V(G) = E − N + 2 = 28 − 20 + 2 = 10, a preko odluka: 9 + 1 = 10

* **Screenshot IDE Code Metrics alata:**
  ![Code Metrics](dodatak_izvjestaju/SamraSalkica/01-metrike-original.png)
* **Raspisane putanje u kontrolnom grafu:**

| Putanja | Čvorovi |
| :---: | :--- |
| P1 | 1-2-3-20 |
| P2 | 1-2-4-5-6-7-9-20 |
| P3 | 1-2-4-5-6-7-8-9-20 |
| P4 | 1-2-4-5-6-7-8-10-11-13-14-16-17-19-20 |
| P5 | 1-2-4-5-6-7-8-10-11-12-13-14-16-17-19-20 |
| P6 | 1-2-4-5-6-7-8-10-11-13-14-15-16-17-19-20 |
| P7 | 1-2-4-10-11-13-14-16-18-20 |
| P8 | 1-2-4-5-10-11-13-14-16-17-18-20 |

### 1.3. Diskusija kvaliteta koda
 **Kratka analiza (maksimalno 3 rečenice):** CC od 10 je na gornjoj granici preporučene vrijednosti, a MI od 50 je u zelenoj zoni Visual Studija, pa je metoda još održiva, ali na granici. Metoda sama radi previše stvari: provjerava prava, otkazuje rezervaciju, refundira plaćanje, šalje email i bira stranicu za preusmjeravanje. Uloga se provjerava dvaput, što povećava složenost, a coupling od 21 pokazuje da metoda zavisi od mnogo drugih tipova.

---

## 2. White-box testiranje

 **Git commit hash sa implementiranim testovima:** `be5f794` (komentari iznad testova dopunjeni u `7762bb1`)

### 2.1. Primijenjene tehnike i pokrivenost (Code Coverage)

| Tehnika testiranja | Primjenjiva? (Da/Ne) | Obrazloženje (ako nije primjenjiva) | Naziv unit test metoda u kodu |
| :--- | :---: | :--- | :---: |
| **Statement coverage** | Da | / | TC-01 do TC-08 |
| **Branch (Decision) coverage** | Da | / (9 odluka, svaka tačna i netačna) | TC-01 do TC-08 |
| **Condition coverage** | Da | / (tri složena uslova s `&&` i `\|\|`) | TC-02, TC-03, TC-04, TC-07, TC-08 |
| **MCDC coverage** | Da | / (zbog kratkog spajanja za svaki uslov su dovoljne 3 kombinacije) | TC-02, TC-03, TC-04, TC-07, TC-08 |
| **Loop coverage** | Ne | Metoda nema petlji | / |
| **Data flow coverage** | Da | / (def-use parovi za `korisnik` i `placanje`) | TC-02, TC-03, TC-04, TC-05 |
| **Path coverage** | Da | / (testirano je 8 izvodivih baznih putanja) | TC-01 do TC-08 |

### 2.2. Dizajnirani testni slučajevi (Pregled)

| ID testa | Naziv unit test metode u kodu | Ulazni parametri | Očekivani izlaz / ponašanje | Koju granu / putanju pokriva (čvorovi sa CFG-a) |
| :--- | :--- | :--- | :--- | :--- |
| **TC-01** | `DeleteConfirmed_NemaRezervacije_VracaNotFound` | id = 99 | NotFoundResult, ništa se ne snima | P1 |
| **TC-02** | `DeleteConfirmed_KorisnikNull_VracaForbid` | korisnik = null | ForbidResult, ništa se ne snima | P2 |
| **TC-03** | `DeleteConfirmed_TudjaRezervacija_VracaForbid` | rezervacija drugog korisnika | ForbidResult, ništa se ne snima | P3 |
| **TC-04** | `DeleteConfirmed_VlasnikBezPlacanjaIEmaila_VracaMoje` | vlasnik, bez plaćanja, prazan email | Rezervacija snimljena jednom, redirect na `Moje` | P4 |
| **TC-05** | `DeleteConfirmed_PostojiPlacanje_RefundiraPlacanje` | vlasnik, postoji plaćanje | Status plaćanja `Refundirano`, snimljeno jednom | P5 |
| **TC-06** | `DeleteConfirmed_PostojiEmail_SaljeEmail` | vlasnik, email `samra@test.ba` | Email poslan jednom | P6 |
| **TC-07** | `DeleteConfirmed_Administrator_VracaIndex` | uloga Administrator | Rezervacija snimljena jednom, redirect na `Index` | P7 |
| **TC-08** | `DeleteConfirmed_Operater_VracaIndex` | uloga Operater | Rezervacija snimljena jednom, redirect na `Index` | P8 |

**Zašto 8 testova, a V(G) = 10:** uloga korisnika se provjerava na dva mjesta, u čvorovima 4-5 i 16-17, a između njih se ne mijenja. Ko na početku nije ni administrator ni operater, ne može to biti ni na kraju, i obrnuto, pa neke putanje iz grafa nisu izvodive. Zato je nezavisnih izvodivih putanja 8, a testovi ipak pokrivaju oba ishoda svih 9 odluka.

### 2.3. Dokaz izvršavanja i pokrivenosti
 **Screenshot Test Runner-a i Code Coverage alata:**
  ![Testovi](dodatak_izvjestaju/SamraSalkica/02-whitebox-testovi.png)
  ![Coverage](dodatak_izvjestaju/SamraSalkica/03-coverage.png)

  Mjereno samo sa 8 white-box testova. Procenat za cijeli `RezervacijaController` je nizak jer se testira jedna njegova metoda, a sama `DeleteConfirmed` je pokrivena u potpunosti (plave oznake uz lijevu ivicu koda):

  ![Pokrivenost metode, prvi dio](dodatak_izvjestaju/SamraSalkica/04-pokrivenost-metode-1.png)
  ![Pokrivenost metode, drugi dio](dodatak_izvjestaju/SamraSalkica/04-pokrivenost-metode-2.png)

---

## 3. Code Tuning (Optimizacija performansi)

 **Alat korišten za mjerenje:** `Stopwatch` i `GC.GetTotalAllocatedBytes` u testu `Benchmark_DeleteConfirmedTests` (Release), 20 krugova × 5000 poziva, odnosno 100000 poziva po verziji. U tabeli su medijani za scenario u kojem vlasnik otkazuje rezervaciju s plaćanjem i emailom. U vrijeme i memoriju ulaze i mock objekti, isto za sve verzije.

### 3.1. Pregled primijenjenih tehnika i rezultata mjerenja

| Faza / Tehnika tuninga | Git Commit Hash | Opis izmjene (1 rečenica) | Vrijeme izvršavanja ($\mu s$ / $ms$) | Alocirana memorija (B / KB) | McCabe ($V(G)$) | Indeks održavanja (MI) |
| :--- | :---: | :--- | :---: | :---: | :---: | :---: |
| **0. Baseline (prije tuninga)** | `bcd41f9` | Početno stanje metode | 42,12 µs | 7180 B | 10 | 50 |
| **1. Uklanjanje ponovljene provjere** | `7762bb1` | `DeleteConfirmed1`: uloga se provjerava jednom i čuva u varijabli `jeOsoblje`. | 45,04 µs | 7100 B | 9 | 51 |
| **2. Lokalna varijabla** | `7762bb1` | `DeleteConfirmed2`: `EmailZaObavijest` se čita jednom u varijablu `email`. | 42,45 µs | 7100 B | 9 | 51 |
| **3. Spajanje stringova bez interpolacije** | `7762bb1` | `DeleteConfirmed3`: tekst emaila se sastavlja sa `string.Concat`. | 42,61 µs | 7348 B | 9 | 50 |

![Benchmark](dodatak_izvjestaju/SamraSalkica/05-benchmark.png)
![Code Metrics poslije tuninga](dodatak_izvjestaju/SamraSalkica/06-metrike-tuning.png)

### 3.2. Diskusija (Performanse vs. Kvalitet koda)
 **Git commit hash sa implementiranim promjenama:** `7762bb1` (benchmark: `afbac98`)
 **Kratka analiza (maksimalno 4 rečenice):** Tuning nije dao ubrzanje: original traje 42,12 µs, a verzija 3 traje 42,61 µs, pa su razlike male i vjerovatno su posljedica šuma u mjerenju. Prve dvije verzije troše 80 B manje jer se uloga provjerava jednom, dok `string.Concat` troši 168 B više od originala jer se za datume i iznos prave dodatni stringovi. CC je pao sa 10 na 9, a MI je ostao skoro isti (50 do 51). Najkorisnija je prva izmjena, jer uz nešto manje memorije uklanja i ponovljeni uslov.

---

## 4. Refaktoring

 **Finalni Git commit hash (nakon refaktoringa):** `afbac98`

### 4.1. Pregled refaktoring koraka po checklisti

| Redni br. | Naziv refaktoring tehnike | Stavka iz checkliste (Predavanje 8-1) | Kratki opis promjene u kodu |
| :---: | :--- | :--- | :--- |
| **1.** | Extract Method | Slajd 24, Routine Level: *Extract a routine* | Provjera prava, refundiranje i slanje emaila izdvojeni su u `SmijeOtkazatiAsync`, `RefundirajPlacanjeAsync` i `PosaljiEmailOOtkazivanjuAsync`. |
| **2.** | Decompose Conditional | Slajd 21, Statement Level: *Move a complex boolean expression into a well-named boolean function* | Uslov za uloge je izdvojen u metodu `JeOsoblje()`. |
| **3.** | Replace Magic Number with Constant (string literali) | Slajd 18, Data Level: *Replace a magic number with a named constant* | `"Administrator"` i `"Operater"` zamijenjeni su konstantama `UlogaAdministrator` i `UlogaOperater`. |

### 4.2. Poređenje metrika (Poslije tuninga vs. Poslije refaktoringa)

| Metrika (Code Metrics) | Poslije Code Tuninga (Faza 3) | Poslije Refaktoringa (Faza 4) | Promjena ($\Delta$) |
| :--- | :---: | :---: | :---: |
| **Ciklomatska kompleksnost ($V(G)$)** | 9 | 4 | -5 |
| **Broj linija koda (LOC)** | 57 | 18 | -39 |
| **Indeks održavanja (MI)** | 50 | 61 | +11 |
| **Class Coupling** | 19 | 11 | -8 |

 **Metrike izdvojenih metoda:** `JeOsoblje` (CC 2, MI 90), `SmijeOtkazatiAsync` (CC 3, MI 75), `RefundirajPlacanjeAsync` (CC 2, MI 74), `PosaljiEmailOOtkazivanjuAsync` (CC 2, MI 73).

 **Screenshot finalnog stanja Code Metrics alata:**
  ![Code Metrics](dodatak_izvjestaju/SamraSalkica/08-metrike-refaktoring.png)

 **Regresijski testovi:** `Regresija_DeleteConfirmedTests` kroz 8 slučajeva poredi tri tuning verzije i refaktorisanu metodu s originalom. Svih 783 testa u projektu prolazi:
  ![Svi testovi](dodatak_izvjestaju/SamraSalkica/07-svi-testovi.png)

### 4.3. Zaključak o refaktoringu
 **Kratka analiza (maksimalno 3 rečenice):** CC glavne metode je pao sa 9 na 4, a MI je porastao sa 50 na 61, jer metoda sada samo poziva manje metode s jasnim imenima. Složenost nije nestala, nego je raspoređena na metode čiji je CC najviše 3, pa se lakše čitaju i testiraju. Regresijski testovi potvrđuju da je ponašanje ostalo isto kao u originalu.
