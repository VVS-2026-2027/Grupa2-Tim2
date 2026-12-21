# Projektni zadatak II – Verifikacija i validacija softvera

**Studentica:** Ajša Brka 
**Grupa:** Grupa 2, Tim 2  
**Projekat:** PametniParkingSistem

## Odabrana metoda

Za analizu je odabrana metoda `Login(LoginViewModel model)` koja se nalazi u klasi `AccountController`, u fajlu `AccountController.cs`.

Metoda je odgovorna za autentikaciju korisnika sistema za pametno parkiranje. Obuhvata validaciju ulaznih podataka, provjeru postojanja korisnika, provjeru statusa korisničkog naloga, autentikaciju i preusmjeravanje korisnika prema njegovoj ulozi.

Metoda je odabrana zbog značaja autentikacije za funkcionisanje sistema, različitih mogućih ishoda izvršavanja i ciklomatske kompleksnosti koja zadovoljava minimalni zahtjev projektnog zadatka.

## 1. McCabe metrika i kontrolni graf

### 1.1. Mjerenje metrika originalne metode

Mjerenje metrika izvršeno je pomoću alata Visual Studio Code Metrics, odabirom opcije Analyze → Calculate Code Metrics → For Solution.

Dobijeni su sljedeći rezultati:

| Metrika | Vrijednost |
|---|---:|
| Maintainability Index | 50 |
| Cyclomatic Complexity | 8 |
| Class Coupling | 12 |
| Lines of Source Code | 54 |
| Lines of Executable Code | 22 |

![Metrike originalne metode](docs/projekat-2/ajsa/01-metrike-original.png)

### 1.2. Kontrolni graf

Kontrolni graf predstavlja moguće tokove izvršavanja metode Login. Čvorovi predstavljaju pojedinačne naredbe, grupe uzastopnih naredbi ili uslove, dok usmjerene grane predstavljaju prelazak između čvorova.

Graf je izrađen pomoću alata draw.io. Naredbe koje se izvršavaju uzastopno, bez dodatnog grananja, grupisane su u zajedničke čvorove. Pozivi drugih metoda posmatrani su kao pojedinačne operacije, bez analiziranja njihove unutrašnje implementacije.

![Kontrolni graf metode Login](docs/projekat-2/ajsa/Login_KontrolniGraf.png)

### 1.3. Izračunavanje ciklomatske kompleksnosti

Na osnovu kontrolnog grafa utvrđene su sljedeće vrijednosti:

- Broj čvorova (N): 19
- Broj grana (E): 25
- Broj povezanih komponenti (P): 1
- Broj čvorova odlučivanja (D): 7

McCabe metrika izračunava se prema formuli:

**V(G) = E − N + 2P**

Uvrštavanjem vrijednosti dobija se:

**V(G) = 25 − 19 + 2 · 1 = 8**

Rezultat je dodatno provjeren korištenjem broja čvorova odlučivanja:

**V(G) = D + 1 = 7 + 1 = 8**

Čvorovi odlučivanja odgovaraju sljedećim uslovima:

| Čvor | Uslov |
|---|---|
| 2 | `!ModelState.IsValid` |
| 4 | `korisnik == null` |
| 5 | `korisnik.StatusNaloga != StatusNaloga.Aktivan` |
| 7 | `result.Succeeded` |
| 8 | `result.IsLockedOut` |
| 9 | `result.IsNotAllowed` |
| 10 | `result.RequiresTwoFactor` |

Oba načina ručnog izračunavanja daju vrijednost 8, koja se podudara s rezultatom dobijenim pomoću alata Visual Studio Code Metrics.

### 1.4. Diskusija o kvalitetu koda

**Cyclomatic Complexity (CC = 8)**

Metoda sadrži sedam čvorova odlučivanja, odnosno osam linearno nezavisnih putanja izvršavanja. Za testiranje baznih putanja potrebno je definisati najmanje osam odgovarajućih testnih scenarija. Povećan broj mogućih tokova izvršavanja povećava zahtjevnost testiranja i održavanja metode.

**Maintainability Index (MI = 50)**

Vrijednost indeksa održivosti pripada zelenoj zoni, što ukazuje na prihvatljivu održivost metode. Ipak, postoji prostor za poboljšanje strukture koda, posebno u dijelovima koji se odnose na ponavljajuće dodavanje poruka o greškama i vraćanje odgovarajućeg pogleda.

**Class Coupling (CCoupling = 12)**

Metoda je povezana s 12 različitih tipova. Zavisnosti od komponenti ASP.NET Core Identity, modela i drugih tipova povećavaju zahtjevnost izolovanog testiranja. Korištenjem dependency injection pristupa i Moq biblioteke moguće je zamijeniti vanjske zavisnosti kontrolisanim testnim objektima.

**Lines of Source Code (54)**

Metoda obuhvata 54 linije izvornog koda. Dio koda odnosi se na ponavljajuće obrasce obrade neuspješnih ishoda autentikacije, što predstavlja potencijalnu mogućnost za refaktoring.

**Lines of Executable Code (22)**

Alat evidentira 22 izvršive linije koda. Razlika između ukupnog broja linija i izvršivih linija proizlazi iz strukture izvornog koda i načina na koji alat klasifikuje izvršive naredbe.

### 1.5. Zaključak analize

Na osnovu dobijenih metrika može se zaključiti da metoda zadovoljava zahtjev minimalne ciklomatske kompleksnosti i ima prihvatljiv indeks održivosti. Postoji prostor za unapređenje organizacije koda, smanjenje ponavljanja i poboljšanje održivosti, uz očuvanje postojećeg ponašanja metode.

## 2. White box testiranje

## 3. Code tuning

## 4. Refaktoring

## 5. Zaključak