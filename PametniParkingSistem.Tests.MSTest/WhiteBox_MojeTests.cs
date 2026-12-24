using Microsoft.AspNetCore.Mvc;
using Moq;
using System.Security.Claims;
using PametniParkingSistem.Enums;
using PametniParkingSistem.Models;

namespace PametniParkingSistem.Tests.MSTest
{
    [TestClass]
    public class WhiteBox_MojeTests
    {
        // White box: višestruki uslov / MCDC - A=true (B se ne evaluira), putanja P1
        [TestMethod]
        public async Task Moje_Administrator_PreusmjeravaNaIndex()
        {
            using var o = new RezervacijaControllerOkruzenje();
            o.PostaviKorisnika("Administrator");

            var rezultat = await o.Kontroler.Moje(null);

            var redirect = Assert.IsInstanceOfType<RedirectToActionResult>(rezultat);
            Assert.AreEqual("Index", redirect.ActionName);
            o.Servis.Verify(s => s.GetByKorisnikIdAsync(It.IsAny<string>()), Times.Never);
        }

        // White box: MCDC - A=false, B=true, putanja P2
        [TestMethod]
        public async Task Moje_Operater_PreusmjeravaNaIndex()
        {
            using var o = new RezervacijaControllerOkruzenje();
            o.PostaviKorisnika("Operater");

            var rezultat = await o.Kontroler.Moje(null);

            var redirect = Assert.IsInstanceOfType<RedirectToActionResult>(rezultat);
            Assert.AreEqual("Index", redirect.ActionName);
            o.Servis.Verify(s => s.GetByKorisnikIdAsync(It.IsAny<string>()), Times.Never);
        }

        // White box: grana - korisnik == null je true, putanja P3
        [TestMethod]
        public async Task Moje_KorisnikNePostoji_VracaUnauthorized()
        {
            using var o = new RezervacijaControllerOkruzenje();
            o.Korisnici.Setup(k => k.GetUserAsync(It.IsAny<ClaimsPrincipal>()))
                .ReturnsAsync((Korisnik?)null);

            var rezultat = await o.Kontroler.Moje(null);

            Assert.IsInstanceOfType<UnauthorizedResult>(rezultat);
            o.Servis.Verify(s => s.GetByKorisnikIdAsync(It.IsAny<string>()), Times.Never);
        }

        // White box: bazna putanja P4 - svi uslovi za status su false, provjera sortiranja
        [TestMethod]
        public async Task Moje_BezFiltera_VracaSveSortiranoOdNajnovije()
        {
            using var o = new RezervacijaControllerOkruzenje();
            PostaviSveStatuse(o);

            var rezultat = await o.Kontroler.Moje(null);

            CollectionAssert.AreEqual(new[] { 5, 4, 3, 2, 1 }, Idevi(rezultat));
        }

        // White box: grana - status == "Otkazane" je true, putanja P5
        [TestMethod]
        public async Task Moje_Otkazane_VracaSamoOtkazane()
        {
            using var o = new RezervacijaControllerOkruzenje();
            PostaviSveStatuse(o);

            var rezultat = await o.Kontroler.Moje("Otkazane");

            CollectionAssert.AreEqual(new[] { 5 }, Idevi(rezultat));
        }

        // White box: grana - status == "Zavrsene" je true, putanja P6
        [TestMethod]
        public async Task Moje_Zavrsene_VracaSamoZavrsene()
        {
            using var o = new RezervacijaControllerOkruzenje();
            PostaviSveStatuse(o);

            var rezultat = await o.Kontroler.Moje("Zavrsene");

            CollectionAssert.AreEqual(new[] { 4 }, Idevi(rezultat));
        }

        // White box: uslov C (Aktivna) = true, putanja P7
        [TestMethod]
        public async Task Moje_AktivneStatusAktivna_UkljucujeRezervaciju()
        {
            using var o = new RezervacijaControllerOkruzenje();
            PostaviRezervacije(o, Nova(1, StatusRezervacije.Aktivna, 1));

            var rezultat = await o.Kontroler.Moje("Aktivne");

            CollectionAssert.AreEqual(new[] { 1 }, Idevi(rezultat));
        }

        // White box: uslov C=false, D (Produzena) = true, putanja P8
        [TestMethod]
        public async Task Moje_AktivneStatusProduzena_UkljucujeRezervaciju()
        {
            using var o = new RezervacijaControllerOkruzenje();
            PostaviRezervacije(o, Nova(1, StatusRezervacije.Produzena, 1));

            var rezultat = await o.Kontroler.Moje("Aktivne");

            CollectionAssert.AreEqual(new[] { 1 }, Idevi(rezultat));
        }

        // White box: uslov C=false, D=false, E (Kreirana) = true, putanja P9
        [TestMethod]
        public async Task Moje_AktivneStatusKreirana_UkljucujeRezervaciju()
        {
            using var o = new RezervacijaControllerOkruzenje();
            PostaviRezervacije(o, Nova(1, StatusRezervacije.Kreirana, 1));

            var rezultat = await o.Kontroler.Moje("Aktivne");

            CollectionAssert.AreEqual(new[] { 1 }, Idevi(rezultat));
        }

        // White box: uslovi C, D, E su svi false
        [TestMethod]
        public async Task Moje_AktivneStatusOtkazana_NeUkljucujeRezervaciju()
        {
            using var o = new RezervacijaControllerOkruzenje();
            PostaviRezervacije(o, Nova(1, StatusRezervacije.Otkazana, 1));

            var rezultat = await o.Kontroler.Moje("Aktivne");

            CollectionAssert.AreEqual(Array.Empty<int>(), Idevi(rezultat));
        }

        // White box: iteracija kroz kolekciju - 0 elemenata
        [TestMethod]
        public async Task Moje_PraznaLista_VracaPraznuListu()
        {
            using var o = new RezervacijaControllerOkruzenje();
            PostaviRezervacije(o);

            var rezultat = await o.Kontroler.Moje("Aktivne");

            CollectionAssert.AreEqual(Array.Empty<int>(), Idevi(rezultat));
        }

        // White box: tok podataka - def-use varijable status (parametar -> ViewBag.Status)
        [TestMethod]
        public async Task Moje_NepoznatStatus_NeFiltriraICuvaStatus()
        {
            using var o = new RezervacijaControllerOkruzenje();
            PostaviSveStatuse(o);

            var rezultat = await o.Kontroler.Moje("Nepoznat");

            CollectionAssert.AreEqual(new[] { 5, 4, 3, 2, 1 }, Idevi(rezultat));
            Assert.AreEqual("Nepoznat", (string?)o.Kontroler.ViewBag.Status);
            Assert.AreEqual("Moje rezervacije", (string?)o.Kontroler.ViewBag.Naslov);
        }

        private static Rezervacija Nova(int id, StatusRezervacije status, int dan) => new()
        {
            Id = id,
            StatusRezervacije = status,
            DatumKreiranja = new DateTime(2026, 1, dan)
        };

        private static void PostaviRezervacije(RezervacijaControllerOkruzenje o, params Rezervacija[] lista) =>
            o.Servis.Setup(s => s.GetByKorisnikIdAsync(o.Korisnik.Id))
                .ReturnsAsync(lista.ToList());

        private static void PostaviSveStatuse(RezervacijaControllerOkruzenje o) =>
            PostaviRezervacije(o,
                Nova(1, StatusRezervacije.Aktivna, 1),
                Nova(2, StatusRezervacije.Produzena, 2),
                Nova(3, StatusRezervacije.Kreirana, 3),
                Nova(4, StatusRezervacije.Zavrsena, 4),
                Nova(5, StatusRezervacije.Otkazana, 5));

        private static int[] Idevi(IActionResult rezultat) =>
            ((List<Rezervacija>)((ViewResult)rezultat).Model!).Select(r => r.Id).ToArray();
    }
}