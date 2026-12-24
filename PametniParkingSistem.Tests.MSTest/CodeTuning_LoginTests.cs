using System;
using System.Threading.Tasks;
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
public class CodeTuning_LoginTests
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

    private Task<IActionResult> Pokreni(int verzija, LoginViewModel model) => verzija switch
    {
        0 => _controller.Login(model),
        1 => _controller.Login1(model),
        2 => _controller.Login2(model),
        3 => _controller.Login3(model),
        4 => _controller.LoginRefactored(model),
        _ => throw new ArgumentOutOfRangeException(nameof(verzija))
    };

    private static LoginViewModel Model(bool zapamti = false) => new LoginViewModel
    {
        Email = "test@test.ba",
        Lozinka = "Sifra123!",
        ZapamtiMe = zapamti
    };

    private Korisnik Postavi(LoginViewModel model, Uloga uloga, SignInResult rezultat,
        string? normalizovanoIme = "TEST@TEST.BA", string? normalizacija = "TEST@TEST.BA")
    {
        var korisnik = new Korisnik
        {
            Email = model.Email,
            UserName = model.Email,
            NormalizedUserName = normalizovanoIme,
            StatusNaloga = StatusNaloga.Aktivan,
            Uloga = uloga
        };
        _users.Setup(u => u.FindByEmailAsync(model.Email)).ReturnsAsync(korisnik);
        _users.Setup(u => u.NormalizeName(model.Email)).Returns(normalizacija);
        _signIn.Setup(s => s.PasswordSignInAsync(model.Email, model.Lozinka,
            model.ZapamtiMe, false)).ReturnsAsync(rezultat);
        _signIn.Setup(s => s.PasswordSignInAsync(korisnik, model.Lozinka,
            model.ZapamtiMe, false)).ReturnsAsync(rezultat);
        return korisnik;
    }


    private void ProvjeriPozive(
        LoginViewModel model,
        Korisnik korisnik,
        bool koristiObjekat)
    {
        _users.Verify(
            u => u.FindByEmailAsync(model.Email),
            Times.Once);

        _signIn.Verify(
            s => s.PasswordSignInAsync(
                model.Email,
                model.Lozinka,
                model.ZapamtiMe,
                false),
            koristiObjekat ? Times.Never() : Times.Once());

        _signIn.Verify(
            s => s.PasswordSignInAsync(
                korisnik,
                model.Lozinka,
                model.ZapamtiMe,
                false),
            koristiObjekat ? Times.Once() : Times.Never());

        _signIn.Verify(
            s => s.PasswordSignInAsync(
                It.IsAny<string>(),
                It.IsAny<string>(),
                It.IsAny<bool>(),
                It.IsAny<bool>()),
            koristiObjekat ? Times.Never() : Times.Once());

        _signIn.Verify(
            s => s.PasswordSignInAsync(
                It.IsAny<Korisnik>(),
                It.IsAny<string>(),
                It.IsAny<bool>(),
                It.IsAny<bool>()),
            koristiObjekat ? Times.Once() : Times.Never());
    }


    private void BezAutentikacije()
    {
        _signIn.Verify(s => s.PasswordSignInAsync(It.IsAny<string>(), It.IsAny<string>(),
            It.IsAny<bool>(), It.IsAny<bool>()), Times.Never);
        _signIn.Verify(s => s.PasswordSignInAsync(It.IsAny<Korisnik>(), It.IsAny<string>(),
            It.IsAny<bool>(), It.IsAny<bool>()), Times.Never);
    }

    private void ProvjeriView(IActionResult rezultat, LoginViewModel model, int verzija)
    {
        Assert.IsInstanceOfType(rezultat, typeof(ViewResult));
        var view = (ViewResult)rezultat;
        Assert.AreSame(model, view.Model);
        Assert.AreEqual(verzija == 0 ? null : "Login", view.ViewName);
        Assert.IsFalse(_controller.ModelState.IsValid);
    }

    private void ProvjeriGresku(IActionResult rezultat, LoginViewModel model, int verzija, string poruka)
    {
        ProvjeriView(rezultat, model, verzija);
        Assert.AreEqual(poruka, _controller.ModelState[string.Empty]!.Errors[0].ErrorMessage);
    }

    private void ProvjeriRedirect(IActionResult rezultat, string kontroler)
    {
        Assert.IsInstanceOfType(rezultat, typeof(RedirectToActionResult));
        var redirect = (RedirectToActionResult)rezultat;
        Assert.AreEqual("Index", redirect.ActionName);
        Assert.AreEqual(kontroler, redirect.ControllerName);
        Assert.IsTrue(_controller.ModelState.IsValid);
    }

    [DataTestMethod]
    [DataRow(0)]
    [DataRow(1)]
    [DataRow(2)]
    [DataRow(3)]
    [DataRow(4)]

    public async Task NevalidanModel(int verzija)
    {
        var model = Model();
        _controller.ModelState.AddModelError("Email", "Neispravan email.");
        ProvjeriView(await Pokreni(verzija, model), model, verzija);
        _users.Verify(u => u.FindByEmailAsync(It.IsAny<string>()), Times.Never);
        BezAutentikacije();
    }

    [DataTestMethod]
    [DataRow(0)]
    [DataRow(1)]
    [DataRow(2)]
    [DataRow(3)]
    [DataRow(4)]

    public async Task KorisnikNePostoji(int verzija)
    {
        var model = Model();
        _users.Setup(u => u.FindByEmailAsync(model.Email)).ReturnsAsync((Korisnik?)null);
        ProvjeriGresku(await Pokreni(verzija, model), model, verzija, "Neispravan email ili lozinka.");
        _users.Verify(u => u.FindByEmailAsync(model.Email), Times.Once);
        BezAutentikacije();
    }

    [DataTestMethod]
    [DataRow(0)]
    [DataRow(1)]
    [DataRow(2)]
    [DataRow(3)]
    [DataRow(4)]

    public async Task NeaktivanNalog(int verzija)
    {
        var model = Model();
        _users.Setup(u => u.FindByEmailAsync(model.Email)).ReturnsAsync(new Korisnik
        { StatusNaloga = StatusNaloga.Blokiran });
        ProvjeriGresku(await Pokreni(verzija, model), model, verzija, "Korisnički nalog nije aktivan.");
        _users.Verify(u => u.FindByEmailAsync(model.Email), Times.Once);
        BezAutentikacije();
    }

    [DataTestMethod]
    [DataRow(0, Uloga.Administrator, "Korisnik")]
    [DataRow(0, Uloga.Operater, "ParkingMjesto")]
    [DataRow(0, Uloga.RegistrovaniKorisnik, "Home")]
    [DataRow(1, Uloga.Administrator, "Korisnik")]
    [DataRow(1, Uloga.Operater, "ParkingMjesto")]
    [DataRow(1, Uloga.RegistrovaniKorisnik, "Home")]
    [DataRow(2, Uloga.Administrator, "Korisnik")]
    [DataRow(2, Uloga.Operater, "ParkingMjesto")]
    [DataRow(2, Uloga.RegistrovaniKorisnik, "Home")]
    [DataRow(3, Uloga.Administrator, "Korisnik")]
    [DataRow(3, Uloga.Operater, "ParkingMjesto")]
    [DataRow(3, Uloga.RegistrovaniKorisnik, "Home")]
    [DataRow(4, Uloga.Administrator, "Korisnik")]
    [DataRow(4, Uloga.Operater, "ParkingMjesto")]
    [DataRow(4, Uloga.RegistrovaniKorisnik, "Home")]
    public async Task UspjesnaPrijava(int verzija, Uloga uloga, string kontroler)
    {
        var model = Model();
        var korisnik = Postavi(model, uloga, SignInResult.Success);
        ProvjeriRedirect(await Pokreni(verzija, model), kontroler);
        ProvjeriPozive(model, korisnik, verzija == 2 || verzija == 3);
    }

    [DataTestMethod]
    [DataRow(0)]
    [DataRow(1)]
    [DataRow(2)]
    [DataRow(3)]
    [DataRow(4)]
    public async Task ZakljucanNalog(int verzija)
    {
        var model = Model();
        var korisnik = Postavi(model, Uloga.RegistrovaniKorisnik, SignInResult.LockedOut);
        ProvjeriGresku(await Pokreni(verzija, model), model, verzija, "Korisnički nalog je privremeno zaključan.");
        ProvjeriPozive(model, korisnik, verzija == 2 || verzija == 3);
    }

    [DataTestMethod]
    [DataRow(0)]
    [DataRow(1)]
    [DataRow(2)]
    [DataRow(3)]
    [DataRow(4)]
    public async Task PrijavaNijeDozvoljena(int verzija)
    {
        var model = Model();
        var korisnik = Postavi(model, Uloga.RegistrovaniKorisnik, SignInResult.NotAllowed);
        ProvjeriGresku(await Pokreni(verzija, model), model, verzija, "Prijava trenutno nije dozvoljena za ovaj nalog.");
        ProvjeriPozive(model, korisnik, verzija == 2 || verzija == 3);
    }

    [DataTestMethod]
    [DataRow(0)]
    [DataRow(1)]
    [DataRow(2)]
    [DataRow(3)]
    [DataRow(4)]
    public async Task DodatnaPotvrda(int verzija)
    {
        var model = Model();
        var korisnik = Postavi(model, Uloga.RegistrovaniKorisnik, SignInResult.TwoFactorRequired);
        ProvjeriGresku(await Pokreni(verzija, model), model, verzija, "Za ovaj nalog je potrebna dodatna potvrda prijave.");
        ProvjeriPozive(model, korisnik, verzija == 2 || verzija == 3);
    }

    [DataTestMethod]
    [DataRow(0)]
    [DataRow(1)]
    [DataRow(2)]
    [DataRow(3)]
    [DataRow(4)]
    public async Task NeispravnaLozinka(int verzija)
    {
        var model = Model();
        var korisnik = Postavi(model, Uloga.RegistrovaniKorisnik, SignInResult.Failed);
        ProvjeriGresku(await Pokreni(verzija, model), model, verzija, "Neispravan email ili lozinka.");
        ProvjeriPozive(model, korisnik, verzija == 2 || verzija == 3);
    }

    [DataTestMethod]
    [DataRow(0, true)]
    [DataRow(0, false)]
    [DataRow(1, true)]
    [DataRow(1, false)]
    [DataRow(2, true)]
    [DataRow(2, false)]
    [DataRow(3, true)]
    [DataRow(3, false)]
    [DataRow(4, true)]
    [DataRow(4, false)]
    public async Task ProsljedjujeTacnePodatke(int verzija, bool zapamti)
    {
        var model = Model(zapamti);
        var korisnik = Postavi(model, Uloga.RegistrovaniKorisnik, SignInResult.Success);
        ProvjeriRedirect(await Pokreni(verzija, model), "Home");
        ProvjeriPozive(model, korisnik, verzija == 2 || verzija == 3);
    }

    [DataTestMethod]
    [DataRow(2, "TEST@TEST.BA", "TEST@TEST.BA", true)]
    [DataRow(2, "DRUGO", "TEST@TEST.BA", false)]
    [DataRow(2, null, null, false)]
    [DataRow(3, "TEST@TEST.BA", "TEST@TEST.BA", true)]
    [DataRow(3, "DRUGO", "TEST@TEST.BA", false)]
    [DataRow(3, null, null, false)]
    public async Task OdabirOverloada(int verzija, string? ime, string? normalizacija, bool koristiObjekat)
    {
        var model = Model();
        var korisnik = Postavi(model, Uloga.RegistrovaniKorisnik, SignInResult.Success, ime, normalizacija);
        ProvjeriRedirect(await Pokreni(verzija, model), "Home");
        ProvjeriPozive(model, korisnik, koristiObjekat);
        _users.Verify(u => u.NormalizeName(model.Email), Times.Once);
    }
}
