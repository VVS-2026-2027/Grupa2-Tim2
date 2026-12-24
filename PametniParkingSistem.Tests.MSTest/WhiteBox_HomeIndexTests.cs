using System.Security.Claims;
using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Identity;
using Microsoft.AspNetCore.Mvc;
using Moq;
using PametniParkingSistem.Controllers;
using PametniParkingSistem.Enums;
using PametniParkingSistem.Models;
using PametniParkingSistem.Services.Interfaces;

namespace PametniParkingSistem.Tests.MSTest
{
    /// <summary>
    /// White box testovi za HomeController.Index() (Projekat 2, Sarah).
    /// Kontrolni graf metode ima 13 čvorova i 18 grana, V(G) = 7.
    /// Čvorovi odlučivanja: 2 (recenzije.Any()), 6 (Identity != null), 7 (IsAuthenticated),
    /// 8 (nije Administrator), 9 (nije Operater), 11 (korisnik != null).
    /// </summary>
    [TestClass]
    [TestCategory("WhiteBox")]
    public class WhiteBox_HomeIndexTests
    {
        private Mock<IRecenzijaService> _recenzijaServis = null!;
        private Mock<IRezervacijaService> _rezervacijaServis = null!;
        private Mock<IParkingMjestoService> _mjestoServis = null!;
        private Mock<IKorisnikService> _korisnikServis = null!;
        private Mock<IPlacanjeService> _placanjeServis = null!;
        private Mock<UserManager<Korisnik>> _userManager = null!;
        private HomeController _kontroler = null!;

        [TestInitialize]
        public void Pripremi()
        {
            _recenzijaServis = new Mock<IRecenzijaService>();
            _rezervacijaServis = new Mock<IRezervacijaService>();
            _mjestoServis = new Mock<IParkingMjestoService>();
            _korisnikServis = new Mock<IKorisnikService>();
            _placanjeServis = new Mock<IPlacanjeService>();
            _userManager = new Mock<UserManager<Korisnik>>(
                Mock.Of<IUserStore<Korisnik>>(), null!, null!, null!, null!, null!, null!, null!, null!);

            _recenzijaServis.Setup(s => s.GetAllAsync()).ReturnsAsync(new List<Recenzija>());
            _rezervacijaServis.Setup(s => s.GetAllAsync()).ReturnsAsync(new List<Rezervacija>());
            _mjestoServis.Setup(s => s.GetAllAsync()).ReturnsAsync(new List<ParkingMjesto>());
            _korisnikServis.Setup(s => s.GetAllAsync()).ReturnsAsync(new List<Korisnik>());
            _placanjeServis.Setup(s => s.GetAllAsync()).ReturnsAsync(new List<Placanje>());

            _kontroler = new HomeController(
                _recenzijaServis.Object, _rezervacijaServis.Object, _mjestoServis.Object,
                _korisnikServis.Object, _placanjeServis.Object, _userManager.Object);
        }

        [TestCleanup]
        public void Pocisti()
        {
            _kontroler.Dispose();
        }

        private void PostaviKorisnika(ClaimsPrincipal korisnik)
        {
            _kontroler.ControllerContext = new ControllerContext
            {
                HttpContext = new DefaultHttpContext { User = korisnik }
            };
        }

        private void PostaviJednuRecenziju()
        {
            _recenzijaServis.Setup(s => s.GetAllAsync()).ReturnsAsync(new List<Recenzija>
            {
                new Recenzija { Ocjena = 4, Datum = new DateTime(2030, 1, 1) }
            });
        }

        private static ClaimsPrincipal ObicanKorisnik() =>
            new ClaimsPrincipal(new ClaimsIdentity(new[] { new Claim(ClaimTypes.Role, "Korisnik") }, "TestAuth"));

        private static ClaimsPrincipal PrijavljenSaUlogom(string uloga) =>
            new ClaimsPrincipal(new ClaimsIdentity(new[] { new Claim(ClaimTypes.Role, uloga) }, "TestAuth"));

        private void PostaviPrijavljenogKorisnikaSaRezervacijama(List<Rezervacija> rezervacije)
        {
            PostaviKorisnika(ObicanKorisnik());
            var korisnik = new Korisnik { Id = "k-1" };
            _userManager.Setup(m => m.GetUserAsync(It.IsAny<ClaimsPrincipal>())).ReturnsAsync(korisnik);
            _rezervacijaServis.Setup(s => s.GetByKorisnikIdAsync("k-1")).ReturnsAsync(rezervacije);
        }

        // =====================================================================
        //  Bazne putanje (basis path), po jedan test za svaku od 7 putanja
        // =====================================================================

        // White box: bazne putanje, P1 (1-2-3-5-6-7-8-9-10-11-12-13), pokrivanje putanje:
        // recenzije postoje, korisnik je prijavljen, nije Administrator ni Operater, korisnik postoji.
        [TestMethod]
        public async Task Index_P1_ObicanKorisnikSaRecenzijama_PopunjavaSvePodatke()
        {
            _recenzijaServis.Setup(s => s.GetAllAsync()).ReturnsAsync(new List<Recenzija>
            {
                new Recenzija { Ocjena = 4, Datum = new DateTime(2030, 1, 1) },
                new Recenzija { Ocjena = 5, Datum = new DateTime(2030, 1, 2) }
            });
            PostaviPrijavljenogKorisnikaSaRezervacijama(new List<Rezervacija>
            {
                new Rezervacija { StatusRezervacije = StatusRezervacije.Aktivna, VrijemePocetka = new DateTime(2030, 2, 1) }
            });

            var rezultat = await _kontroler.Index();

            Assert.IsInstanceOfType(rezultat, typeof(ViewResult));
            Assert.AreEqual(4.5, (double)_kontroler.ViewBag.ProsjecnaOcjena);
            Assert.AreEqual(1, (int)_kontroler.ViewBag.MojeRezervacijeCount);
            Assert.IsNotNull(_kontroler.ViewData["MojaAktivnaRezervacija"]);
        }

        // White box: bazne putanje, P2 (1-2-4-5-...-13), pokrivanje grana čvora 2:
        // lista recenzija je prazna, pa se prosjek postavlja na 0 (false grana).
        [TestMethod]
        public async Task Index_P2_BezRecenzija_ProsjecnaOcjenaJeNula()
        {
            PostaviPrijavljenogKorisnikaSaRezervacijama(new List<Rezervacija>());

            await _kontroler.Index();

            Assert.AreEqual(0.0, (double)_kontroler.ViewBag.ProsjecnaOcjena);
            Assert.AreEqual(0, (int)_kontroler.ViewBag.BrojRecenzija);
        }

        // White box: bazne putanje, P3 (1-2-3-5-6-13), uslov C1 "User.Identity != null" je false.
        // Isto je i pokrivanje uslova (condition coverage) za prvi operand složenog uslova.
        [TestMethod]
        public async Task Index_P3_KorisnikBezIdentiteta_PreskaceDioZaKorisnika()
        {
            PostaviJednuRecenziju();
            PostaviKorisnika(new ClaimsPrincipal());

            await _kontroler.Index();

            _userManager.Verify(m => m.GetUserAsync(It.IsAny<ClaimsPrincipal>()), Times.Never);
            Assert.IsNull(_kontroler.ViewData["MojeRezervacijeCount"]);
        }

        // White box: bazne putanje, P4 (1-2-3-5-6-7-13), uslov C2 "IsAuthenticated" je false
        // (identitet postoji, ali nije prijavljen, anonimni posjetilac).
        [TestMethod]
        public async Task Index_P4_NijePrijavljen_PreskaceDioZaKorisnika()
        {
            PostaviJednuRecenziju();
            PostaviKorisnika(new ClaimsPrincipal(new ClaimsIdentity()));

            await _kontroler.Index();

            _userManager.Verify(m => m.GetUserAsync(It.IsAny<ClaimsPrincipal>()), Times.Never);
            Assert.IsNull(_kontroler.ViewData["MojeRezervacijeCount"]);
        }

        // White box: bazne putanje, P5 (1-2-3-5-6-7-8-13), uslov C3 "!IsInRole(Administrator)" je false
        // (prijavljen administrator ne dobija podatke o vlastitim rezervacijama).
        [TestMethod]
        public async Task Index_P5_Administrator_PreskaceDioZaKorisnika()
        {
            PostaviJednuRecenziju();
            PostaviKorisnika(PrijavljenSaUlogom("Administrator"));

            await _kontroler.Index();

            _userManager.Verify(m => m.GetUserAsync(It.IsAny<ClaimsPrincipal>()), Times.Never);
            Assert.IsNull(_kontroler.ViewData["MojeRezervacijeCount"]);
        }

        // White box: bazne putanje, P6 (1-2-3-5-6-7-8-9-13), uslov C4 "!IsInRole(Operater)" je false
        // (C3 je true, pa se prelazi na C4; višestruki uslovi, kombinacija T,T,T,F).
        [TestMethod]
        public async Task Index_P6_Operater_PreskaceDioZaKorisnika()
        {
            PostaviJednuRecenziju();
            PostaviKorisnika(PrijavljenSaUlogom("Operater"));

            await _kontroler.Index();

            _userManager.Verify(m => m.GetUserAsync(It.IsAny<ClaimsPrincipal>()), Times.Never);
            Assert.IsNull(_kontroler.ViewData["MojeRezervacijeCount"]);
        }

        // White box: bazne putanje, P7 (1-2-3-5-6-7-8-9-10-11-13), pokrivanje grana čvora 11:
        // GetUserAsync vraća null, pa se rezervacije korisnika ne dohvataju.
        [TestMethod]
        public async Task Index_P7_KorisnikNePostojiUBazi_NeDohvataRezervacije()
        {
            PostaviJednuRecenziju();
            PostaviKorisnika(ObicanKorisnik());
            _userManager.Setup(m => m.GetUserAsync(It.IsAny<ClaimsPrincipal>())).ReturnsAsync((Korisnik?)null);

            await _kontroler.Index();

            _rezervacijaServis.Verify(s => s.GetByKorisnikIdAsync(It.IsAny<string>()), Times.Never);
            Assert.IsNull(_kontroler.ViewData["MojeRezervacijeCount"]);
        }

        // =====================================================================
        //  Tok podataka (data flow): par definicija-upotreba
        // =====================================================================

        // White box: tok podataka, varijabla "korisnik": definicija (GetUserAsync) → upotreba (korisnik.Id).
        // Provjerava se da se rezervacije traže baš za Id dobijen iz definicije.
        [TestMethod]
        public async Task Index_DataFlow_IdKorisnikaSePrenosiUDohvatRezervacija()
        {
            PostaviPrijavljenogKorisnikaSaRezervacijama(new List<Rezervacija>());

            await _kontroler.Index();

            _rezervacijaServis.Verify(s => s.GetByKorisnikIdAsync("k-1"), Times.Once);
        }

        // White box: tok podataka, varijabla "mojeRezervacije": definicija → upotreba u Count i u Where/OrderBy/FirstOrDefault.
        // Od više aktivnih rezervacija bira se ona s najranijim početkom, a otkazane se ignorišu.
        [TestMethod]
        public async Task Index_DataFlow_BiraNajranijuAktivnuRezervaciju()
        {
            var najranija = new Rezervacija { StatusRezervacije = StatusRezervacije.Aktivna, VrijemePocetka = new DateTime(2030, 1, 1) };
            PostaviPrijavljenogKorisnikaSaRezervacijama(new List<Rezervacija>
            {
                new Rezervacija { StatusRezervacije = StatusRezervacije.Aktivna, VrijemePocetka = new DateTime(2030, 3, 1) },
                new Rezervacija { StatusRezervacije = StatusRezervacije.Otkazana, VrijemePocetka = new DateTime(2029, 1, 1) },
                najranija
            });

            await _kontroler.Index();

            Assert.AreEqual(3, (int)_kontroler.ViewBag.MojeRezervacijeCount);
            Assert.AreSame(najranija, _kontroler.ViewData["MojaAktivnaRezervacija"]);
        }

        // =====================================================================
        //  Pokrivanje naredbi (statement coverage): ostale naredbe metode
        // =====================================================================

        // White box: pokrivanje naredbi, linije koje računaju statistiku rezervacija, zarade, recenzija i listi "zadnjih 5".
        [TestMethod]
        public async Task Index_Statement_RacunaStatistikuISortiraNajnovije()
        {
            PostaviJednuRecenziju();
            var rezervacije = new List<Rezervacija>();
            for (int i = 1; i <= 7; i++)
            {
                rezervacije.Add(new Rezervacija
                {
                    StatusRezervacije = i % 3 == 0 ? StatusRezervacije.Zavrsena : (i % 2 == 0 ? StatusRezervacije.Otkazana : StatusRezervacije.Aktivna),
                    DatumKreiranja = new DateTime(2030, 1, i)
                });
            }
            _rezervacijaServis.Setup(s => s.GetAllAsync()).ReturnsAsync(rezervacije);
            _placanjeServis.Setup(s => s.GetAllAsync()).ReturnsAsync(new List<Placanje>
            {
                new Placanje { StatusPlacanja = StatusPlacanja.Uspjesno, Iznos = 10.5, DatumPlacanja = new DateTime(2030, 1, 1) },
                new Placanje { StatusPlacanja = StatusPlacanja.Neuspjesno, Iznos = 99, DatumPlacanja = new DateTime(2030, 1, 2) },
                new Placanje { StatusPlacanja = StatusPlacanja.Uspjesno, Iznos = 4.5, DatumPlacanja = new DateTime(2030, 1, 3) }
            });
            _mjestoServis.Setup(s => s.GetAllAsync()).ReturnsAsync(new List<ParkingMjesto>
            {
                new ParkingMjesto { Status = StatusMjesta.VanFunkcije },
                new ParkingMjesto { Status = StatusMjesta.Slobodno }
            });
            PostaviKorisnika(PrijavljenSaUlogom("Administrator"));

            await _kontroler.Index();

            Assert.AreEqual(7, (int)_kontroler.ViewBag.BrojRezervacija);
            Assert.AreEqual(3, (int)_kontroler.ViewBag.AktivneRezervacije);
            Assert.AreEqual(2, (int)_kontroler.ViewBag.ZavrseneRezervacije);
            Assert.AreEqual(2, (int)_kontroler.ViewBag.OtkazaneRezervacije);
            Assert.AreEqual(15.0, (double)_kontroler.ViewBag.UkupnaZarada);
            Assert.AreEqual(5, ((List<Rezervacija>)_kontroler.ViewBag.ZadnjeRezervacije).Count);
            Assert.AreEqual(new DateTime(2030, 1, 7), ((List<Rezervacija>)_kontroler.ViewBag.ZadnjeRezervacije)[0].DatumKreiranja);
            Assert.AreEqual(1, ((List<ParkingMjesto>)_kontroler.ViewBag.MjestaVanFunkcije).Count);
        }
    }
}
