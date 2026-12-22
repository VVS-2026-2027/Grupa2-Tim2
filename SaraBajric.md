# Sara Bajrić - Projektni zadatak II

## Sadržaj i okruženje

Izvještaj prati četiri zadatka: McCabe metrika, white box testiranje, code tuning i refaktoring. Projekat je ASP.NET Core aplikacija na .NET 8. Korišteni su Visual Studio 2026 (Code Metrics, Fine Code Coverage), MSTest, Moq i BenchmarkDotNet.

## Odabrana metoda

`Create(int rezervacijaId, Recenzija recenzija)` (POST), fajl `Controllers/RecenzijaController.cs`.
Metoda provjerava korisnika, rezervaciju, vlasništvo, status, postojanje recenzije i validnost modela, pa čuva recenziju. CC je 7, što je minimum iz zadatka, pa metoda nije proširivana. Nema petlji ni algoritama preračunavanja.

```csharp
public async Task<IActionResult> Create(int rezervacijaId, Recenzija recenzija)
{
    var korisnik = await _userManager.GetUserAsync(User);

    if (korisnik == null)
        return Unauthorized();

    var rezervacija = await _rezervacijaService.GetByIdAsync(rezervacijaId);

    if (rezervacija == null)
        return NotFound();

    if (rezervacija.KorisnikId != korisnik.Id)
        return Forbid();

    if (rezervacija.StatusRezervacije != StatusRezervacije.Zavrsena)
    {
        TempData["Error"] = "Recenziju možete ostaviti samo za završenu rezervaciju.";
        return RedirectToAction("Details", "Rezervacija", new { id = rezervacijaId });
    }

    if (await _service.ExistsForRezervacijaAsync(rezervacijaId))
    {
        TempData["Error"] = "Za ovu rezervaciju već postoji recenzija.";
        return RedirectToAction("Details", "Rezervacija", new { id = rezervacijaId });
    }

    if (!ModelState.IsValid)
    {
        ViewBag.RezervacijaId = rezervacijaId;
        return View(recenzija);
    }

    recenzija.KorisnikId = korisnik.Id;
    recenzija.RezervacijaId = rezervacijaId;
    recenzija.Datum = DateTime.Now;
    recenzija.Obrisan = false;

    await _service.AddAsync(recenzija);

    TempData["Success"] = "Recenzija je uspješno dodana.";

    return RedirectToAction("Details", "Rezervacija", new { id = rezervacijaId });
}
```

### Šta metoda radi

Metoda obrađuje slanje forme za novu recenziju. Ulazi su `rezervacijaId` i objekat `recenzija` (ocjena i komentar), a zavisnosti su `UserManager`, `IRezervacijaService` i `IRecenzijaService`. Recenzija se čuva samo ako su zadovoljena sva pravila:

1. korisnik je prijavljen,
2. rezervacija postoji,
3. rezervacija pripada tom korisniku,
4. rezervacija je završena,
5. za nju još ne postoji recenzija,
6. podaci forme su validni (ocjena od 1 do 5).

Provjere su napisane kao guard klauze: svaka odmah vraća rezultat, pa nema ugniježđenih `if` iskaza. Polja `KorisnikId`, `RezervacijaId`, `Datum` i `Obrisan` postavlja server, tako da ih korisnik ne može zadati kroz formu.

## 1. McCabe metrika i kontrolni graf

```mermaid
flowchart TD
    D1{"D1: korisnik == null"} -- T --> E1[return Unauthorized]
    D1 -- F --> D2{"D2: rezervacija == null"}
    D2 -- T --> E2[return NotFound]
    D2 -- F --> D3{"D3: tuđa rezervacija"}
    D3 -- T --> E3[return Forbid]
    D3 -- F --> D4{"D4: nije završena"}
    D4 -- T --> E4[greška i redirect]
    D4 -- F --> D5{"D5: recenzija postoji"}
    D5 -- T --> E5[greška i redirect]
    D5 -- F --> D6{"D6: !ModelState.IsValid"}
    D6 -- T --> E6[return View]
    D6 -- F --> S[sačuvaj i redirect]
    E1 --> X((kraj))
    E2 --> X
    E3 --> X
    E4 --> X
    E5 --> X
    E6 --> X
    S --> X
```

Naredbe koje prethode uslovu spojene su u čvor tog uslova.

- N = 14 (6 odluka, 7 završnih blokova, 1 izlaz)
- E = 19 (12 iz odluka, 7 prema izlazu)
- V(G) = E − N + 2 = 19 − 14 + 2 = **7**
- Provjera: broj odluka + 1 = 6 + 1 = **7**

| Metrika | Original |
|---|---|
| Cyclomatic Complexity | 7 |
| Maintainability Index | 49 |
| Lines of Source code | 46 |
| Class Coupling | 21 |
| Lines of Executable code | 23 |

![Code Metrics originalne metode](docs/projekat-2/sara/01-metrike-original.png)

Ručni račun se slaže s alatom Code Metrics. MI 49 je u zelenoj zoni (20 i više). Za potpunu pokrivenost baznih putanja treba 7 testova. Slabosti za održavanje: ponovljen poziv `RedirectToAction` (3 puta), tekstovi upisani direktno u kod i više odgovornosti u jednoj metodi (autorizacija, validacija, snimanje).

### Čvorovi grafa

| Čvor | Sadržaj | Sljedbenici |
|---|---|---|
| D1 | dohvat korisnika, `korisnik == null` | E1, D2 |
| D2 | dohvat rezervacije, `rezervacija == null` | E2, D3 |
| D3 | `KorisnikId != korisnik.Id` | E3, D4 |
| D4 | `StatusRezervacije != Zavrsena` | E4, D5 |
| D5 | `ExistsForRezervacijaAsync` | E5, D6 |
| D6 | `!ModelState.IsValid` | E6, S |
| E1-E6 | prijevremeni izlazi | kraj |
| S | postavljanje polja, `AddAsync`, redirect | kraj |

### Nezavisne (bazne) putanje

| Putanja | Čvorovi | Ishod |
|---|---|---|
| P1 | D1, E1, kraj | Unauthorized |
| P2 | D1, D2, E2, kraj | NotFound |
| P3 | D1, D2, D3, E3, kraj | Forbid |
| P4 | D1-D4, E4, kraj | greška: nije završena |
| P5 | D1-D5, E5, kraj | greška: već postoji |
| P6 | D1-D6, E6, kraj | forma se vraća |
| P7 | D1-D6, S, kraj | recenzija sačuvana |

Svaka putanja uvodi bar jednu novu granu u odnosu na prethodne, pa su nezavisne.

### Diskusija metrika

- **CC 7** znači umjerenu složenost: potrebno je najmanje 7 testova za bazne putanje.
- **MI 49** je u zelenoj zoni, ali je najniži među metodama ovog kontrolera.
- **Class Coupling 21** pokazuje da metoda zavisi od velikog broja tipova (servisi, modeli, rezultati akcija). Zbog toga testovi trebaju tri mock objekta.
- **46 linija koda, 23 izvršne:** metoda je duga za jednu akciju kontrolera i spaja provjere, validaciju i snimanje.

## 2. White box testiranje

Testovi: `WhiteBox_CreateRecenzijaTests.cs`. Sedam testova je napisano u apstraktnoj klasi, a po jedna izvedena klasa ih izvršava nad svakom verzijom metode (7 × 7 = 49 izvršavanja).

| Pristup | Primjena |
|---|---|
| Naredbe | Da, P1-P7 izvršavaju sve naredbe |
| Grane/odluke | Da, D1-D6 su i true i false |
| Uslovi | Nema `&&` ni `||`, pa se svodi na pokrivenost odluka |
| Višestruki uslovi | Nije primjenjivo, nema složenih uslova |
| Bazne putanje | Da, 7 testova za V(G) = 7 |
| Sve putanje (path coverage) | Da, metoda nema petlji pa ima konačno 7 putanja, i svaka ima svoj test |
| Petlje | Nije primjenjivo, metoda nema petlju |
| Tok podataka | Da, vidjeti tabelu ispod |

| Varijabla | Definicija | Upotreba | Test |
|---|---|---|---|
| korisnik | GetUserAsync | D1, D3, KorisnikId | P1, P3, P7 |
| rezervacija | GetByIdAsync | D2, D3, D4 | P2-P4, P7 |
| rezervacijaId | parametar | dohvat, D5, ViewBag, RezervacijaId, redirect | P2, P4-P7 |
| recenzija | parametar | View, dodjele, AddAsync | P6, P7 |

### Pokrivenost svih putanja

U metodama s petljama puni path coverage nije izvodiv, jer putanja ima beskonačno mnogo, pa se koristi samo basis path coverage. `Create` nema petlji, a svaka odluka ili završava metodu ili vodi na sljedeću odluku. Zato postoji tačno 7 putanja (P1-P7), pa je skup baznih putanja ujedno i skup svih putanja. Time je postignut i basis path i puni path coverage.

### Matrica odluka

| Test | D1 | D2 | D3 | D4 | D5 | D6 |
|---|---|---|---|---|---|---|
| P1 | T | - | - | - | - | - |
| P2 | F | T | - | - | - | - |
| P3 | F | F | T | - | - | - |
| P4 | F | F | F | T | - | - |
| P5 | F | F | F | F | T | - |
| P6 | F | F | F | F | F | T |
| P7 | F | F | F | F | F | F |

Crtica znači da se uslov ne izvršava. Svaka odluka ima bar jedan T i jedan F, što daje 12 od 12 ishoda.

### Def-use parovi po linijama

Brojevi linija odnose se na `RecenzijaController.cs` na grani `projekat-2-sara`.

| Varijabla | Definicija (linija) | Upotrebe (linije) |
|---|---|---|
| rezervacijaId | 91 | 98, 109, 112, 115, 120, 125, 133 |
| recenzija | 91 | 121, 124, 125, 126, 127, 129 |
| korisnik | 93 | 95, 103, 124 |
| rezervacija | 98 | 100, 103, 106 |

### Kako su testovi organizovani

Svaki test prati AAA šablon (Arrange, Act, Assert). `Setup` priprema ispravan slučaj, a svaki test mijenja samo ono što je potrebno za njegovu putanju. U negativnim slučajevima dodatno se provjerava da `AddAsync` nije pozvan.

### Kod testova

```csharp
// Isti testovi se izvršavaju nad originalom i svakom novom verzijom metode.
public abstract class WhiteBoxCreateTestovi
{
    private Mock<IRecenzijaService> _service = null!;
    private Mock<IRezervacijaService> _rezervacije = null!;
    private Mock<UserManager<Korisnik>> _users = null!;
    private Korisnik _korisnik = null!;
    private Rezervacija _rezervacija = null!;
    private Recenzija _recenzija = null!;
    protected RecenzijaController Controller = null!;

    protected abstract Task<IActionResult> Pozovi(int rezervacijaId, Recenzija recenzija);

    [TestInitialize]
    public void Setup()
    {
        _korisnik = new Korisnik { Id = "korisnik1" };
        _rezervacija = new Rezervacija
        {
            Id = 10,
            KorisnikId = "korisnik1",
            StatusRezervacije = StatusRezervacije.Zavrsena
        };
        _recenzija = new Recenzija { Ocjena = 5, Komentar = "Test", Obrisan = true };

        _users = new Mock<UserManager<Korisnik>>(
            new Mock<IUserStore<Korisnik>>().Object,
            null!, null!, null!, null!, null!, null!, null!, null!);
        _users.Setup(u => u.GetUserAsync(It.IsAny<ClaimsPrincipal>())).ReturnsAsync(_korisnik);

        _rezervacije = new Mock<IRezervacijaService>();
        _rezervacije.Setup(s => s.GetByIdAsync(10)).ReturnsAsync(_rezervacija);
        _service = new Mock<IRecenzijaService>();

        var http = new DefaultHttpContext();
        Controller = new RecenzijaController(_service.Object, _rezervacije.Object, _users.Object)
        {
            ControllerContext = new ControllerContext { HttpContext = http },
            TempData = new TempDataDictionary(http, Mock.Of<ITempDataProvider>())
        };
    }

    private void ProvjeriDaNijeSacuvano() =>
        _service.Verify(s => s.AddAsync(It.IsAny<Recenzija>()), Times.Never);

    private void ProvjeriPreusmjeravanje(IActionResult rezultat)
    {
        var redirect = Assert.IsInstanceOfType<RedirectToActionResult>(rezultat);
        Assert.AreEqual("Details", redirect.ActionName);
        Assert.AreEqual("Rezervacija", redirect.ControllerName);
        Assert.AreEqual(10, redirect.RouteValues!["id"]);
    }

    // White box: bazna putanja P1, grana D1 = true - slučaj: korisnik ne postoji
    [TestMethod]
    public async Task Create_KorisnikNePostoji_VracaUnauthorized()
    {
        _users.Setup(u => u.GetUserAsync(It.IsAny<ClaimsPrincipal>())).ReturnsAsync((Korisnik?)null);

        var rezultat = await Pozovi(10, _recenzija);

        Assert.IsInstanceOfType<UnauthorizedResult>(rezultat);
        ProvjeriDaNijeSacuvano();
    }

    // White box: bazna putanja P2, grana D2 = true - slučaj: rezervacija ne postoji
    [TestMethod]
    public async Task Create_RezervacijaNePostoji_VracaNotFound()
    {
        var rezultat = await Pozovi(99, _recenzija);

        Assert.IsInstanceOfType<NotFoundResult>(rezultat);
        ProvjeriDaNijeSacuvano();
    }

    // White box: bazna putanja P3, grana D3 = true - slučaj: tuđa rezervacija
    [TestMethod]
    public async Task Create_TudjaRezervacija_VracaForbid()
    {
        _rezervacija.KorisnikId = "drugi";

        var rezultat = await Pozovi(10, _recenzija);

        Assert.IsInstanceOfType<ForbidResult>(rezultat);
        ProvjeriDaNijeSacuvano();
    }

    // White box: bazna putanja P4, grana D4 = true - slučaj: rezervacija nije završena
    [TestMethod]
    public async Task Create_RezervacijaNijeZavrsena_PreusmjeravaSGreskom()
    {
        _rezervacija.StatusRezervacije = StatusRezervacije.Aktivna;

        var rezultat = await Pozovi(10, _recenzija);

        ProvjeriPreusmjeravanje(rezultat);
        Assert.AreEqual("Recenziju možete ostaviti samo za završenu rezervaciju.", Controller.TempData["Error"]);
        ProvjeriDaNijeSacuvano();
    }

    // White box: bazna putanja P5, grana D5 = true - slučaj: recenzija već postoji
    [TestMethod]
    public async Task Create_RecenzijaVecPostoji_PreusmjeravaSGreskom()
    {
        _service.Setup(s => s.ExistsForRezervacijaAsync(10)).ReturnsAsync(true);

        var rezultat = await Pozovi(10, _recenzija);

        ProvjeriPreusmjeravanje(rezultat);
        Assert.AreEqual("Za ovu rezervaciju već postoji recenzija.", Controller.TempData["Error"]);
        ProvjeriDaNijeSacuvano();
    }

    // White box: bazna putanja P6, grana D6 = true; tok podataka: rezervacijaId -> ViewData,
    // recenzija (parametar) -> View - slučaj: nevalidan model
    [TestMethod]
    public async Task Create_NevalidanModel_VracaViewSaIstimModelom()
    {
        Controller.ModelState.AddModelError("Ocjena", "Neispravna ocjena.");

        var rezultat = await Pozovi(10, _recenzija);

        var view = Assert.IsInstanceOfType<ViewResult>(rezultat);
        Assert.AreSame(_recenzija, view.Model);
        Assert.AreEqual(10, view.ViewData["RezervacijaId"]);
        ProvjeriDaNijeSacuvano();
    }

    // White box: bazna putanja P7, sve grane D1-D6 = false; tok podataka: korisnik.Id,
    // rezervacijaId i ostala polja od definicije do AddAsync - slučaj: uspješno dodavanje
    [TestMethod]
    public async Task Create_ValidniPodaci_CuvaRecenzijuIPreusmjerava()
    {
        var prije = DateTime.Now;

        var rezultat = await Pozovi(10, _recenzija);

        ProvjeriPreusmjeravanje(rezultat);
        Assert.AreEqual("korisnik1", _recenzija.KorisnikId);
        Assert.AreEqual(10, _recenzija.RezervacijaId);
        Assert.IsFalse(_recenzija.Obrisan);
        Assert.IsTrue(_recenzija.Datum >= prije && _recenzija.Datum <= DateTime.Now);
        Assert.AreEqual("Recenzija je uspješno dodana.", Controller.TempData["Success"]);
        _service.Verify(s => s.AddAsync(_recenzija), Times.Once);
    }
}

[TestClass]
public class WhiteBox_CreateTests : WhiteBoxCreateTestovi
{
    protected override Task<IActionResult> Pozovi(int rezervacijaId, Recenzija recenzija) =>
        Controller.Create(rezervacijaId, recenzija);
}
```

### Rezultati izvršavanja i pokrivenost

Svih 7 testova nad originalnom metodom prolazi.

![Rezultati testova](docs/projekat-2/sara/02-whitebox-testovi.png)

![Pokrivenost](docs/projekat-2/sara/03-whitebox-coverage.png)

Pokrivenost je mjerena nakon pokretanja svih 773 testa projekta: `RecenzijaController` ima 100% linija (87/87) i 100% grana (40/40). Rezultat se odnosi na cijelu klasu i sve testove, a ne samo na 7 white box testova.

## 3. Code tuning

Nakon svih izmjena pokrenuti su white box testovi nad svih 7 verzija: **49/49 prolazi**, pa ponašanje nije promijenjeno.

![Regresijski testovi](docs/projekat-2/sara/04-regresijski-testovi.png)

Kontroler nema zahtjevnu računicu, pa se očekuju male razlike. Verzije su kumulativne. Označene su s `[NonAction]` da ne postanu dodatne web rute.

### Pristup

Originalna metoda nije mijenjana. Svaka nova verzija nastaje iz prethodne i dodaje jednu tehniku.

**Create1: ponovljeni pristup svojstvu u lokalnu varijablu.** `korisnik.Id` se čita jednom.

```csharp
var korisnikId = korisnik.Id;
```

Puni kod nakon prve tehnike:

```csharp
public async Task<IActionResult> Create1(int rezervacijaId, Recenzija recenzija)
{
    var korisnik = await _userManager.GetUserAsync(User);

    if (korisnik == null)
        return Unauthorized();

    var korisnikId = korisnik.Id;

    var rezervacija = await _rezervacijaService.GetByIdAsync(rezervacijaId);

    if (rezervacija == null)
        return NotFound();

    if (rezervacija.KorisnikId != korisnikId)
        return Forbid();

    if (rezervacija.StatusRezervacije != StatusRezervacije.Zavrsena)
    {
        TempData["Error"] = "Recenziju možete ostaviti samo za završenu rezervaciju.";
        return RedirectToAction("Details", "Rezervacija", new { id = rezervacijaId });
    }

    if (await _service.ExistsForRezervacijaAsync(rezervacijaId))
    {
        TempData["Error"] = "Za ovu rezervaciju već postoji recenzija.";
        return RedirectToAction("Details", "Rezervacija", new { id = rezervacijaId });
    }

    if (!ModelState.IsValid)
    {
        ViewBag.RezervacijaId = rezervacijaId;
        return View(recenzija);
    }

    recenzija.KorisnikId = korisnikId;
    recenzija.RezervacijaId = rezervacijaId;
    recenzija.Datum = DateTime.Now;
    recenzija.Obrisan = false;

    await _service.AddAsync(recenzija);

    TempData["Success"] = "Recenzija je uspješno dodana.";

    return RedirectToAction("Details", "Rezervacija", new { id = rezervacijaId });
}
```

**Create2: `ViewData` umjesto `ViewBag`.** `ViewBag` je `dynamic` omotač oko `ViewData`, pa se izbjegava dinamičko vezivanje. Utiče samo na putanju s nevalidnim modelom.

```csharp
ViewData["RezervacijaId"] = rezervacijaId;
```

Puni kod nakon druge tehnike:

```csharp
public async Task<IActionResult> Create2(int rezervacijaId, Recenzija recenzija)
{
    var korisnik = await _userManager.GetUserAsync(User);

    if (korisnik == null)
        return Unauthorized();

    var korisnikId = korisnik.Id;

    var rezervacija = await _rezervacijaService.GetByIdAsync(rezervacijaId);

    if (rezervacija == null)
        return NotFound();

    if (rezervacija.KorisnikId != korisnikId)
        return Forbid();

    if (rezervacija.StatusRezervacije != StatusRezervacije.Zavrsena)
    {
        TempData["Error"] = "Recenziju možete ostaviti samo za završenu rezervaciju.";
        return RedirectToAction("Details", "Rezervacija", new { id = rezervacijaId });
    }

    if (await _service.ExistsForRezervacijaAsync(rezervacijaId))
    {
        TempData["Error"] = "Za ovu rezervaciju već postoji recenzija.";
        return RedirectToAction("Details", "Rezervacija", new { id = rezervacijaId });
    }

    if (!ModelState.IsValid)
    {
        ViewData["RezervacijaId"] = rezervacijaId;
        return View(recenzija);
    }

    recenzija.KorisnikId = korisnikId;
    recenzija.RezervacijaId = rezervacijaId;
    recenzija.Datum = DateTime.Now;
    recenzija.Obrisan = false;

    await _service.AddAsync(recenzija);

    TempData["Success"] = "Recenzija je uspješno dodana.";

    return RedirectToAction("Details", "Rezervacija", new { id = rezervacijaId });
}
```

**Create3: `RouteValueDictionary` umjesto anonimnog objekta.** Cilj je bio izbjeći pretvaranje objekta u rječnik putem refleksije.

```csharp
new RouteValueDictionary { ["id"] = rezervacijaId }
```

Mjerenje je pokazalo da ova izmjena troši **više** memorije na putanjama s preusmjeravanjem (+0,13 do +0,14 KB). Zato nije zadržana u refaktorisanoj verziji.

Puni kod nakon treće tehnike:

```csharp
public async Task<IActionResult> Create3(int rezervacijaId, Recenzija recenzija)
{
    var korisnik = await _userManager.GetUserAsync(User);

    if (korisnik == null)
        return Unauthorized();

    var korisnikId = korisnik.Id;

    var rezervacija = await _rezervacijaService.GetByIdAsync(rezervacijaId);

    if (rezervacija == null)
        return NotFound();

    if (rezervacija.KorisnikId != korisnikId)
        return Forbid();

    if (rezervacija.StatusRezervacije != StatusRezervacije.Zavrsena)
    {
        TempData["Error"] = "Recenziju možete ostaviti samo za završenu rezervaciju.";
        return RedirectToAction("Details", "Rezervacija", new RouteValueDictionary { ["id"] = rezervacijaId });
    }

    if (await _service.ExistsForRezervacijaAsync(rezervacijaId))
    {
        TempData["Error"] = "Za ovu rezervaciju već postoji recenzija.";
        return RedirectToAction("Details", "Rezervacija", new RouteValueDictionary { ["id"] = rezervacijaId });
    }

    if (!ModelState.IsValid)
    {
        ViewData["RezervacijaId"] = rezervacijaId;
        return View(recenzija);
    }

    recenzija.KorisnikId = korisnikId;
    recenzija.RezervacijaId = rezervacijaId;
    recenzija.Datum = DateTime.Now;
    recenzija.Obrisan = false;

    await _service.AddAsync(recenzija);

    TempData["Success"] = "Recenzija je uspješno dodana.";

    return RedirectToAction("Details", "Rezervacija", new RouteValueDictionary { ["id"] = rezervacijaId });
}
```

Redoslijed uslova nije mijenjan: pomjeranje provjere `ModelState` ispred provjera vlasništva promijenilo bi ponašanje i dalo odgovor korisniku koji nema pravo pristupa.

### Konfiguracija mjerenja

Servisi i `UserManager` zamijenjeni su Moq mockovima pripremljenim u `[GlobalSetup]`. Asinhrone metode pozivaju se sinhrono. Mjerena su tri scenarija: uspješno dodavanje, nevalidan model i postojeća recenzija. Pozivi koje Moq pamti brišu se u `[IterationCleanup]`.

```
dotnet run -c Release --project PametniParkingSistem.Benchmarks -- --filter "*CreateRecenzijaBenchmark*"
```

Mjerenje (BenchmarkDotNet, `[MemoryDiagnoser]`, 3 pokretanja po 15 iteracija sa po 16384 poziva):

| Metoda | Uspjeh: Mean / Alloc | NevalidanModel: Mean / Alloc | VecPostoji: Mean / Alloc |
|---|---|---|---|
| Create | 4,180 µs / 1,9 KB | 2,558 µs / 1,38 KB | 2,038 µs / 1,45 KB |
| Create1 | 4,179 µs / 1,9 KB | 2,247 µs / 1,38 KB | 2,235 µs / 1,45 KB |
| Create2 | 4,106 µs / 1,9 KB | 2,027 µs / 1,38 KB | 2,027 µs / 1,45 KB |
| Create3 | 4,631 µs / 2,03 KB | 2,297 µs / 1,38 KB | 2,415 µs / 1,59 KB |
| CreateRefaktorisan1 | 4,243 µs / 1,9 KB | 2,181 µs / 1,38 KB | 2,127 µs / 1,45 KB |
| CreateRefaktorisan2 | 4,641 µs / 1,9 KB | 2,437 µs / 1,38 KB | 2,205 µs / 1,45 KB |
| CreateRefaktorisan | 4,359 µs / 1,98 KB | 2,442 µs / 1,46 KB | 2,275 µs / 1,53 KB |

![Benchmark rezultati](docs/projekat-2/sara/06-benchmark.png)

| Metoda | CC | MI |
|---|---|---|
| Create (prije tuninga) | 7 | 49 |
| Create1, Create2, Create3 (poslije) | 7 | 49 |

### Procentualna promjena vremena u odnosu na original

| Metoda | NevalidanModel | Uspjeh | VecPostoji |
|---|---|---|---|
| Create1 | -12,2 % | -0,0 % | +9,7 % |
| Create2 | -20,8 % | -1,8 % | -0,5 % |
| Create3 | -10,2 % | +10,8 % | +18,5 % |
| CreateRefaktorisan1 | -14,7 % | +1,5 % | +4,4 % |
| CreateRefaktorisan2 | -4,7 % | +11,0 % | +8,2 % |
| CreateRefaktorisan | -4,5 % | +4,3 % | +11,6 % |

Negativna vrijednost znači kraće izmjereno vrijeme. Procenti izgledaju veliki na scenariju NevalidanModel, ali je standardna devijacija originala tu 0,878 µs, više od izmjerenih razlika.

### Ograničenja mjerenja

- Vrijeme i memorija uključuju rad Moq mockova, a ne samo tijelo metode.
- Stvarni pristup bazi trajao bi znatno duže od ovih mikrosekundi, pa se razlike u aplikaciji ne bi primijetile.
- Mjerenje je rađeno jednom, na laptopu s otvorenim drugim programima.

**Vrijeme:** razlike među verzijama su unutar greške mjerenja (npr. Create u scenariju NevalidanModel: 2,558 µs uz Error 0,474 µs), pa se ne može tvrditi da je neka verzija brža. Kontroler nema zahtjevnu računicu, a mjerenje uključuje i Moq pozive.

**Memorija:** Create1 i Create2 ne mijenjaju alokacije. Create3 ih povećava na putanjama s preusmjeravanjem (1,9 → 2,03 KB i 1,45 → 1,59 KB).

**Metrike:** CC i MI se ne mijenjaju jer tuning nije mijenjao grananje.

## 4. Refaktoring

Nazivi stavki su iz Fowlerovog kataloga refaktoringa.

| Verzija | Promjena | Stavka | Očekivani uticaj |
|---|---|---|---|
| CreateRefaktorisan1 | tekstovi i nazivi u konstante; poništen korak iz Create3 | Replace Magic Literal | CC isti, lakše održavanje |
| CreateRefaktorisan2 | `PreusmjeriNaRezervaciju` | Extract Function, uklanjanje dupliranog koda | manje ponavljanja |
| CreateRefaktorisan | `ProvjeriPravoNaRecenzijuAsync`, `SacuvajRecenzijuAsync`, `PreusmjeriSGreskom` | Extract Function | CC 7 → 3, MI 49 → 65, coupling 21 → 10 |

Složenost nije nestala, nego je premještena: `ProvjeriPravoNaRecenzijuAsync` ima CC 6. Dodatna asinhrona metoda povećava alocirani prostor za 0,08 KB, što je cijena bolje čitljivosti.

| Metoda | MI | CC | Class Coupling | LOC (source / executable) |
|---|---|---|---|---|
| Create | 49 | 7 | 21 | 46 / 23 |
| Create1 | 49 | 7 | 20 | 47 / 23 |
| Create2 | 49 | 7 | 21 | 47 / 23 |
| Create3 | 49 | 7 | 22 | 47 / 23 |
| CreateRefaktorisan1 | 49 | 7 | 21 | 47 / 23 |
| CreateRefaktorisan2 | 49 | 7 | 21 | 47 / 23 |
| **CreateRefaktorisan** | **65** | **3** | **10** | **18 / 8** |
| ProvjeriPravoNaRecenzijuAsync | 60 | 6 | 13 | 24 / 9 |
| SacuvajRecenzijuAsync | 68 | 1 | 5 | 11 / 6 |
| PreusmjeriSGreskom | 83 | 1 | 3 | 5 / 2 |
| PreusmjeriNaRezervaciju | 90 | 1 | 1 | 5 / 1 |

Prva dva koraka ne mijenjaju MI ni CC glavne metode, ali uklanjaju ponovljene tekstove i pozive. Poboljšanje metrika donosi tek izdvajanje metoda.

![Code Metrics](docs/projekat-2/sara/05-code-metrics.png)

### Kod nakon refaktoringa

Glavna metoda sada čita kao niz od tri koraka: provjeri pravo, validiraj, sačuvaj.

```csharp
public async Task<IActionResult> CreateRefaktorisan(int rezervacijaId, Recenzija recenzija)
{
    var (korisnikId, odbijanje) = await ProvjeriPravoNaRecenzijuAsync(rezervacijaId);

    if (odbijanje != null)
        return odbijanje;

    if (!ModelState.IsValid)
    {
        ViewData[KljucRezervacije] = rezervacijaId;
        return View(recenzija);
    }

    await SacuvajRecenzijuAsync(recenzija, korisnikId, rezervacijaId);

    return PreusmjeriNaRezervaciju(rezervacijaId);
}
```
```csharp
private async Task<(string KorisnikId, IActionResult? Odbijanje)> ProvjeriPravoNaRecenzijuAsync(int rezervacijaId)
{
    var korisnik = await _userManager.GetUserAsync(User);

    if (korisnik == null)
        return (string.Empty, Unauthorized());

    var korisnikId = korisnik.Id;
    var rezervacija = await _rezervacijaService.GetByIdAsync(rezervacijaId);

    if (rezervacija == null)
        return (korisnikId, NotFound());

    if (rezervacija.KorisnikId != korisnikId)
        return (korisnikId, Forbid());

    if (rezervacija.StatusRezervacije != StatusRezervacije.Zavrsena)
        return (korisnikId, PreusmjeriSGreskom(rezervacijaId, RezervacijaNijeZavrsena));

    if (await _service.ExistsForRezervacijaAsync(rezervacijaId))
        return (korisnikId, PreusmjeriSGreskom(rezervacijaId, RecenzijaVecPostoji));

    return (korisnikId, null);
}
```
```csharp
private async Task SacuvajRecenzijuAsync(Recenzija recenzija, string korisnikId, int rezervacijaId)
{
    recenzija.KorisnikId = korisnikId;
    recenzija.RezervacijaId = rezervacijaId;
    recenzija.Datum = DateTime.Now;
    recenzija.Obrisan = false;

    await _service.AddAsync(recenzija);

    TempData[KljucUspjeha] = RecenzijaDodana;
}
```
```csharp
private IActionResult PreusmjeriSGreskom(int rezervacijaId, string poruka)
{
    TempData[KljucGreske] = poruka;
    return PreusmjeriNaRezervaciju(rezervacijaId);
}
```
```csharp
private RedirectToActionResult PreusmjeriNaRezervaciju(int rezervacijaId)
{
    return RedirectToAction(DetaljiAkcija, RezervacijaKontroler,
        new { id = rezervacijaId });
}
```

Prve dvije promjene (konstante i `PreusmjeriNaRezervaciju`) nalaze se u verzijama `CreateRefaktorisan1` i `CreateRefaktorisan2`. Redoslijed provjera ostao je isti kao u originalu.

## Zaključak

Metoda `Create` ima CC 7, i ručno i u alatu Code Metrics. Sedam white box testova pokriva sve bazne putanje, a `RecenzijaController` ima 100% pokrivenost linija i grana. Code tuning nije dao mjerljivo ubrzanje, a jedna tehnika je povećala potrošnju memorije. Refaktoringom je CC glavne metode smanjen sa 7 na 3, a MI povećan sa 49 na 65.

### Šta bi se moglo dalje uraditi

Provjere vlasništva i statusa mogle bi se premjestiti u servisni sloj, čime bi se smanjila zavisnost kontrolera i olakšalo testiranje pravila bez HTTP konteksta. To nije rađeno jer bi prelazilo okvir refaktoringa jedne metode.

## Prateći fajlovi

- `PametniParkingSistem/Controllers/RecenzijaController.cs`
- `PametniParkingSistem.Tests.MSTest/WhiteBox_CreateRecenzijaTests.cs`
- `PametniParkingSistem.Benchmarks/CreateRecenzijaBenchmark.cs`
- `docs/projekat-2/sara/` (slike 01-06)
