## 1. McCabe metrika i kontrolni graf

```mermaid
flowchart TD
    N1["1: GetByIdAsync(id)"] --> N2{"2: rezervacija == null"}
    N2 -->|T| N3["3: return NotFound()"]
    N2 -->|F| N4{"4: nije Administrator"}
    N3 --> N20(["20: Kraj"])
    N4 -->|T| N5{"5: nije Operater"}
    N4 -->|F| N10["10: Otkaži, sačuvaj, dohvati plaćanje"]
    N5 -->|T| N6["6: GetUserAsync(User)"]
    N5 -->|F| N10
    N6 --> N7{"7: korisnik == null"}
    N7 -->|T| N9["9: return Forbid()"]
    N7 -->|F| N8{"8: KorisnikId != korisnik.Id"}
    N8 -->|T| N9
    N8 -->|F| N10
    N9 --> N20
    N10 --> N11{"11: placanje != null"}
    N11 -->|T| N12["12: Refundiraj i sačuvaj plaćanje"]
    N11 -->|F| N13["13: TempData poruka"]
    N12 --> N13
    N13 --> N14{"14: email nije prazan"}
    N14 -->|T| N15["15: SendEmailAsync"]
    N14 -->|F| N16{"16: je Administrator"}
    N15 --> N16
    N16 -->|T| N18["18: return Index"]
    N16 -->|F| N17{"17: je Operater"}
    N17 -->|T| N18
    N17 -->|F| N19["19: return Moje"]
    N18 --> N20
    N19 --> N20
```