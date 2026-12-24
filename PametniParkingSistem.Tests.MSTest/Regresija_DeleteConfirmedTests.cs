using Microsoft.AspNetCore.Mvc;
using Moq;
using PametniParkingSistem.Models;
using System.Security.Claims;

namespace PametniParkingSistem.Tests.MSTest
{
    // Regresijski testovi: svaka tuning verzija i refaktorisana metoda moraju raditi isto kao original
    [TestClass]
    public class Regresija_DeleteConfirmedTests
    {
        [TestMethod]
        [DataRow("nema-rezervacije")]
        [DataRow("korisnik-null")]
        [DataRow("tudja-rezervacija")]
        [DataRow("vlasnik")]
        [DataRow("placanje")]
        [DataRow("email")]
        [DataRow("administrator")]
        [DataRow("operater")]
        public async Task SveVerzije_RadeIstoKaoOriginal(string slucaj)
        {
            var original = await Pokreni(slucaj, 0);

            for (int verzija = 1; verzija <= 4; verzija++)
            {
                var rezultat = await Pokreni(slucaj, verzija);
                Assert.AreEqual(original, rezultat, $"Verzija {verzija} se razlikuje za: {slucaj}");
            }
        }

        // Verzija 0 je original, 1-3 su tuning, a 4 je refaktorisana metoda
        // Pokrene jednu verziju u novom okruženju i zapiše sve što je uradila u jedan tekst
        private static async Task<string> Pokreni(string slucaj, int verzija)
        {
            using var ok = new RezervacijaControllerOkruzenje();
            var placanje = new Placanje { Id = 1, RezervacijaId = 1 };
            var emailovi = new List<string>();

            // Isti datumi u svakom pokretanju, da se tekst emaila može porediti
            ok.Rezervacija.VrijemePocetka = new DateTime(2026, 12, 25, 10, 0, 0);
            ok.Rezervacija.VrijemeKraja = new DateTime(2026, 12, 25, 12, 0, 0);
            ok.Rezervacija.EmailZaObavijest = slucaj == "email" ? "samra@test.ba" : "";
            ok.Email.Setup(e => e.SendEmailAsync(It.IsAny<string>(), It.IsAny<string>(), It.IsAny<string>()))
                .Callback<string, string, string>((kome, naslov, tekst) => emailovi.Add(kome + naslov + tekst))
                .Returns(Task.CompletedTask);

            if (slucaj == "korisnik-null")
                ok.Korisnici.Setup(k => k.GetUserAsync(It.IsAny<ClaimsPrincipal>())).ReturnsAsync((Korisnik?)null);
            if (slucaj == "tudja-rezervacija")
                ok.Rezervacija.KorisnikId = "drugi-korisnik";
            if (slucaj == "placanje")
                ok.Placanja.Setup(p => p.GetUspjesnoPlacanjeZaRezervacijuAsync(1)).ReturnsAsync(placanje);
            if (slucaj == "administrator")
                ok.PostaviKorisnika("Administrator");
            if (slucaj == "operater")
                ok.PostaviKorisnika("Operater");

            int id = slucaj == "nema-rezervacije" ? 99 : 1;
            var rezultat = verzija switch
            {
                1 => await ok.Kontroler.DeleteConfirmed1(id),
                2 => await ok.Kontroler.DeleteConfirmed2(id),
                3 => await ok.Kontroler.DeleteConfirmed3(id),
                4 => await ok.Kontroler.DeleteConfirmedRefaktorisan(id),
                _ => await ok.Kontroler.DeleteConfirmed(id)
            };

            var akcija = (rezultat as RedirectToActionResult)?.ActionName;
            var sacuvano = ok.Servis.Invocations.Count(i => i.Method.Name == "UpdateAsync");
            var refundirano = ok.Placanja.Invocations.Count(i => i.Method.Name == "UpdateAsync");

            return string.Join("|", rezultat.GetType().Name, akcija, ok.Rezervacija.StatusRezervacije,
                sacuvano, placanje.StatusPlacanja, refundirano,
                ok.Kontroler.TempData["Success"], string.Join(";", emailovi));
        }
    }
}
