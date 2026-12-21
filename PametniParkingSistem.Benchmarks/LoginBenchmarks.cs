
using BenchmarkDotNet.Attributes;
using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Identity;
using Microsoft.AspNetCore.Mvc;
using Microsoft.Extensions.Logging;
using Microsoft.Extensions.Options;
using Microsoft.AspNetCore.Authentication;
using Moq;
using PametniParkingSistem.Controllers;
using PametniParkingSistem.Enums;
using PametniParkingSistem.Models;
using PametniParkingSistem.ViewModels.Account;
using SignInResult = Microsoft.AspNetCore.Identity.SignInResult;

namespace PametniParkingSistem.Benchmarks;

[MemoryDiagnoser]
[SimpleJob(
    launchCount: 3,
    warmupCount: 5,
    iterationCount: 15,
    invocationCount: 524288)]
public class LoginBenchmarks
{
    private AccountController _controller = null!;
    private LoginViewModel _model = null!;
    private Mock<UserManager<Korisnik>> _usersMock = null!;
    private Mock<SignInManager<Korisnik>> _signInMock = null!;

    [IterationCleanup]
    public void Cleanup()
    {
        _usersMock.Invocations.Clear();
        _signInMock.Invocations.Clear();
    }
    [Params("NevalidanModel", "UspjesnaPrijava", "NeispravnaLozinka")]
    public string Scenario { get; set; } = "";

    [GlobalSetup]
    public void Setup()
    {
        var store = new Mock<IUserStore<Korisnik>>();

        var users = new Mock<UserManager<Korisnik>>(
            store.Object,
            null!, null!, null!,
            null!, null!, null!, null!, null!);

        var context = new Mock<IHttpContextAccessor>();

        var claims =
            new Mock<IUserClaimsPrincipalFactory<Korisnik>>();

        var signIn = new Mock<SignInManager<Korisnik>>(
            users.Object,
            context.Object,
            claims.Object,
            Options.Create(new IdentityOptions()),
            new Mock<ILogger<SignInManager<Korisnik>>>().Object,
            new Mock<IAuthenticationSchemeProvider>().Object,
            new Mock<IUserConfirmation<Korisnik>>().Object);

        // Sprečavanje akumuliranja Moq poziva tokom benchmarka
        users.Invocations.Clear();
        signIn.Invocations.Clear();

        _model = new LoginViewModel
        {
            Email = "test@test.ba",
            Lozinka = "Test123!",
            ZapamtiMe = false
        };

        var korisnik = new Korisnik
        {
            Email = _model.Email,
            UserName = _model.Email,
            NormalizedUserName = _model.Email.ToUpperInvariant(),
            StatusNaloga = StatusNaloga.Aktivan,
            Uloga = Uloga.RegistrovaniKorisnik
        };

        users.Setup(u => u.FindByEmailAsync(_model.Email))
            .ReturnsAsync(korisnik);

        users.Setup(u => u.NormalizeName(_model.Email))
            .Returns(korisnik.NormalizedUserName);

        var rezultat = Scenario == "NeispravnaLozinka"
            ? SignInResult.Failed
            : SignInResult.Success;

        signIn.Setup(s => s.PasswordSignInAsync(
                It.IsAny<string>(),
                It.IsAny<string>(),
                It.IsAny<bool>(),
                false))
            .ReturnsAsync(rezultat);

        signIn.Setup(s => s.PasswordSignInAsync(
                It.IsAny<Korisnik>(),
                It.IsAny<string>(),
                It.IsAny<bool>(),
                false))
            .ReturnsAsync(rezultat);

        _controller = new AccountController(
            users.Object,
            signIn.Object);
        _usersMock = users;
        _signInMock = signIn;
    }

    private void PripremiIzvrsavanje()
    {
        _controller.ModelState.Clear();

        if (Scenario == "NevalidanModel")
        {
            _controller.ModelState.AddModelError(
                "Email", "Neispravan email.");
        }
    }

    [Benchmark(Baseline = true)]
    public Task<IActionResult> Login()
    {
        PripremiIzvrsavanje();
        return _controller.Login(_model);
    }

    [Benchmark]
    public Task<IActionResult> Login1()
    {
        PripremiIzvrsavanje();
        return _controller.Login1(_model);
    }

    [Benchmark]
    public Task<IActionResult> Login2()
    {
        PripremiIzvrsavanje();
        return _controller.Login2(_model);
    }

    [Benchmark]
    public Task<IActionResult> Login3()
    {
        PripremiIzvrsavanje();
        return _controller.Login3(_model);
    }
}
