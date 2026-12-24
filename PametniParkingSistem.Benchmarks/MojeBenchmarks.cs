using BenchmarkDotNet.Attributes;
using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Identity;
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.ViewFeatures;
using Moq;
using PametniParkingSistem.Controllers;
using PametniParkingSistem.Enums;
using PametniParkingSistem.Models;
using PametniParkingSistem.Services.Interfaces;
using System.Security.Claims;

namespace PametniParkingSistem.Benchmarks;

[MemoryDiagnoser]
[SimpleJob(launchCount: 1, warmupCount: 5, iterationCount: 15, invocationCount: 4096)]
public class MojeBenchmark
{
    private RezervacijaController _kontroler = null!;
    private Mock<IRezervacijaService> _servis = null!;
    private Mock<UserManager<Korisnik>> _korisnici = null!;

    [GlobalSetup]
    public void Setup()
    {
        var korisnik = new Korisnik { Id = "korisnik-1" };
        var statusi = Enum.GetValues<StatusRezervacije>();
        var lista = Enumerable.Range(0, 1000)
            .Select(i => new Rezervacija
            {
                Id = i + 1,
                StatusRezervacije = statusi[i % statusi.Length],
                DatumKreiranja = new DateTime(2026, 1, 1).AddMinutes(i)
            })
            .ToList();

        _servis = new Mock<IRezervacijaService>();
        _servis.Setup(s => s.GetIstekleAktivneRezervacijeAsync())
            .ReturnsAsync(new List<Rezervacija>());
        _servis.Setup(s => s.GetByKorisnikIdAsync(korisnik.Id)).ReturnsAsync(lista);

        _korisnici = new Mock<UserManager<Korisnik>>(
            new Mock<IUserStore<Korisnik>>().Object,
            null!, null!, null!, null!, null!, null!, null!, null!);
        _korisnici.Setup(k => k.GetUserAsync(It.IsAny<ClaimsPrincipal>()))
            .ReturnsAsync(korisnik);

        var kontekst = new DefaultHttpContext
        {
            User = new ClaimsPrincipal(new ClaimsIdentity("Test"))
        };

        _kontroler = new RezervacijaController(
            _servis.Object,
            Mock.Of<IParkingMjestoService>(),
            _korisnici.Object,
            Mock.Of<IPlacanjeService>(),
            Mock.Of<IEmailSenderService>())
        {
            ControllerContext = new ControllerContext { HttpContext = kontekst },
            TempData = new TempDataDictionary(kontekst, Mock.Of<ITempDataProvider>())
        };
    }

    // Moq pamti svaki poziv, pa se historija čisti da ne utiče na mjerenje
    [IterationCleanup]
    public void Ocisti()
    {
        _servis.Invocations.Clear();
        _korisnici.Invocations.Clear();
    }

    [Benchmark(Baseline = true)]
    public IActionResult Original() => _kontroler.Moje("Aktivne").GetAwaiter().GetResult();

    [Benchmark]
    public IActionResult Tuning1() => _kontroler.Moje1("Aktivne").GetAwaiter().GetResult();

    [Benchmark]
    public IActionResult Tuning2() => _kontroler.Moje2("Aktivne").GetAwaiter().GetResult();

    [Benchmark]
    public IActionResult Tuning3() => _kontroler.Moje3("Aktivne").GetAwaiter().GetResult();
}