# Sara Bajrić - Projektni zadatak II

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

## 2. White box testiranje

Testovi: `WhiteBox_CreateRecenzijaTests.cs`. Sedam testova, po jedan za svaku baznu putanju. Napisani su u apstraktnoj klasi, da se kasnije mogu pokrenuti i nad novim verzijama metode.

| Pristup | Primjena |
|---|---|
| Naredbe | Da, P1-P7 izvršavaju sve naredbe |
| Grane/odluke | Da, D1-D6 su i true i false |
| Uslovi | Nema `&&` ni `||`, pa se svodi na pokrivenost odluka |
| Višestruki uslovi | Nije primjenjivo, nema složenih uslova |
| Bazne putanje | Da, 7 testova za V(G) = 7 |
| Petlje | Nije primjenjivo, metoda nema petlju |
| Tok podataka | Da, vidjeti tabelu ispod |

| Varijabla | Definicija | Upotreba | Test |
|---|---|---|---|
| korisnik | GetUserAsync | D1, D3, KorisnikId | P1, P3, P7 |
| rezervacija | GetByIdAsync | D2, D3, D4 | P2-P4, P7 |
| rezervacijaId | parametar | dohvat, D5, ViewBag, RezervacijaId, redirect | P2, P4-P7 |
| recenzija | parametar | View, dodjele, AddAsync | P6, P7 |

![Rezultati testova](docs/projekat-2/sara/02-whitebox-testovi.png)

![Pokrivenost](docs/projekat-2/sara/03-whitebox-coverage.png)

