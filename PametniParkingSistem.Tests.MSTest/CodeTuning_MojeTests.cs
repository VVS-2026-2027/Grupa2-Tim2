using Microsoft.AspNetCore.Mvc;
using Moq;
using PametniParkingSistem.Controllers;
using PametniParkingSistem.Enums;
using PametniParkingSistem.Models;
using System.Security.Claims;

namespace PametniParkingSistem.Tests.MSTest
{
    // Regresijski testovi: verzije 1-3 i refaktorisana (4) moraju se ponašati kao original
    [TestClass]
    public class CodeTuning_MojeTests
    {
        [TestMethod]
        [DataRow(1, null)]
        [DataRow(2, null)]
        [DataRow(3, null)]
        [DataRow(4, null)]
        [DataRow(1, "Aktivne")]
        [DataRow(2, "Aktivne")]
        [DataRow(3, "Aktivne")]
        [DataRow(4, "Aktivne")]
        [DataRow(1, "Zavrsene")]
        [DataRow(2, "Zavrsene")]
        [DataRow(3, "Zavrsene")]
        [DataRow(4, "Zavrsene")]
        [DataRow(1, "Otkazane")]
        [DataRow(2, "Otkazane")]
        [DataRow(3, "Otkazane")]
        [DataRow(4, "Otkazane")]
        [DataRow(1, "Nepoznat")]
        [DataRow(2, "Nepoznat")]
        [DataRow(3, "Nepoznat")]
        [DataRow(4, "Nepoznat")]
        public async Task NovaVerzija_IstiFilter_VracaIstoKaoOriginal(int verzija, string? status)
        {
            using var o = new RezervacijaControllerOkruzenje();
            o.Servis.Setup(s => s.GetByKorisnikIdAsync(o.Korisnik.Id))
                .ReturnsAsync(Enum.GetValues<StatusRezervacije>()
                    .Select((s, i) => new Rezervacija
                    {
                        Id = i + 1,
                        StatusRezervacije = s,
                        DatumKreiranja = new DateTime(2026, 1, i + 1)
                    })
                    .ToList());

            var original = await o.Kontroler.Moje(status);
            var novi = await Pozovi(o.Kontroler, verzija, status);

            CollectionAssert.AreEqual(Model(original), Model(novi));
        }

        [TestMethod]
        [DataRow(1, "Administrator")]
        [DataRow(2, "Administrator")]
        [DataRow(3, "Administrator")]
        [DataRow(4, "Administrator")]
        [DataRow(1, "Operater")]
        [DataRow(2, "Operater")]
        [DataRow(3, "Operater")]
        [DataRow(4, "Operater")]
        public async Task NovaVerzija_Osoblje_PreusmjeravaNaIndex(int verzija, string uloga)
        {
            using var o = new RezervacijaControllerOkruzenje();
            o.PostaviKorisnika(uloga);

            var rezultat = await Pozovi(o.Kontroler, verzija, null);

            var redirect = Assert.IsInstanceOfType<RedirectToActionResult>(rezultat);
            Assert.AreEqual("Index", redirect.ActionName);
        }

        [TestMethod]
        [DataRow(1)]
        [DataRow(2)]
        [DataRow(3)]
        [DataRow(4)]
        public async Task NovaVerzija_KorisnikNePostoji_VracaUnauthorized(int verzija)
        {
            using var o = new RezervacijaControllerOkruzenje();
            o.Korisnici.Setup(k => k.GetUserAsync(It.IsAny<ClaimsPrincipal>()))
                .ReturnsAsync((Korisnik?)null);

            var rezultat = await Pozovi(o.Kontroler, verzija, null);

            Assert.IsInstanceOfType<UnauthorizedResult>(rezultat);
        }

        private static Task<IActionResult> Pozovi(RezervacijaController k, int verzija, string? status) =>
            verzija switch
            {
                1 => k.Moje1(status),
                2 => k.Moje2(status),
                3 => k.Moje3(status),
                4 => k.MojeRefaktorisan(status),
                _ => throw new ArgumentOutOfRangeException(nameof(verzija))
            };

        private static List<Rezervacija> Model(IActionResult rezultat) =>
            (List<Rezervacija>)((ViewResult)rezultat).Model!;
    }
}