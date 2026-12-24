using System.Security.Claims;
using BenchmarkDotNet.Attributes;
using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Identity;
using Microsoft.AspNetCore.Mvc;
using Moq;
using PametniParkingSistem.Controllers;
using PametniParkingSistem.Enums;
using PametniParkingSistem.Models;
using PametniParkingSistem.Services.Interfaces;

namespace PametniParkingSistem.Benchmarks;

/// <summary>
/// Mjerenje vremena i alocirane memorije za HomeController.Index() i njegove code tuning verzije (Projekat 2, Sarah).
/// Pokretanje: dotnet run -c Release --project PametniParkingSistem.Benchmarks -- --filter "*HomeIndexBenchmarks*"
/// </summary>
[MemoryDiagnoser]
[SimpleJob(launchCount: 1, warmupCount: 5, iterationCount: 15, invocationCount: 512)]
public class HomeIndexBenchmarks
{
    private HomeController _kontroler = null!;
    private Mock<IRecenzijaService> _recenzijaServis = null!;
    private Mock<IRezervacijaService> _rezervacijaServis = null!;
    private Mock<IParkingMjestoService> _mjestoServis = null!;
    private Mock<IKorisnikService> _korisnikServis = null!;
    private Mock<IPlacanjeService> _placanjeServis = null!;
    private Mock<UserManager<Korisnik>> _userManager = null!;

    [Params(100, 1000, 10000)]
    public int BrojStavki { get; set; }

    [GlobalSetup]
    public void Setup()
    {
        var slucajni = new Random(12345);
        var pocetak = new DateTime(2030, 1, 1);

        var recenzije = new List<Recenzija>(BrojStavki);
        var rezervacije = new List<Rezervacija>(BrojStavki);
        var mjesta = new List<ParkingMjesto>(BrojStavki);
        var korisnici = new List<Korisnik>(BrojStavki);
        var placanja = new List<Placanje>(BrojStavki);
        var statusi = new[] { StatusRezervacije.Aktivna, StatusRezervacije.Zavrsena, StatusRezervacije.Otkazana, StatusRezervacije.Kreirana };

        for (int i = 0; i < BrojStavki; i++)
        {
            recenzije.Add(new Recenzija { Id = i, Ocjena = slucajni.Next(1, 6), Datum = pocetak.AddMinutes(slucajni.Next(0, 100000)) });
            rezervacije.Add(new Rezervacija
            {
                Id = i,
                StatusRezervacije = statusi[slucajni.Next(statusi.Length)],
                DatumKreiranja = pocetak.AddMinutes(slucajni.Next(0, 100000)),
                VrijemePocetka = pocetak.AddMinutes(slucajni.Next(0, 100000))
            });
            mjesta.Add(new ParkingMjesto { Id = i, Status = slucajni.Next(0, 4) == 0 ? StatusMjesta.VanFunkcije : StatusMjesta.Slobodno });
            korisnici.Add(new Korisnik { Id = "k" + i, DatumRegistracije = pocetak.AddMinutes(slucajni.Next(0, 100000)) });
            placanja.Add(new Placanje
            {
                Id = i,
                Iznos = slucajni.Next(1, 100),
                StatusPlacanja = (StatusPlacanja)slucajni.Next(0, 4),
                DatumPlacanja = pocetak.AddMinutes(slucajni.Next(0, 100000))
            });
        }

        _recenzijaServis = new Mock<IRecenzijaService>();
        _recenzijaServis.Setup(s => s.GetAllAsync()).ReturnsAsync(recenzije);
        _rezervacijaServis = new Mock<IRezervacijaService>();
        _rezervacijaServis.Setup(s => s.GetAllAsync()).ReturnsAsync(rezervacije);
        _rezervacijaServis.Setup(s => s.GetByKorisnikIdAsync("k-1")).ReturnsAsync(rezervacije);
        _mjestoServis = new Mock<IParkingMjestoService>();
        _mjestoServis.Setup(s => s.GetAllAsync()).ReturnsAsync(mjesta);
        _korisnikServis = new Mock<IKorisnikService>();
        _korisnikServis.Setup(s => s.GetAllAsync()).ReturnsAsync(korisnici);
        _placanjeServis = new Mock<IPlacanjeService>();
        _placanjeServis.Setup(s => s.GetAllAsync()).ReturnsAsync(placanja);

        _userManager = new Mock<UserManager<Korisnik>>(
            Mock.Of<IUserStore<Korisnik>>(), null!, null!, null!, null!, null!, null!, null!, null!);
        _userManager.Setup(m => m.GetUserAsync(It.IsAny<ClaimsPrincipal>())).ReturnsAsync(new Korisnik { Id = "k-1" });

        _kontroler = new HomeController(
            _recenzijaServis.Object, _rezervacijaServis.Object, _mjestoServis.Object,
            _korisnikServis.Object, _placanjeServis.Object, _userManager.Object);
        _kontroler.ControllerContext = new ControllerContext
        {
            HttpContext = new DefaultHttpContext
            {
                User = new ClaimsPrincipal(new ClaimsIdentity(new[] { new Claim(ClaimTypes.Role, "Korisnik") }, "TestAuth"))
            }
        };
    }

    // Moq pamti svaki poziv; brisanjem poziva nakon svake iteracije mjerenje ne raste s vremenom.
    [IterationCleanup]
    public void Ocisti()
    {
        _recenzijaServis.Invocations.Clear();
        _rezervacijaServis.Invocations.Clear();
        _mjestoServis.Invocations.Clear();
        _korisnikServis.Invocations.Clear();
        _placanjeServis.Invocations.Clear();
        _userManager.Invocations.Clear();
    }

    [Benchmark(Baseline = true, Description = "Index (original)")]
    public Task<IActionResult> Original() => _kontroler.Index();

    [Benchmark(Description = "Index1 (spajanje petlji)")]
    public Task<IActionResult> Verzija1() => _kontroler.Index1();

    [Benchmark(Description = "Index2 (top-N umjesto sortiranja)")]
    public Task<IActionResult> Verzija2() => _kontroler.Index2();

    [Benchmark(Description = "Index3 (petlje umjesto LINQ)")]
    public Task<IActionResult> Verzija3() => _kontroler.Index3();

    [Benchmark(Description = "IndexRefaktorisan")]
    public Task<IActionResult> Refaktorisan() => _kontroler.IndexRefaktorisan();
}
