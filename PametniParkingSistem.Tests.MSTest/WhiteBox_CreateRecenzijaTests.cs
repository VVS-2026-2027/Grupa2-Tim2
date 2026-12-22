using System.Security.Claims;
using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Identity;
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.ViewFeatures;
using Moq;
using PametniParkingSistem.Controllers;
using PametniParkingSistem.Enums;
using PametniParkingSistem.Models;
using PametniParkingSistem.Services.Interfaces;

namespace PametniParkingSistem.Tests.MSTest
{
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

    [TestClass]
    public class WhiteBox_Create1Tests : WhiteBoxCreateTestovi
    {
        protected override Task<IActionResult> Pozovi(int rezervacijaId, Recenzija recenzija) =>
            Controller.Create1(rezervacijaId, recenzija);
    }

    [TestClass]
    public class WhiteBox_Create2Tests : WhiteBoxCreateTestovi
    {
        protected override Task<IActionResult> Pozovi(int rezervacijaId, Recenzija recenzija) =>
            Controller.Create2(rezervacijaId, recenzija);
    }

    [TestClass]
    public class WhiteBox_Create3Tests : WhiteBoxCreateTestovi
    {
        protected override Task<IActionResult> Pozovi(int rezervacijaId, Recenzija recenzija) =>
            Controller.Create3(rezervacijaId, recenzija);
    }

    [TestClass]
    public class WhiteBox_CreateRefaktorisan1Tests : WhiteBoxCreateTestovi
    {
        protected override Task<IActionResult> Pozovi(int rezervacijaId, Recenzija recenzija) =>
            Controller.CreateRefaktorisan1(rezervacijaId, recenzija);
    }

    [TestClass]
    public class WhiteBox_CreateRefaktorisan2Tests : WhiteBoxCreateTestovi
    {
        protected override Task<IActionResult> Pozovi(int rezervacijaId, Recenzija recenzija) =>
            Controller.CreateRefaktorisan2(rezervacijaId, recenzija);
    }

    [TestClass]
    public class WhiteBox_CreateRefaktorisanTests : WhiteBoxCreateTestovi
    {
        protected override Task<IActionResult> Pozovi(int rezervacijaId, Recenzija recenzija) =>
            Controller.CreateRefaktorisan(rezervacijaId, recenzija);
    }
}
