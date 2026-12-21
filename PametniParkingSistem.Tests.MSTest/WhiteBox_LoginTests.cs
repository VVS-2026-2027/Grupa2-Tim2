
using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Identity;
using Microsoft.AspNetCore.Mvc;
using Microsoft.Extensions.Logging;
using Microsoft.Extensions.Options;
using Microsoft.VisualStudio.TestTools.UnitTesting;
using Moq;
using PametniParkingSistem.Controllers;
using PametniParkingSistem.Enums;
using PametniParkingSistem.Models;
using PametniParkingSistem.ViewModels.Account;
using SignInResult = Microsoft.AspNetCore.Identity.SignInResult;

namespace PametniParkingSistem.Tests.MSTest;

[TestClass]
public class WhiteBox_LoginTests
{
    private Mock<UserManager<Korisnik>> _users = null!;
    private Mock<SignInManager<Korisnik>> _signIn = null!;
    private AccountController _controller = null!;

    [TestInitialize]
    public void Initialize()
    {
        var store = new Mock<IUserStore<Korisnik>>();

        _users = new Mock<UserManager<Korisnik>>(
            store.Object, null!, null!, null!,
            null!, null!, null!, null!, null!);

        var context = new Mock<IHttpContextAccessor>();
        var claims = new Mock<IUserClaimsPrincipalFactory<Korisnik>>();

        _signIn = new Mock<SignInManager<Korisnik>>(
            _users.Object,
            context.Object,
            claims.Object,
            Options.Create(new IdentityOptions()),
            new Mock<ILogger<SignInManager<Korisnik>>>().Object,
            new Mock<Microsoft.AspNetCore.Authentication.IAuthenticationSchemeProvider>().Object,
            new Mock<IUserConfirmation<Korisnik>>().Object);

        _controller = new AccountController(
            _users.Object, _signIn.Object);
    }

    private static LoginViewModel ValidanModel()
    {
        return new LoginViewModel
        {
            Email = "test@test.ba",
            Lozinka = "Sifra123!",
            ZapamtiMe = false
        };
    }

    private void PostaviAktivnogKorisnika()
    {
        _users.Setup(u => u.FindByEmailAsync(It.IsAny<string>()))
            .ReturnsAsync(new Korisnik
            {
                StatusNaloga = StatusNaloga.Aktivan,
                Uloga = Uloga.RegistrovaniKorisnik
            });
    }

    private void PostaviRezultatPrijave(SignInResult rezultat)
    {
        _signIn.Setup(s => s.PasswordSignInAsync(
            It.IsAny<string>(),
            It.IsAny<string>(),
            It.IsAny<bool>(),
            false))
            .ReturnsAsync(rezultat);
    }

    private void ProvjeriGresku(
        IActionResult rezultat,
        LoginViewModel model,
        string poruka)
    {
        Assert.IsInstanceOfType(rezultat, typeof(ViewResult));

        var view = (ViewResult)rezultat;

        Assert.AreSame(model, view.Model);
        Assert.IsFalse(_controller.ModelState.IsValid);

        Assert.AreEqual(
            poruka,
            _controller.ModelState[string.Empty]!
                .Errors[0].ErrorMessage);
    }

    // White box: Statement, Branch, Condition,
    // Basis Path i Path Coverage.
    // P1: 1-2-11-19.
    // Slučaj: model nije validan.
    [TestMethod]
    public async Task Login_NevalidanModel_VracaView()
    {
        // Arrange
        var model = ValidanModel();

        _controller.ModelState.AddModelError(
            "Email", "Neispravan email.");

        // Act
        var rezultat = await _controller.Login(model);

        // Assert
        Assert.IsInstanceOfType(rezultat, typeof(ViewResult));
        Assert.AreSame(model, ((ViewResult)rezultat).Model);

        _users.Verify(u => u.FindByEmailAsync(
            It.IsAny<string>()), Times.Never);

        _signIn.Verify(s => s.PasswordSignInAsync(
            It.IsAny<string>(),
            It.IsAny<string>(),
            It.IsAny<bool>(),
            It.IsAny<bool>()), Times.Never);
    }

    // White box: Statement, Branch, Condition,
    // Basis Path, Path Coverage i Data Flow.
    // P2: 1-2-3-4-12-19.
    // Slučaj: korisnik ne postoji.
    [TestMethod]
    public async Task Login_KorisnikNePostoji_VracaGresku()
    {
        // Arrange
        var model = ValidanModel();

        _users.Setup(u => u.FindByEmailAsync(model.Email))
            .ReturnsAsync((Korisnik?)null);

        // Act
        var rezultat = await _controller.Login(model);

        // Assert
        ProvjeriGresku(
            rezultat, model,
            "Neispravan email ili lozinka.");

        _users.Verify(u => u.FindByEmailAsync(model.Email),
            Times.Once);

        _signIn.Verify(s => s.PasswordSignInAsync(
            It.IsAny<string>(),
            It.IsAny<string>(),
            It.IsAny<bool>(),
            It.IsAny<bool>()), Times.Never);
    }

    // White box: Statement, Branch, Condition,
    // Basis Path, Path Coverage i Data Flow.
    // P3: 1-2-3-4-5-13-19.
    // Slučaj: korisnički nalog nije aktivan.
    [TestMethod]
    public async Task Login_NeaktivanNalog_VracaGresku()
    {
        // Arrange
        var model = ValidanModel();

        _users.Setup(u => u.FindByEmailAsync(model.Email))
            .ReturnsAsync(new Korisnik
            {
                StatusNaloga = StatusNaloga.Blokiran
            });

        // Act
        var rezultat = await _controller.Login(model);

        // Assert
        ProvjeriGresku(
            rezultat, model,
            "Korisnički nalog nije aktivan.");

        _signIn.Verify(s => s.PasswordSignInAsync(
            It.IsAny<string>(),
            It.IsAny<string>(),
            It.IsAny<bool>(),
            It.IsAny<bool>()), Times.Never);
    }

    // White box: Statement, Branch, Condition,
    // Basis Path, Path Coverage i Data Flow.
    // P4: 1-2-3-4-5-6-7-14-19.
    // Slučaj: uspješna prijava i upotreba uloge korisnika.
    [DataTestMethod]
    [DataRow(Uloga.Administrator, "Korisnik")]
    [DataRow(Uloga.Operater, "ParkingMjesto")]
    [DataRow(Uloga.RegistrovaniKorisnik, "Home")]
    public async Task Login_UspjesnaPrijava_PreusmjeravaPoUlozi(
        Uloga uloga, string ocekivaniKontroler)
    {
        // Arrange
        var model = ValidanModel();

        _users.Setup(u => u.FindByEmailAsync(model.Email))
            .ReturnsAsync(new Korisnik
            {
                StatusNaloga = StatusNaloga.Aktivan,
                Uloga = uloga
            });

        PostaviRezultatPrijave(SignInResult.Success);

        // Act
        var rezultat = await _controller.Login(model);

        // Assert
        Assert.IsInstanceOfType(
            rezultat, typeof(RedirectToActionResult));

        var redirect = (RedirectToActionResult)rezultat;

        Assert.AreEqual("Index", redirect.ActionName);
        Assert.AreEqual(ocekivaniKontroler, redirect.ControllerName);
        Assert.IsTrue(_controller.ModelState.IsValid);
    }

    // White box: Statement, Branch, Condition,
    // Basis Path i Path Coverage.
    // P5: 1-2-3-4-5-6-7-8-15-19.
    // Slučaj: result.IsLockedOut je true.
    [TestMethod]
    public async Task Login_ZakljucanNalog_VracaGresku()
    {
        // Arrange
        var model = ValidanModel();

        PostaviAktivnogKorisnika();
        PostaviRezultatPrijave(SignInResult.LockedOut);

        // Act
        var rezultat = await _controller.Login(model);

        // Assert
        ProvjeriGresku(
            rezultat, model,
            "Korisnički nalog je privremeno zaključan.");
    }

    // White box: Statement, Branch, Condition,
    // Basis Path i Path Coverage.
    // P6: 1-2-3-4-5-6-7-8-9-16-19.
    // Slučaj: result.IsNotAllowed je true.
    [TestMethod]
    public async Task Login_PrijavaNijeDozvoljena_VracaGresku()
    {
        // Arrange
        var model = ValidanModel();

        PostaviAktivnogKorisnika();
        PostaviRezultatPrijave(SignInResult.NotAllowed);

        // Act
        var rezultat = await _controller.Login(model);

        // Assert
        ProvjeriGresku(
            rezultat, model,
            "Prijava trenutno nije dozvoljena za ovaj nalog.");
    }

    // White box: Statement, Branch, Condition,
    // Basis Path i Path Coverage.
    // P7: 1-2-3-4-5-6-7-8-9-10-17-19.
    // Slučaj: result.RequiresTwoFactor je true.
    [TestMethod]
    public async Task Login_PotrebnaDodatnaPotvrda_VracaGresku()
    {
        // Arrange
        var model = ValidanModel();

        PostaviAktivnogKorisnika();
        PostaviRezultatPrijave(SignInResult.TwoFactorRequired);

        // Act
        var rezultat = await _controller.Login(model);

        // Assert
        ProvjeriGresku(
            rezultat, model,
            "Za ovaj nalog je potrebna dodatna potvrda prijave.");
    }

    // White box: Statement, Branch, Condition,
    // Basis Path i Path Coverage.
    // P8: 1-2-3-4-5-6-7-8-9-10-18-19.
    // Slučaj: svi uslovi rezultata prijave su false.
    [TestMethod]
    public async Task Login_NeispravnaLozinka_VracaGresku()
    {
        // Arrange
        var model = ValidanModel();

        PostaviAktivnogKorisnika();
        PostaviRezultatPrijave(SignInResult.Failed);

        // Act
        var rezultat = await _controller.Login(model);

        // Assert
        ProvjeriGresku(
            rezultat, model,
            "Neispravan email ili lozinka.");
    }

    // White box: Data Flow Testing.
    // Slučaj: vrijednosti model.Email, model.Lozinka
    // i model.ZapamtiMe ispravno se koriste u servisima.
    [DataTestMethod]
    [DataRow(true)]
    [DataRow(false)]
    public async Task Login_ValidanModel_ProsljedjujeTacnePodatke(
        bool zapamtiMe)
    {
        // Arrange
        var model = new LoginViewModel
        {
            Email = "korisnik@test.ba",
            Lozinka = "Test123!",
            ZapamtiMe = zapamtiMe
        };

        PostaviAktivnogKorisnika();
        PostaviRezultatPrijave(SignInResult.Success);

        // Act
        var rezultat = await _controller.Login(model);

        // Assert
        _users.Verify(u => u.FindByEmailAsync(
            model.Email), Times.Once);

        _signIn.Verify(s => s.PasswordSignInAsync(
            model.Email,
            model.Lozinka,
            model.ZapamtiMe,
            false), Times.Once);

        Assert.IsInstanceOfType(
            rezultat, typeof(RedirectToActionResult));
    }
}
