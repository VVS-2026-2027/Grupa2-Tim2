# Projektni zadatak II – Verifikacija i validacija softvera

**Studentica:** Ajša Brka 
**Grupa:** Grupa 2, Tim 2  
**Projekat:** PametniParkingSistem

## Odabrana metoda

Za analizu je odabrana metoda `Login(LoginViewModel model)` koja se nalazi u klasi `AccountController`, u fajlu `AccountController.cs`.

Metoda je odgovorna za autentikaciju korisnika sistema za pametno parkiranje. Obuhvata validaciju ulaznih podataka, provjeru postojanja korisnika, provjeru statusa korisničkog naloga, autentikaciju i preusmjeravanje korisnika prema njegovoj ulozi.

Metoda je odabrana zbog značaja autentikacije za funkcionisanje sistema, različitih mogućih ishoda izvršavanja i ciklomatske kompleksnosti koja zadovoljava minimalni zahtjev projektnog zadatka.

### Originalni kod metode

```
[HttpPost]
[ValidateAntiForgeryToken]
public async Task<IActionResult> Login(LoginViewModel model)
{
    if (!ModelState.IsValid)
        return View(model);

    var korisnik = await _userManager.FindByEmailAsync(model.Email);

    if (korisnik == null)
    {
        ModelState.AddModelError(string.Empty, "Neispravan email ili lozinka.");
        return View(model);
    }

    if (korisnik.StatusNaloga != StatusNaloga.Aktivan)
    {
        ModelState.AddModelError(string.Empty, "Korisnički nalog nije aktivan.");
        return View(model);
    }

    var result = await _signInManager.PasswordSignInAsync(
        model.Email,
        model.Lozinka,
        model.ZapamtiMe,
        lockoutOnFailure: false
    );

    if (result.Succeeded)
    {
        return RedirectByRole(korisnik);
    }

    if (result.IsLockedOut)
    {
        ModelState.AddModelError(string.Empty, "Korisnički nalog je privremeno zaključan.");
        return View(model);
    }

    if (result.IsNotAllowed)
    {
        ModelState.AddModelError(string.Empty, "Prijava trenutno nije dozvoljena za ovaj nalog.");
        return View(model);
    }

    if (result.RequiresTwoFactor)
    {
        ModelState.AddModelError(string.Empty, "Za ovaj nalog je potrebna dodatna potvrda prijave.");
        return View(model);
    }

    ModelState.AddModelError(string.Empty, "Neispravan email ili lozinka.");
    return View(model);
}
```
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

![Metrike originalne metode](dodatak_izvjestaju/AjsaBrka/01-metrike-original.png)

### 1.2. Kontrolni graf

Kontrolni graf predstavlja moguće tokove izvršavanja metode Login. Čvorovi predstavljaju pojedinačne naredbe, grupe uzastopnih naredbi ili uslove, dok usmjerene grane predstavljaju prelazak između čvorova.

Graf je izrađen pomoću alata draw.io. Naredbe koje se izvršavaju uzastopno, bez dodatnog grananja, grupisane su u zajedničke čvorove. Pozivi drugih metoda posmatrani su kao pojedinačne operacije, bez analiziranja njihove unutrašnje implementacije.

![Kontrolni graf metode Login](dodatak_izvjestaju/AjsaBrka/Login_KontrolniGraf.png)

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

White box testiranje izvršeno je nad originalnom metodom `Login(LoginViewModel model)` klase `AccountController`. Cilj testiranja je provjeriti unutrašnju strukturu metode, moguće tokove izvršavanja, ishode uslova odlučivanja i ispravnost toka podataka.

Za implementaciju testova korišteni su MSTest i Moq. Testovi su smješteni u zasebnu klasu `WhiteBox_LoginTests`, unutar projekta `PametniParkingSistem.Tests.MSTest`.

Vanjske zavisnosti metode, odnosno `UserManager` i `SignInManager`, zamijenjene su mock objektima, čime je omogućeno kontrolisano testiranje različitih scenarija bez pristupa stvarnoj bazi podataka.

### 2.1. Analiza primjenjivosti white box tehnika

| Tehnika | Primjenjivost | Obrazloženje |
|---|---|---|
| Statement Coverage | Da | Metoda sadrži izvršive naredbe koje je potrebno pokriti testovima. |
| Branch Coverage | Da | Metoda sadrži sedam binarnih odluka čije je obje grane potrebno izvršiti. |
| Condition Coverage | Da | Svaki uslov odlučivanja potrebno je evaluirati na true i false. |
| Multiple Condition Coverage | Nije relevantna kao zasebna tehnika | Metoda ne sadrži složene logičke uslove. |
| Path Coverage | Da | Metoda nema petlji, a kontrolni graf sadrži osam normalnih putanja izvršavanja. |
| Loop Testing | Ne | Metoda ne sadrži petlje. |
| Data Flow Testing | Da | Metoda sadrži ulazne podatke i lokalne varijable čije je definicije i upotrebe moguće analizirati. |

U okviru testiranja putanja primijenjen je i Basis Path Coverage, zasnovan na ciklomatskoj kompleksnosti metode.

### 2.2. Identifikacija nezavisnih putanja

Na osnovu prethodno izrađenog kontrolnog grafa i izračunate McCabe metrike, identificirano je osam linearno nezavisnih putanja.

| Putanja | Redoslijed čvorova | Scenario |
|---|---|---|
| P1 | 1–2–11–19 | Nevalidan ulazni model |
| P2 | 1–2–3–4–12–19 | Korisnik ne postoji |
| P3 | 1–2–3–4–5–13–19 | Korisnički nalog nije aktivan |
| P4 | 1–2–3–4–5–6–7–14–19 | Uspješna autentikacija |
| P5 | 1–2–3–4–5–6–7–8–15–19 | Zaključan korisnički nalog |
| P6 | 1–2–3–4–5–6–7–8–9–16–19 | Prijava nije dozvoljena |
| P7 | 1–2–3–4–5–6–7–8–9–10–17–19 | Potrebna dodatna potvrda prijave |
| P8 | 1–2–3–4–5–6–7–8–9–10–18–19 | Neispravna lozinka |

Broj nezavisnih putanja odgovara prethodno izračunatoj ciklomatskoj kompleksnosti V(G) = 8.

### 2.3. Matrica pokrivenosti uslova

Oznaka T predstavlja tačan uslov (true), F netačan uslov (false), dok oznaka – predstavlja uslov koji se ne izvršava na posmatranoj putanji.

| Putanja | Čvor 2 | Čvor 4 | Čvor 5 | Čvor 7 | Čvor 8 | Čvor 9 | Čvor 10 |
|---|---|---|---|---|---|---|---|
| P1 | T | – | – | – | – | – | – |
| P2 | F | T | – | – | – | – | – |
| P3 | F | F | T | – | – | – | – |
| P4 | F | F | F | T | – | – | – |
| P5 | F | F | F | F | T | – | – |
| P6 | F | F | F | F | F | T | – |
| P7 | F | F | F | F | F | F | T |
| P8 | F | F | F | F | F | F | F |

Iz matrice je vidljivo da svaki uslov odlučivanja poprima obje logičke vrijednosti. Time definisane putanje omogućavaju potpunu pokrivenost grana i pojedinačnih uslova posmatranog kontrolnog grafa.

### 2.4. Implementirani testni slučajevi

Testovi su implementirani korištenjem AAA obrasca (Arrange, Act, Assert). Iznad svake testne metode navedene su odgovarajuće white box tehnike i putanja koju test pokriva.

| Testna metoda | Putanja | Broj slučajeva |
|---|---|---:|
| Login_NevalidanModel_VracaView | P1 | 1 |
| Login_KorisnikNePostoji_VracaGresku | P2 | 1 |
| Login_NeaktivanNalog_VracaGresku | P3 | 1 |
| Login_UspjesnaPrijava_PreusmjeravaPoUlozi | P4 | 3 |
| Login_ZakljucanNalog_VracaGresku | P5 | 1 |
| Login_PrijavaNijeDozvoljena_VracaGresku | P6 | 1 |
| Login_PotrebnaDodatnaPotvrda_VracaGresku | P7 | 1 |
| Login_NeispravnaLozinka_VracaGresku | P8 | 1 |
| Login_ValidanModel_ProsljedjujeTacnePodatke | P4, Data Flow | 2 |
| **Ukupno** | | **12** |

Dodatnim data-driven testovima provjereno je preusmjeravanje korisnika prema različitim ulogama, kao i prosljeđivanje obje moguće vrijednosti svojstva `ZapamtiMe`.

### 2.5. Data Flow Testing

Data Flow Testing zasniva se na analizi definicija i upotreba varijabli tokom izvršavanja metode.

Razlikuju se sljedeće oznake:

- DEF – mjesto definicije varijable.
- C-USE – korištenje vrijednosti u izrazu, naredbi ili pozivu metode.
- P-USE – korištenje vrijednosti u uslovu odlučivanja.

U originalnoj metodi analizirane su varijable `model`, `korisnik` i `result`, kao i svojstva ulaznog modela.

| Varijabla | DEF (linija) | USE (linija) | Tip | Putanje |
|---|---:|---:|---|---|
| model | 86 | 89 | C-USE | P1 |
| model.Email | Ulaz | 91 | C-USE | P2–P8 |
| model | 86 | 96 | C-USE | P2 |
| model | 86 | 102 | C-USE | P3 |
| model.Email | Ulaz | 106 | C-USE | P4–P8 |
| model.Lozinka | Ulaz | 107 | C-USE | P4–P8 |
| model.ZapamtiMe | Ulaz | 108 | C-USE | P4–P8 |
| model | 86 | 120 | C-USE | P5 |
| model | 86 | 126 | C-USE | P6 |
| model | 86 | 132 | C-USE | P7 |
| model | 86 | 136 | C-USE | P8 |
| korisnik | 91 | 93 | P-USE | P2–P8 |
| korisnik | 91 | 99 | P-USE | P3–P8 |
| korisnik | 91 | 114 | C-USE | P4 |
| result | 105 | 112 | P-USE | P4–P8 |
| result | 105 | 117 | P-USE | P5–P8 |
| result | 105 | 123 | P-USE | P6–P8 |
| result | 105 | 129 | P-USE | P7–P8 |

Svojstva ulaznog modela posmatraju se kao prethodno definisani podaci, budući da se njihove vrijednosti dodjeljuju izvan analizirane metode.

Ispravnost prosljeđivanja podataka provjerena je pomoću Moq metode `Verify`, kojom je potvrđeno da se odgovarajuće vrijednosti emaila, lozinke i svojstva `ZapamtiMe` prosljeđuju servisima za autentikaciju.

Metodom `Assert.AreSame` dodatno je provjereno vraćanje istog ulaznog modela u slučajevima neuspješne autentikacije.

Analizom testnih putanja utvrđeno je da su obuhvaćene sve navedene upotrebe analiziranih varijabli. Ova analiza predstavlja zasebnu provjeru toka podataka, nezavisno od automatski izmjerene pokrivenosti linija i grana.

### 2.6. Rezultati izvršavanja testova

Kako bi se isključio uticaj prethodno implementiranih testova, izvršeni su isključivo testovi iz klase `WhiteBox_LoginTests`.

Korištena je komanda:

```powershell
dotnet test ".\PametniParkingSistem.Tests.MSTest\PametniParkingSistem.Tests.MSTest.csproj" --filter "FullyQualifiedName~WhiteBox_LoginTests"
```

Dobijeni su sljedeći rezultati:

| Parametar | Rezultat |
|---|---:|
| Ukupan broj testnih slučajeva | 12 |
| Uspješni testovi | 12 |
| Neuspješni testovi | 0 |
| Preskočeni testovi | 0 |
| Procenat uspješnosti | 100% |

![Rezultati izvršavanja white box testova](dodatak_izvjestaju/AjsaBrka/02-whitebox-testovi.png)

### 2.7. Mjerenje pokrivenosti koda

Za analizu pokrivenosti korišteni su Fine Code Coverage i Coverlet.

Inicijalnim mjerenjem pomoću Fine Code Coverage alata utvrđena je potpuna pokrivenost klase `AccountController`, ostvarena postojećim skupom testova.

| Metrika klase AccountController | Rezultat |
|---|---:|
| Pokrivene linije | 125/125 |
| Line Coverage | 100% |
| Pokrivene grane | 122/122 |
| Branch Coverage | 100% |

![Pokrivenost klase AccountController](dodatak_izvjestaju/AjsaBrka/03-whitebox-coverage.png)

Vizuelnim pregledom izvornog koda potvrđena je pokrivenost izvršivih linija originalne metode.

![Pokrivenost prvog dijela metode](dodatak_izvjestaju/AjsaBrka/04-whitebox-kod-1.png)

![Pokrivenost drugog dijela metode](dodatak_izvjestaju/AjsaBrka/04-whitebox-kod-2.png)

Radi preciznog utvrđivanja doprinosa novih white box testova izvršeno je zasebno mjerenje pokrivenosti pomoću sljedeće komande:

```powershell
dotnet test ".\PametniParkingSistem.Tests.MSTest\PametniParkingSistem.Tests.MSTest.csproj" --filter "FullyQualifiedName~WhiteBox_LoginTests" --collect:"XPlat Code Coverage" --results-directory ".\TestResults\WhiteBox"
```

Generisan je izvještaj `coverage.cobertura.xml`, iz kojeg su izdvojene metrike originalne metode `Login`.

Budući da je metoda asinhrona, C# kompajler transformiše njenu implementaciju u state machine, zbog čega je u izvještaju evidentirana kao metoda `MoveNext` unutar generisane klase `AccountController/<Login>d__6`.

Rezultati izolovanog mjerenja:

| Metrika originalne metode Login | Rezultat |
|---|---:|
| Line Coverage | 100% |
| Branch Coverage | 100% |
| Pokrivene bazne putanje | 8/8 |
| Uspješni testni slučajevi | 12/12 |

![Izolovano mjerenje pokrivenosti metode Login](dodatak_izvjestaju/AjsaBrka/05-whitebox-izolovana-pokrivenost.png)

### 2.8. Diskusija i zaključak

Implementacijom white box testova obuhvaćeno je svih osam nezavisnih putanja originalne metode. Izolovanim izvršavanjem novih testova ostvarena je potpuna pokrivenost linija i grana, što potvrđuju rezultati Coverlet izvještaja.

Analizom matrice uslova utvrđeno je da su obuhvaćene obje logičke vrijednosti svakog uslova odlučivanja. Dodatnom Data Flow analizom provjerene su definicije i upotrebe relevantnih varijabli.

Svih 12 testnih slučajeva uspješno je izvršeno bez izmjene originalne metode.

Potpuna pokrivenost koda ne garantuje odsustvo svih mogućih grešaka, ali pruža značajan dokaz da su analizirani tokovi izvršavanja obuhvaćeni testovima.

Implementirani testovi predstavljaju osnovu za regresijsko testiranje optimizovanih i refaktorisanih verzija metode u narednim fazama projektnog zadatka.

## Code tuning – optimizacija metode Login

### 1. Odabir metode za optimizaciju

Za primjenu tehnika optimizacije koda odabrana je metoda
`Login(LoginViewModel model)` klase `AccountController`.

Metoda je odgovorna za validaciju ulaznih podataka,
pronalaženje korisnika, provjeru statusa korisničkog naloga,
autentikaciju i preusmjeravanje korisnika u skladu s njegovom
ulogom.

Odabrana je zbog značaja autentikacije za funkcionisanje
sistema, prisustva više uslovnih grananja i asinhronih
poziva prema Identity servisima.

Originalna metoda Login zadržana je kao referentna
implementacija za poređenje rezultata.

### 2. Primijenjene tehnike optimizacije

#### 2.1. Login1 – Caching Repeated Expressions

Prva optimizacija zasniva se na pohranjivanju vrijednosti
koje se koriste više puta u lokalne varijable.

Cilj ove tehnike je smanjenje ponovljenog pristupa
izrazima i svojstvima objekata, bez promjene funkcionalnog
ponašanja metode.

Optimizovana verzija implementirana je kao metoda Login1.

Očekivani efekti:
- smanjenje redundantnih pristupa podacima;
- očuvanje funkcionalnosti originalne metode;
- minimalan uticaj na kompleksnost koda.

#### 2.2. Login2 – Eliminating Redundant Operations

Druga optimizacija zasniva se na eliminaciji potencijalno
redundantnih operacija prilikom autentikacije korisnika.

Originalna metoda prvo pronalazi korisnika na osnovu
email adrese, a zatim poziva PasswordSignInAsync koristeći
string koji predstavlja korisničko ime.

Optimizovana verzija, kada su ispunjeni odgovarajući
uslovi, koristi overload metode PasswordSignInAsync
koji prima već pronađeni objekat korisnika.

Dodatne provjere omogućavaju zadržavanje originalnog
načina autentikacije kada uslovi za korištenje objekta
korisnika nisu ispunjeni.

Cilj optimizacije je izbjegavanje potencijalno ponovljenog
pronalaženja korisnika.

Optimizovana verzija implementirana je kao metoda Login2.

#### 2.3. Login3 – Fast Path Optimization

Treća optimizacija zasniva se na izdvajanju jednostavnog
scenarija izvršavanja od složenije asinhrone logike.

Provjera validnosti modela izvršava se u ulaznoj metodi
Login3, dok je preostala logika autentikacije izdvojena
u pomoćnu asinhronu metodu Login3Async.

U slučaju nevalidnog modela rezultat se vraća bez
pokretanja asinhrone logike autentikacije.

Cilj ove tehnike je smanjenje dodatnog troška izvršavanja
u jednostavnim scenarijima i razdvajanje brzog puta
izvršavanja od složenije obrade.

### 3. Regresijsko testiranje

Nakon implementacije optimizovanih verzija izvršeno je
regresijsko testiranje radi provjere očuvanja očekivanog
funkcionalnog ponašanja.

Testovi su implementirani korištenjem MSTest frameworka
i Moq biblioteke.

Testirani su različiti scenariji validacije, autentikacije,
statusa korisničkog naloga, korisničkih uloga i odabira
odgovarajućeg overloada metode PasswordSignInAsync.

Rezultati izvršavanja:

| Metrika | Vrijednost |
|---|---:|
| Ukupan broj testova | 54 |
| Uspješni testovi | 54 |
| Neuspješni testovi | 0 |
| Preskočeni testovi | 0 |
| Procenat uspješnosti | 100% |

Rezultati potvrđuju da optimizovane implementacije
zadovoljavaju očekivano ponašanje u obuhvaćenim
testnim scenarijima.

![Rezultati regresijskog testiranja](dodatak_izvjestaju/AjsaBrka/06-codetuning-regresijski-testovi.png)

### 4. Mjerenje performansi

Za mjerenje performansi korišten je BenchmarkDotNet,
verzija 0.15.8.

Kreiran je poseban projekat PametniParkingSistem.Benchmarks
u kojem su implementirana mjerenja originalne i tri
optimizovane verzije metode.

Mjerenja su izvršena u Release konfiguraciji.

#### 4.1. Konfiguracija mjernog okruženja

| Parametar | Vrijednost |
|---|---|
| Operativni sistem | Windows 11 |
| Procesor | Intel Core i7-13620H |
| Fizičke jezgre | 10 |
| Logičke jezgre | 16 |
| .NET SDK | 9.0.313 |
| .NET Runtime | 8.0.26 |
| BenchmarkDotNet | 0.15.8 |
| LaunchCount | 3 |
| WarmupCount | 5 |
| IterationCount | 15 |
| InvocationCount | 524288 |
| Konfiguracija | Release |
| MemoryDiagnoser | Omogućen |

#### 4.2. Scenariji mjerenja

Mjerenja su izvršena za tri scenarija:

1. Neispravna lozinka.
2. Nevalidan model.
3. Uspješna prijava.

Za svaki scenario testirane su metode Login, Login1,
Login2 i Login3, što predstavlja ukupno 12 benchmark
kombinacija.

Originalna metoda Login korištena je kao baseline
za poređenje performansi.

#### 4.3. Rezultati mjerenja vremena izvršavanja

| Scenario | Metoda | Mean (ns) | Error (ns) | StdDev (ns) |
|---|---|---:|---:|---:|
| Neispravna lozinka | Login | 3884.49 | 515.547 | 968.323 |
| Neispravna lozinka | Login1 | 3356.75 | 202.753 | 380.819 |
| Neispravna lozinka | Login2 | 3283.52 | 289.093 | 550.029 |
| Neispravna lozinka | Login3 | 3030.51 | 56.678 | 105.057 |
| Nevalidan model | Login | 101.72 | 1.303 | 2.414 |
| Nevalidan model | Login1 | 106.88 | 2.193 | 4.065 |
| Nevalidan model | Login2 | 103.89 | 1.127 | 2.145 |
| Nevalidan model | Login3 | 98.70 | 2.413 | 4.533 |
| Uspješna prijava | Login | 3201.33 | 477.622 | 885.303 |
| Uspješna prijava | Login1 | 2772.12 | 44.487 | 81.347 |
| Uspješna prijava | Login2 | 2871.02 | 49.111 | 87.296 |
| Uspješna prijava | Login3 | 2963.99 | 61.985 | 114.894 |

#### 4.4. Procentualno poređenje performansi

Procentualno smanjenje vremena izvršavanja izračunato
je prema formuli:

Smanjenje (%) = (T_original - T_optimizovana)
                / T_original * 100

Pozitivna vrijednost označava smanjenje prosječnog
vremena izvršavanja, dok negativna vrijednost označava
povećanje vremena izvršavanja.

| Scenario | Login1 | Login2 | Login3 |
|---|---:|---:|---:|
| Neispravna lozinka | 13.59% | 15.47% | 21.98% |
| Nevalidan model | -5.07% | -2.13% | 2.97% |
| Uspješna prijava | 13.41% | 10.32% | 7.41% |

Kod neispravne lozinke najkraće prosječno vrijeme
izvršavanja ostvarila je metoda Login3.

Kod nevalidnog modela metoda Login3 također ostvaruje
najkraće prosječno vrijeme, ali je razlika relativno
mala u odnosu na varijabilnost mjerenja.

Kod uspješne prijave najkraće prosječno vrijeme
izvršavanja ostvarila je metoda Login1.

#### 4.5. Rezultati mjerenja alocirane memorije

| Metoda | Neispravna lozinka | Nevalidan model | Uspješna prijava |
|---|---:|---:|---:|
| Login | 1152 B | 360 B | 1120 B |
| Login1 | 1152 B | 360 B | 1120 B |
| Login2 | 1512 B | 360 B | 1480 B |
| Login3 | 1512 B | 360 B | 1480 B |

Metoda Login1 zadržava istu količinu alocirane memorije
kao originalna metoda u svim testiranim scenarijima.

Metode Login2 i Login3 alociraju dodatnih 360 bajtova
u scenarijima neispravne lozinke i uspješne prijave.

To predstavlja povećanje alocirane memorije od 31.25%
kod neispravne lozinke i 32.14% kod uspješne prijave.

Rezultati pokazuju da smanjenje vremena izvršavanja
ne mora istovremeno podrazumijevati smanjenje
potrošnje memorije.

![BenchmarkDotNet rezultati](dodatak_izvjestaju/AjsaBrka/07-codetuning-benchmark-rezultati.png)

### 5. Analiza metrika kvaliteta koda

Za analizu kvaliteta izvornog koda korišten je
Visual Studio Code Metrics alat.

Izvršeno je poređenje originalne i optimizovanih
verzija metode.

| Metrika | Login | Login1 | Login2 | Login3 | Login3Async |
|---|---:|---:|---:|---:|---:|
| Maintainability Index | 50 | 50 | 48 | 82 | 49 |
| Cyclomatic Complexity | 8 | 8 | 10 | 2 | 9 |
| Class Coupling | 12 | 11 | 12 | 7 | 11 |
| Lines of Source Code | 54 | 56 | 67 | 10 | 63 |
| Lines of Executable Code | 22 | 23 | 24 | 2 | 23 |

Metrika Depth of Inheritance odnosi se na klase,
a ne na pojedinačne metode. Za AccountController
njena vrijednost iznosi 3.

#### 5.1. Analiza metode Login1

Maintainability Index i ciklomatska kompleksnost
ostali su nepromijenjeni u odnosu na originalnu metodu.

Class Coupling smanjen je sa 12 na 11, dok je broj
linija izvornog koda povećan sa 54 na 56.

Ova optimizacija nije povećala ciklomatsku kompleksnost
metode niti količinu alocirane memorije.

#### 5.2. Analiza metode Login2

Ciklomatska kompleksnost povećana je sa 8 na 10,
dok je Maintainability Index smanjen sa 50 na 48.

Povećanje kompleksnosti posljedica je dodatnih
provjera potrebnih za odabir odgovarajućeg overloada
metode PasswordSignInAsync.

Broj linija izvornog koda povećan je sa 54 na 67.

#### 5.3. Analiza metode Login3

Ulazna metoda Login3 ima Maintainability Index 82
i ciklomatsku kompleksnost 2.

Međutim, dio logike izdvojen je u metodu Login3Async,
čija ciklomatska kompleksnost iznosi 9, a
Maintainability Index 49.

Obje metode zajedno imaju 73 linije izvornog koda
i 25 linija izvršnog koda.

Zbog toga se smanjenje kompleksnosti ulazne metode
ne može interpretirati kao smanjenje ukupne
kompleksnosti kompletne implementacije.

![Code Metrics rezultati](dodatak_izvjestaju/AjsaBrka/08-codetuning-code-metrics.png)

### 6. Ograničenja mjerenja

Prilikom interpretacije rezultata potrebno je uzeti
u obzir ograničenja eksperimentalnog okruženja.

Identity servisi simulirani su korištenjem Moq
biblioteke, zbog čega mjerenja ne uključuju stvarni
pristup bazi podataka niti stvarnu provjeru hash
vrijednosti lozinke.

Izmjerena vremena uključuju i dodatni trošak
simuliranih objekata i pripreme testnog scenarija.

Prilikom mjerenja scenarija nevalidnog modela
BenchmarkDotNet je prijavio upozorenje MinIterationTime,
jer je trajanje pojedinačnih iteracija bilo kraće
od preporučenih 100 ms.

Također su evidentirane varijacije vremena izvršavanja
i izdvojene ekstremne vrijednosti (outliers).

Prilikom pripreme benchmark projekta evidentirana
su NU1608 upozorenja o neusklađenosti verzija
zavisnih NuGet paketa. Ona nisu spriječila
kompajliranje i izvršavanje benchmarka.

Zbog navedenih ograničenja rezultati predstavljaju
poređenje implementacija u kontrolisanom okruženju,
a ne dokaz stvarnog ubrzanja produkcijske aplikacije.

### 7. Zaključak

Primjenom tri različite tehnike optimizacije izvršeno
je poređenje performansi, alocirane memorije i
metrika kvaliteta koda metode Login.

Svih 54 regresijskih testova uspješno je izvršeno,
čime je potvrđeno očekivano ponašanje implementacija
u testiranim scenarijima.

Metoda Login3 ostvarila je najkraće prosječno vrijeme
izvršavanja kod neispravne lozinke i nevalidnog modela.

Metoda Login1 ostvarila je najkraće prosječno vrijeme
izvršavanja kod uspješne prijave, uz nepromijenjenu
količinu alocirane memorije i ciklomatsku kompleksnost.

Na osnovu posmatranih kriterija, Login1 predstavlja
najpovoljniji kompromis između izmjerenih performansi,
potrošnje memorije i održivosti izvornog koda.

Ipak, konačna odluka o primjeni optimizacije u
produkcijskom okruženju zahtijevala bi dodatna mjerenja
sa stvarnim Identity servisima i bazom podataka.

### 8. Prateći artefakti

- [BenchmarkDotNet Markdown izvještaj](dodatak_izvjestaju/AjsaBrka/PametniParkingSistem.Benchmarks.LoginBenchmarks-report-github.md)
- [BenchmarkDotNet CSV izvještaj](dodatak_izvjestaju/AjsaBrka/PametniParkingSistem.Benchmarks.LoginBenchmarks-report.csv)
- [BenchmarkDotNet HTML izvještaj](dodatak_izvjestaju/AjsaBrka/PametniParkingSistem.Benchmarks.LoginBenchmarks-report.html)
- [Regresijski testovi](PametniParkingSistem.Tests.MSTest/CodeTuning_LoginTests.cs)
- [Benchmark implementacija](PametniParkingSistem.Benchmarks/LoginBenchmarks.cs)
- [AccountController](PametniParkingSistem/Controllers/AccountController.cs)
