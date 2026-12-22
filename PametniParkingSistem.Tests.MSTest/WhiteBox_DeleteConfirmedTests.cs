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

        // Putanja: 1-2-4-5-6-7-9-20 (korisnik == null je tačno)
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


        // Putanja: 1-2-4-5-6-7-8-9-20 (rezervacija pripada drugom korisniku)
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
    }

}