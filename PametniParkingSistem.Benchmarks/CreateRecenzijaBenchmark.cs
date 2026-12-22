using System.Security.Claims;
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

namespace PametniParkingSistem.Benchmarks;

[MemoryDiagnoser]
[SimpleJob(launchCount: 3, warmupCount: 5, iterationCount: 15, invocationCount: 16384)]
public class CreateRecenzijaBenchmark
{
    private RecenzijaController _controller = null!;
    private Recenzija _recenzija = null!;
    private Mock<IRecenzijaService> _service = null!;
    private Mock<IRezervacijaService> _rezervacije = null!;
    private Mock<UserManager<Korisnik>> _users = null!;

    [Params("Uspjeh", "NevalidanModel", "VecPostoji")]
    public string Scenario { get; set; } = "";

    [GlobalSetup]
    public void Setup()
    {
        var korisnik = new Korisnik { Id = "korisnik1" };

        _users = new Mock<UserManager<Korisnik>>(
            new Mock<IUserStore<Korisnik>>().Object,
            null!, null!, null!, null!, null!, null!, null!, null!);
        _users.Setup(u => u.GetUserAsync(It.IsAny<ClaimsPrincipal>())).ReturnsAsync(korisnik);

        _rezervacije = new Mock<IRezervacijaService>();
        _rezervacije.Setup(s => s.GetByIdAsync(10)).ReturnsAsync(new Rezervacija
        {
            Id = 10,
            KorisnikId = korisnik.Id,
            StatusRezervacije = StatusRezervacije.Zavrsena
        });

        _service = new Mock<IRecenzijaService>();
        _service.Setup(s => s.ExistsForRezervacijaAsync(10)).ReturnsAsync(Scenario == "VecPostoji");

        var http = new DefaultHttpContext();
        _controller = new RecenzijaController(_service.Object, _rezervacije.Object, _users.Object)
        {
            ControllerContext = new ControllerContext { HttpContext = http },
            TempData = new TempDataDictionary(http, Mock.Of<ITempDataProvider>())
        };

        if (Scenario == "NevalidanModel")
            _controller.ModelState.AddModelError("Ocjena", "Neispravna ocjena.");

        _recenzija = new Recenzija { Ocjena = 5, Komentar = "Test" };
    }

    // Moq pamti svaki poziv, pa se lista čisti da ne raste između iteracija.
    [IterationCleanup]
    public void Cleanup()
    {
        _service.Invocations.Clear();
        _rezervacije.Invocations.Clear();
        _users.Invocations.Clear();
    }

    private RecenzijaController Pripremi()
    {
        _controller.TempData.Clear();
        return _controller;
    }

    [Benchmark(Baseline = true)]
    public IActionResult Create() => Pripremi().Create(10, _recenzija).GetAwaiter().GetResult();

    [Benchmark]
    public IActionResult Create1() => Pripremi().Create1(10, _recenzija).GetAwaiter().GetResult();

    [Benchmark]
    public IActionResult Create2() => Pripremi().Create2(10, _recenzija).GetAwaiter().GetResult();

    [Benchmark]
    public IActionResult Create3() => Pripremi().Create3(10, _recenzija).GetAwaiter().GetResult();

    [Benchmark]
    public IActionResult CreateRefaktorisan1() => Pripremi().CreateRefaktorisan1(10, _recenzija).GetAwaiter().GetResult();

    [Benchmark]
    public IActionResult CreateRefaktorisan2() => Pripremi().CreateRefaktorisan2(10, _recenzija).GetAwaiter().GetResult();

    [Benchmark]
    public IActionResult CreateRefaktorisan() => Pripremi().CreateRefaktorisan(10, _recenzija).GetAwaiter().GetResult();
}
