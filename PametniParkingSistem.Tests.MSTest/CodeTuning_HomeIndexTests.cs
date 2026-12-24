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
    /// Regresijski testovi za code tuning i refaktoring metode HomeController.Index() (Projekat 2, Sarah).
    /// Svaka nova verzija (Index1, Index2, Index3, IndexRefaktorisan) mora vratiti iste podatke u ViewBag
    /// kao originalna metoda Index() za iste ulazne podatke, uključujući redoslijed stavki pri jednakim datumima.
    /// </summary>
    [TestClass]
    [TestCategory("CodeTuning")]
    public class CodeTuning_HomeIndexTests
    {
        private static readonly DateTime Dan = new DateTime(2030, 1, 1);

        private static HomeController NapraviKontroler(ClaimsPrincipal korisnik, bool postojiKorisnik = true)
        {
            var recenzije = new List<Recenzija>();
            var rezervacije = new List<Rezervacija>();
            var mjesta = new List<ParkingMjesto>();
            var korisnici = new List<Korisnik>();
            var placanja = new List<Placanje>();

            // Jednaki datumi (i%4) namjerno stvaraju izjednačene ključeve da se provjeri stabilnost redoslijeda.
            for (int i = 0; i < 20; i++)
            {
                recenzije.Add(new Recenzija { Id = i, Ocjena = 1 + i % 5, Datum = Dan.AddDays(i % 4) });
                rezervacije.Add(new Rezervacija
                {
                    Id = i,
                    StatusRezervacije = i % 3 == 0 ? StatusRezervacije.Aktivna : (i % 3 == 1 ? StatusRezervacije.Zavrsena : StatusRezervacije.Otkazana),
                    DatumKreiranja = Dan.AddDays(i % 4),
                    VrijemePocetka = Dan.AddDays(i % 5)
                });
                mjesta.Add(new ParkingMjesto { Id = i, Status = i % 2 == 0 ? StatusMjesta.VanFunkcije : StatusMjesta.Slobodno });
                korisnici.Add(new Korisnik { Id = "k" + i, DatumRegistracije = Dan.AddDays(i % 4) });
                placanja.Add(new Placanje { Id = i, Iznos = 2.5 * (i + 1), StatusPlacanja = (StatusPlacanja)(i % 4), DatumPlacanja = Dan.AddDays(i % 4) });
            }

            var recenzijaServis = new Mock<IRecenzijaService>();
            recenzijaServis.Setup(s => s.GetAllAsync()).ReturnsAsync(recenzije);
            var rezervacijaServis = new Mock<IRezervacijaService>();
            rezervacijaServis.Setup(s => s.GetAllAsync()).ReturnsAsync(rezervacije);
            rezervacijaServis.Setup(s => s.GetByKorisnikIdAsync("k-1")).ReturnsAsync(rezervacije.Take(9).ToList());
            var mjestoServis = new Mock<IParkingMjestoService>();
            mjestoServis.Setup(s => s.GetAllAsync()).ReturnsAsync(mjesta);
            var korisnikServis = new Mock<IKorisnikService>();
            korisnikServis.Setup(s => s.GetAllAsync()).ReturnsAsync(korisnici);
            var placanjeServis = new Mock<IPlacanjeService>();
            placanjeServis.Setup(s => s.GetAllAsync()).ReturnsAsync(placanja);

            var userManager = new Mock<UserManager<Korisnik>>(
                Mock.Of<IUserStore<Korisnik>>(), null!, null!, null!, null!, null!, null!, null!, null!);
            userManager.Setup(m => m.GetUserAsync(It.IsAny<ClaimsPrincipal>()))
                .ReturnsAsync(postojiKorisnik ? new Korisnik { Id = "k-1" } : null);

            var kontroler = new HomeController(
                recenzijaServis.Object, rezervacijaServis.Object, mjestoServis.Object,
                korisnikServis.Object, placanjeServis.Object, userManager.Object);
            kontroler.ControllerContext = new ControllerContext
            {
                HttpContext = new DefaultHttpContext { User = korisnik }
            };
            return kontroler;
        }

        private static ClaimsPrincipal ObicanKorisnik() =>
            new ClaimsPrincipal(new ClaimsIdentity(new[] { new Claim(ClaimTypes.Role, "Korisnik") }, "TestAuth"));

        private static ClaimsPrincipal Administrator() =>
            new ClaimsPrincipal(new ClaimsIdentity(new[] { new Claim(ClaimTypes.Role, "Administrator") }, "TestAuth"));

        private static Task<IActionResult> Pozovi(HomeController kontroler, string verzija) => verzija switch
        {
            "Index1" => kontroler.Index1(),
            "Index2" => kontroler.Index2(),
            "Index3" => kontroler.Index3(),
            "IndexRefaktorisan" => kontroler.IndexRefaktorisan(),
            _ => throw new ArgumentException("Nepoznata verzija: " + verzija)
        };

        // Obje metode se pozivaju nad istim kontrolerom i istim podacima, pa se liste mogu porediti stavku po stavku.
        // Svaki ključ iz ViewData originalne metode mora imati istu vrijednost u novoj verziji.
        private static async Task UporediSaOriginalom(HomeController kontroler, string verzija)
        {
            await kontroler.Index();
            var ocekivano = kontroler.ViewData.ToDictionary(p => p.Key, p => p.Value);
            kontroler.ViewData.Clear();

            await Pozovi(kontroler, verzija);
            var stvarno = kontroler.ViewData.ToDictionary(p => p.Key, p => p.Value);

            CollectionAssert.AreEquivalent(ocekivano.Keys.ToList(), stvarno.Keys.ToList());
            foreach (var kljuc in ocekivano.Keys)
            {
                var o = ocekivano[kljuc];
                var s = stvarno[kljuc];
                if (o is System.Collections.IList listaO && s is System.Collections.IList listaS)
                {
                    CollectionAssert.AreEqual(listaO, listaS, "ViewBag." + kljuc);
                }
                else
                {
                    Assert.AreEqual(o, s, "ViewBag." + kljuc);
                }
            }
        }

        // Code tuning regresija: obični prijavljeni korisnik (obuhvata i dio koda za rezervacije korisnika).
        [TestMethod]
        [DataRow("Index1")]
        [DataRow("Index2")]
        [DataRow("Index3")]
        [DataRow("IndexRefaktorisan")]
        public async Task NovaVerzija_ObicanKorisnik_VracaIsteRezultateKaoOriginal(string verzija)
        {
            using var kontroler = NapraviKontroler(ObicanKorisnik());

            await UporediSaOriginalom(kontroler, verzija);
        }

        // Code tuning regresija: administrator (dio za korisnika se preskače).
        [TestMethod]
        [DataRow("Index1")]
        [DataRow("Index2")]
        [DataRow("Index3")]
        [DataRow("IndexRefaktorisan")]
        public async Task NovaVerzija_Administrator_VracaIsteRezultateKaoOriginal(string verzija)
        {
            using var kontroler = NapraviKontroler(Administrator());

            await UporediSaOriginalom(kontroler, verzija);
        }

        // Code tuning regresija: prijavljen korisnik kojeg nema u bazi.
        [TestMethod]
        [DataRow("Index1")]
        [DataRow("Index2")]
        [DataRow("Index3")]
        [DataRow("IndexRefaktorisan")]
        public async Task NovaVerzija_KorisnikNePostoji_VracaIsteRezultateKaoOriginal(string verzija)
        {
            using var kontroler = NapraviKontroler(ObicanKorisnik(), postojiKorisnik: false);

            await UporediSaOriginalom(kontroler, verzija);
        }
    }
}
