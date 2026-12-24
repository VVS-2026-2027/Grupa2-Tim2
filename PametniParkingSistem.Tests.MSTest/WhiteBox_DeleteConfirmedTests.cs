using Microsoft.AspNetCore.Mvc;
using Moq;
using PametniParkingSistem.Models;
using System.Security.Claims;

namespace PametniParkingSistem.Tests.MSTest
{
    [TestClass]
    public class WhiteBox_DeleteConfirmedTests
    {
        private RezervacijaControllerOkruzenje _ok = null!;

        [TestInitialize]
        public void Postavi() => _ok = new RezervacijaControllerOkruzenje();

        [TestCleanup]
        public void Ocisti() => _ok.Dispose();

        // White box: branch coverage, putanja 1-2-3-20
        // Slučaj: rezervacija ne postoji (rezervacija == null je tačno)
        [TestMethod]
        public async Task DeleteConfirmed_NemaRezervacije_VracaNotFound()
        {
            // Act
            var rezultat = await _ok.Kontroler.DeleteConfirmed(99);

            // Assert
            Assert.IsInstanceOfType(rezultat, typeof(NotFoundResult));
            _ok.Servis.Verify(s => s.UpdateAsync(It.IsAny<Rezervacija>()), Times.Never);
        }

        // White box: condition coverage, putanja 1-2-4-5-6-7-9-20
        // Slučaj: korisnik == null je tačno
        [TestMethod]
        public async Task DeleteConfirmed_KorisnikNull_VracaForbid()
        {
            // Arrange
            _ok.Korisnici.Setup(k => k.GetUserAsync(It.IsAny<ClaimsPrincipal>()))
                .ReturnsAsync((Korisnik?)null);

            // Act
            var rezultat = await _ok.Kontroler.DeleteConfirmed(1);

            // Assert
            Assert.IsInstanceOfType(rezultat, typeof(ForbidResult));
            _ok.Servis.Verify(s => s.UpdateAsync(It.IsAny<Rezervacija>()), Times.Never);
        }

        // White box: condition coverage, putanja 1-2-4-5-6-7-8-9-20
        // Slučaj: rezervacija pripada drugom korisniku
        [TestMethod]
        public async Task DeleteConfirmed_TudjaRezervacija_VracaForbid()
        {
            // Arrange
            _ok.Rezervacija.KorisnikId = "drugi-korisnik";

            // Act
            var rezultat = await _ok.Kontroler.DeleteConfirmed(1);

            // Assert
            Assert.IsInstanceOfType(rezultat, typeof(ForbidResult));
            _ok.Servis.Verify(s => s.UpdateAsync(It.IsAny<Rezervacija>()), Times.Never);
        }

        // White box: path coverage, putanja 1-2-4-5-6-7-8-10-11-13-14-16-17-19-20
        // Slučaj: vlasnik, bez plaćanja i bez emaila
        [TestMethod]
        public async Task DeleteConfirmed_VlasnikBezPlacanjaIEmaila_VracaMoje()
        {
            // Arrange
            _ok.Rezervacija.EmailZaObavijest = "";

            // Act
            var rezultat = (RedirectToActionResult)await _ok.Kontroler.DeleteConfirmed(1);

            // Assert
            Assert.AreEqual("Moje", rezultat.ActionName);
            _ok.Servis.Verify(s => s.UpdateAsync(It.IsAny<Rezervacija>()), Times.Once);
        }

        // White box: branch coverage, putanja 1-2-4-5-6-7-8-10-11-12-13-14-16-17-19-20
        // Slučaj: vlasnik, postoji plaćanje (placanje != null je tačno)
        [TestMethod]
        public async Task DeleteConfirmed_PostojiPlacanje_RefundiraPlacanje()
        {
            // Arrange
            var placanje = new Placanje { Id = 1, RezervacijaId = 1 };
            _ok.Placanja.Setup(p => p.GetUspjesnoPlacanjeZaRezervacijuAsync(1))
                .ReturnsAsync(placanje);
            _ok.Rezervacija.EmailZaObavijest = "";

            // Act
            await _ok.Kontroler.DeleteConfirmed(1);

            // Assert
            Assert.AreEqual(PametniParkingSistem.Enums.StatusPlacanja.Refundirano, placanje.StatusPlacanja);
            _ok.Placanja.Verify(p => p.UpdateAsync(placanje), Times.Once);
        }

        // White box: branch coverage, putanja 1-2-4-5-6-7-8-10-11-13-14-15-16-17-19-20
        // Slučaj: vlasnik, postoji email
        [TestMethod]
        public async Task DeleteConfirmed_PostojiEmail_SaljeEmail()
        {
            // Arrange
            _ok.Rezervacija.EmailZaObavijest = "samra@test.ba";

            // Act
            await _ok.Kontroler.DeleteConfirmed(1);

            // Assert
            _ok.Email.Verify(e => e.SendEmailAsync(
                "samra@test.ba", It.IsAny<string>(), It.IsAny<string>()), Times.Once);
        }

        // White box: condition coverage, putanja 1-2-4-10-11-13-14-16-18-20
        // Slučaj: administrator, bez plaćanja i bez emaila
        [TestMethod]
        public async Task DeleteConfirmed_Administrator_VracaIndex()
        {
            // Arrange
            _ok.PostaviKorisnika("Administrator");
            _ok.Rezervacija.EmailZaObavijest = "";

            // Act
            var rezultat = (RedirectToActionResult)await _ok.Kontroler.DeleteConfirmed(1);

            // Assert
            Assert.AreEqual("Index", rezultat.ActionName);
            _ok.Servis.Verify(s => s.UpdateAsync(It.IsAny<Rezervacija>()), Times.Once);
        }

        // White box: condition coverage, putanja 1-2-4-5-10-11-13-14-16-17-18-20
        // Slučaj: operater, bez plaćanja i bez emaila
        [TestMethod]
        public async Task DeleteConfirmed_Operater_VracaIndex()
        {
            // Arrange
            _ok.PostaviKorisnika("Operater");
            _ok.Rezervacija.EmailZaObavijest = "";

            // Act
            var rezultat = (RedirectToActionResult)await _ok.Kontroler.DeleteConfirmed(1);

            // Assert
            Assert.AreEqual("Index", rezultat.ActionName);
            _ok.Servis.Verify(s => s.UpdateAsync(It.IsAny<Rezervacija>()), Times.Once);
        }
    }
}
