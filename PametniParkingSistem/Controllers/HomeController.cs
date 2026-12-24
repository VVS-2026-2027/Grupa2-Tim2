using Microsoft.AspNetCore.Identity;
using Microsoft.AspNetCore.Mvc;
using PametniParkingSistem.Enums;
using PametniParkingSistem.Models;
using PametniParkingSistem.Services.Interfaces;
using System.Diagnostics;

namespace PametniParkingSistem.Controllers
{
    public class HomeController : Controller
    {
        private readonly IRecenzijaService _recenzijaService;
        private readonly IRezervacijaService _rezervacijaService;
        private readonly IParkingMjestoService _parkingMjestoService;
        private readonly IKorisnikService _korisnikService;
        private readonly IPlacanjeService _placanjeService;
        private readonly UserManager<Korisnik> _userManager;

        public HomeController(
            IRecenzijaService recenzijaService,
            IRezervacijaService rezervacijaService,
            IParkingMjestoService parkingMjestoService,
            IKorisnikService korisnikService,
            IPlacanjeService placanjeService,
            UserManager<Korisnik> userManager)
        {
            _recenzijaService = recenzijaService;
            _rezervacijaService = rezervacijaService;
            _parkingMjestoService = parkingMjestoService;
            _korisnikService = korisnikService;
            _placanjeService = placanjeService;
            _userManager = userManager;
        }

        public async Task<IActionResult> Index()
        {
            var recenzije = await _recenzijaService.GetAllAsync();
            var rezervacije = await _rezervacijaService.GetAllAsync();
            var parkingMjesta = await _parkingMjestoService.GetAllAsync();
            var korisnici = await _korisnikService.GetAllAsync();
            var placanja = await _placanjeService.GetAllAsync();

            ViewBag.ProsjecnaOcjena = recenzije.Any() ? recenzije.Average(r => r.Ocjena) : 0;
            ViewBag.BrojRecenzija = recenzije.Count;
            ViewBag.ZadnjeRecenzije = recenzije.OrderByDescending(r => r.Datum).Take(3).ToList();

            ViewBag.BrojRezervacija = rezervacije.Count;
            ViewBag.AktivneRezervacije = rezervacije.Count(r => r.StatusRezervacije == StatusRezervacije.Aktivna);
            ViewBag.ZavrseneRezervacije = rezervacije.Count(r => r.StatusRezervacije == StatusRezervacije.Zavrsena);
            ViewBag.OtkazaneRezervacije = rezervacije.Count(r => r.StatusRezervacije == StatusRezervacije.Otkazana);

            ViewBag.BrojParkingMjesta = parkingMjesta.Count;
            ViewBag.BrojKorisnika = korisnici.Count;
            ViewBag.UkupnaZarada = placanja
                .Where(p => p.StatusPlacanja == StatusPlacanja.Uspjesno)
                .Sum(p => p.Iznos);

            ViewBag.ZadnjeRezervacije = rezervacije
    .OrderByDescending(r => r.DatumKreiranja)
    .Take(5)
    .ToList();

            ViewBag.NoviKorisnici = korisnici
                .OrderByDescending(k => k.DatumRegistracije)
                .Take(5)
                .ToList();

            ViewBag.ZadnjaPlacanja = placanja
                .OrderByDescending(p => p.DatumPlacanja)
                .Take(5)
                .ToList();

            ViewBag.MjestaVanFunkcije = parkingMjesta
                .Where(p => p.Status == StatusMjesta.VanFunkcije)
                .Take(5)
                .ToList();

            if (User.Identity != null && User.Identity.IsAuthenticated && !User.IsInRole("Administrator") && !User.IsInRole("Operater"))
            {
                var korisnik = await _userManager.GetUserAsync(User);

                if (korisnik != null)
                {
                    var mojeRezervacije = await _rezervacijaService.GetByKorisnikIdAsync(korisnik.Id);

                    ViewBag.MojeRezervacijeCount = mojeRezervacije.Count;
                    ViewBag.MojaAktivnaRezervacija = mojeRezervacije
                        .Where(r => r.StatusRezervacije == StatusRezervacije.Aktivna)
                        .OrderBy(r => r.VrijemePocetka)
                        .FirstOrDefault();
                }
            }

            return View();
        }

        // =====================================================================
        //  PROJEKAT 2: code tuning verzije metode Index()
        //  Originalna metoda Index() ostaje nepromijenjena. Svaka naredna verzija
        //  nastaje iz prethodne dodavanjem jedne tehnike.
        // =====================================================================

        /// <summary>
        /// Index1: tehnika 1, spajanje petlji (loop jamming). Tri odvojena Count() prolaza
        /// kroz rezervacije i Any()+Average() kroz recenzije zamijenjeni su jednim prolazom.
        /// </summary>
        [NonAction]
        public async Task<IActionResult> Index1()
        {
            var recenzije = await _recenzijaService.GetAllAsync();
            var rezervacije = await _rezervacijaService.GetAllAsync();
            var parkingMjesta = await _parkingMjestoService.GetAllAsync();
            var korisnici = await _korisnikService.GetAllAsync();
            var placanja = await _placanjeService.GetAllAsync();

            double prosjecnaOcjena = 0;
            if (recenzije.Count > 0)
            {
                long zbirOcjena = 0;
                foreach (var recenzija in recenzije)
                {
                    zbirOcjena += recenzija.Ocjena;
                }
                prosjecnaOcjena = (double)zbirOcjena / recenzije.Count;
            }

            ViewBag.ProsjecnaOcjena = prosjecnaOcjena;
            ViewBag.BrojRecenzija = recenzije.Count;
            ViewBag.ZadnjeRecenzije = recenzije.OrderByDescending(r => r.Datum).Take(3).ToList();

            int aktivne = 0, zavrsene = 0, otkazane = 0;
            foreach (var rezervacija in rezervacije)
            {
                switch (rezervacija.StatusRezervacije)
                {
                    case StatusRezervacije.Aktivna: aktivne++; break;
                    case StatusRezervacije.Zavrsena: zavrsene++; break;
                    case StatusRezervacije.Otkazana: otkazane++; break;
                }
            }

            ViewBag.BrojRezervacija = rezervacije.Count;
            ViewBag.AktivneRezervacije = aktivne;
            ViewBag.ZavrseneRezervacije = zavrsene;
            ViewBag.OtkazaneRezervacije = otkazane;

            ViewBag.BrojParkingMjesta = parkingMjesta.Count;
            ViewBag.BrojKorisnika = korisnici.Count;
            ViewBag.UkupnaZarada = placanja
                .Where(p => p.StatusPlacanja == StatusPlacanja.Uspjesno)
                .Sum(p => p.Iznos);

            ViewBag.ZadnjeRezervacije = rezervacije.OrderByDescending(r => r.DatumKreiranja).Take(5).ToList();
            ViewBag.NoviKorisnici = korisnici.OrderByDescending(k => k.DatumRegistracije).Take(5).ToList();
            ViewBag.ZadnjaPlacanja = placanja.OrderByDescending(p => p.DatumPlacanja).Take(5).ToList();
            ViewBag.MjestaVanFunkcije = parkingMjesta
                .Where(p => p.Status == StatusMjesta.VanFunkcije)
                .Take(5)
                .ToList();

            if (User.Identity != null && User.Identity.IsAuthenticated && !User.IsInRole("Administrator") && !User.IsInRole("Operater"))
            {
                var korisnik = await _userManager.GetUserAsync(User);

                if (korisnik != null)
                {
                    var mojeRezervacije = await _rezervacijaService.GetByKorisnikIdAsync(korisnik.Id);

                    ViewBag.MojeRezervacijeCount = mojeRezervacije.Count;
                    ViewBag.MojaAktivnaRezervacija = mojeRezervacije
                        .Where(r => r.StatusRezervacije == StatusRezervacije.Aktivna)
                        .OrderBy(r => r.VrijemePocetka)
                        .FirstOrDefault();
                }
            }

            return View();
        }

        /// <summary>
        /// Index2: Index1 + tehnika 2, odabir najnovijih N stavki umjesto sortiranja cijele liste.
        /// OrderByDescending().Take(N) sortira sve elemente (O(n log n)), a ZadnjihN drži samo N najnovijih (O(n*N)).
        /// </summary>
        [NonAction]
        public async Task<IActionResult> Index2()
        {
            var recenzije = await _recenzijaService.GetAllAsync();
            var rezervacije = await _rezervacijaService.GetAllAsync();
            var parkingMjesta = await _parkingMjestoService.GetAllAsync();
            var korisnici = await _korisnikService.GetAllAsync();
            var placanja = await _placanjeService.GetAllAsync();

            double prosjecnaOcjena = 0;
            if (recenzije.Count > 0)
            {
                long zbirOcjena = 0;
                foreach (var recenzija in recenzije)
                {
                    zbirOcjena += recenzija.Ocjena;
                }
                prosjecnaOcjena = (double)zbirOcjena / recenzije.Count;
            }

            ViewBag.ProsjecnaOcjena = prosjecnaOcjena;
            ViewBag.BrojRecenzija = recenzije.Count;
            ViewBag.ZadnjeRecenzije = ZadnjihN(recenzije, r => r.Datum, 3);

            int aktivne = 0, zavrsene = 0, otkazane = 0;
            foreach (var rezervacija in rezervacije)
            {
                switch (rezervacija.StatusRezervacije)
                {
                    case StatusRezervacije.Aktivna: aktivne++; break;
                    case StatusRezervacije.Zavrsena: zavrsene++; break;
                    case StatusRezervacije.Otkazana: otkazane++; break;
                }
            }

            ViewBag.BrojRezervacija = rezervacije.Count;
            ViewBag.AktivneRezervacije = aktivne;
            ViewBag.ZavrseneRezervacije = zavrsene;
            ViewBag.OtkazaneRezervacije = otkazane;

            ViewBag.BrojParkingMjesta = parkingMjesta.Count;
            ViewBag.BrojKorisnika = korisnici.Count;
            ViewBag.UkupnaZarada = placanja
                .Where(p => p.StatusPlacanja == StatusPlacanja.Uspjesno)
                .Sum(p => p.Iznos);

            ViewBag.ZadnjeRezervacije = ZadnjihN(rezervacije, r => r.DatumKreiranja, 5);
            ViewBag.NoviKorisnici = ZadnjihN(korisnici, k => k.DatumRegistracije, 5);
            ViewBag.ZadnjaPlacanja = ZadnjihN(placanja, p => p.DatumPlacanja, 5);
            ViewBag.MjestaVanFunkcije = parkingMjesta
                .Where(p => p.Status == StatusMjesta.VanFunkcije)
                .Take(5)
                .ToList();

            if (User.Identity != null && User.Identity.IsAuthenticated && !User.IsInRole("Administrator") && !User.IsInRole("Operater"))
            {
                var korisnik = await _userManager.GetUserAsync(User);

                if (korisnik != null)
                {
                    var mojeRezervacije = await _rezervacijaService.GetByKorisnikIdAsync(korisnik.Id);

                    ViewBag.MojeRezervacijeCount = mojeRezervacije.Count;
                    ViewBag.MojaAktivnaRezervacija = mojeRezervacije
                        .Where(r => r.StatusRezervacije == StatusRezervacije.Aktivna)
                        .OrderBy(r => r.VrijemePocetka)
                        .FirstOrDefault();
                }
            }

            return View();
        }

        /// <summary>
        /// Index3: Index2 + tehnika 3, zamjena LINQ lanaca običnim petljama s ranim prekidom.
        /// Where().Sum(), Where().Take().ToList() i Where().OrderBy().FirstOrDefault() zamijenjeni su petljama
        /// bez međukolekcija i delegata. Aktivna rezervacija se traži linearnim pretraživanjem umjesto sortiranjem.
        /// </summary>
        [NonAction]
        public async Task<IActionResult> Index3()
        {
            var recenzije = await _recenzijaService.GetAllAsync();
            var rezervacije = await _rezervacijaService.GetAllAsync();
            var parkingMjesta = await _parkingMjestoService.GetAllAsync();
            var korisnici = await _korisnikService.GetAllAsync();
            var placanja = await _placanjeService.GetAllAsync();

            double prosjecnaOcjena = 0;
            if (recenzije.Count > 0)
            {
                long zbirOcjena = 0;
                foreach (var recenzija in recenzije)
                {
                    zbirOcjena += recenzija.Ocjena;
                }
                prosjecnaOcjena = (double)zbirOcjena / recenzije.Count;
            }

            ViewBag.ProsjecnaOcjena = prosjecnaOcjena;
            ViewBag.BrojRecenzija = recenzije.Count;
            ViewBag.ZadnjeRecenzije = ZadnjihN(recenzije, r => r.Datum, 3);

            int aktivne = 0, zavrsene = 0, otkazane = 0;
            foreach (var rezervacija in rezervacije)
            {
                switch (rezervacija.StatusRezervacije)
                {
                    case StatusRezervacije.Aktivna: aktivne++; break;
                    case StatusRezervacije.Zavrsena: zavrsene++; break;
                    case StatusRezervacije.Otkazana: otkazane++; break;
                }
            }

            ViewBag.BrojRezervacija = rezervacije.Count;
            ViewBag.AktivneRezervacije = aktivne;
            ViewBag.ZavrseneRezervacije = zavrsene;
            ViewBag.OtkazaneRezervacije = otkazane;

            ViewBag.BrojParkingMjesta = parkingMjesta.Count;
            ViewBag.BrojKorisnika = korisnici.Count;

            double ukupnaZarada = 0;
            foreach (var placanje in placanja)
            {
                if (placanje.StatusPlacanja == StatusPlacanja.Uspjesno)
                {
                    ukupnaZarada += placanje.Iznos;
                }
            }
            ViewBag.UkupnaZarada = ukupnaZarada;

            ViewBag.ZadnjeRezervacije = ZadnjihN(rezervacije, r => r.DatumKreiranja, 5);
            ViewBag.NoviKorisnici = ZadnjihN(korisnici, k => k.DatumRegistracije, 5);
            ViewBag.ZadnjaPlacanja = ZadnjihN(placanja, p => p.DatumPlacanja, 5);

            var mjestaVanFunkcije = new List<ParkingMjesto>(5);
            foreach (var mjesto in parkingMjesta)
            {
                if (mjesto.Status == StatusMjesta.VanFunkcije)
                {
                    mjestaVanFunkcije.Add(mjesto);
                    if (mjestaVanFunkcije.Count == 5)
                    {
                        break;
                    }
                }
            }
            ViewBag.MjestaVanFunkcije = mjestaVanFunkcije;

            if (User.Identity != null && User.Identity.IsAuthenticated && !User.IsInRole("Administrator") && !User.IsInRole("Operater"))
            {
                var korisnik = await _userManager.GetUserAsync(User);

                if (korisnik != null)
                {
                    var mojeRezervacije = await _rezervacijaService.GetByKorisnikIdAsync(korisnik.Id);

                    ViewBag.MojeRezervacijeCount = mojeRezervacije.Count;

                    Rezervacija? najranijaAktivna = null;
                    foreach (var rezervacija in mojeRezervacije)
                    {
                        if (rezervacija.StatusRezervacije == StatusRezervacije.Aktivna &&
                            (najranijaAktivna == null || rezervacija.VrijemePocetka < najranijaAktivna.VrijemePocetka))
                        {
                            najranijaAktivna = rezervacija;
                        }
                    }
                    ViewBag.MojaAktivnaRezervacija = najranijaAktivna;
                }
            }

            return View();
        }

        // =====================================================================
        //  PROJEKAT 2: refaktorisana verzija (nakon code tuninga)
        // =====================================================================

        private const int BrojZadnjihRecenzija = 3;
        private const int BrojStavkiNaPocetnoj = 5;
        private const string UlogaAdministrator = "Administrator";
        private const string UlogaOperater = "Operater";

        /// <summary>
        /// IndexRefaktorisan: ponašanje je isto kao kod Index3, ali je metoda razložena na manje cjeline,
        /// a magični brojevi i nazivi uloga zamijenjeni su konstantama.
        /// </summary>
        [NonAction]
        public async Task<IActionResult> IndexRefaktorisan()
        {
            var recenzije = await _recenzijaService.GetAllAsync();
            var rezervacije = await _rezervacijaService.GetAllAsync();
            var parkingMjesta = await _parkingMjestoService.GetAllAsync();
            var korisnici = await _korisnikService.GetAllAsync();
            var placanja = await _placanjeService.GetAllAsync();

            PopuniStatistikuRecenzija(recenzije);
            PopuniStatistikuRezervacija(rezervacije);
            PopuniStatistikuSistema(parkingMjesta, korisnici, placanja);

            if (JeObicanPrijavljeniKorisnik())
            {
                await PopuniPodatkeKorisnikaAsync();
            }

            return View();
        }

        private void PopuniStatistikuRecenzija(List<Recenzija> recenzije)
        {
            double prosjecnaOcjena = 0;
            if (recenzije.Count > 0)
            {
                long zbirOcjena = 0;
                foreach (var recenzija in recenzije)
                {
                    zbirOcjena += recenzija.Ocjena;
                }
                prosjecnaOcjena = (double)zbirOcjena / recenzije.Count;
            }

            ViewBag.ProsjecnaOcjena = prosjecnaOcjena;
            ViewBag.BrojRecenzija = recenzije.Count;
            ViewBag.ZadnjeRecenzije = ZadnjihN(recenzije, r => r.Datum, BrojZadnjihRecenzija);
        }

        private void PopuniStatistikuRezervacija(List<Rezervacija> rezervacije)
        {
            int aktivne = 0, zavrsene = 0, otkazane = 0;
            foreach (var rezervacija in rezervacije)
            {
                switch (rezervacija.StatusRezervacije)
                {
                    case StatusRezervacije.Aktivna: aktivne++; break;
                    case StatusRezervacije.Zavrsena: zavrsene++; break;
                    case StatusRezervacije.Otkazana: otkazane++; break;
                }
            }

            ViewBag.BrojRezervacija = rezervacije.Count;
            ViewBag.AktivneRezervacije = aktivne;
            ViewBag.ZavrseneRezervacije = zavrsene;
            ViewBag.OtkazaneRezervacije = otkazane;
            ViewBag.ZadnjeRezervacije = ZadnjihN(rezervacije, r => r.DatumKreiranja, BrojStavkiNaPocetnoj);
        }

        private void PopuniStatistikuSistema(List<ParkingMjesto> parkingMjesta, List<Korisnik> korisnici, List<Placanje> placanja)
        {
            ViewBag.BrojParkingMjesta = parkingMjesta.Count;
            ViewBag.BrojKorisnika = korisnici.Count;
            ViewBag.UkupnaZarada = IzracunajUkupnuZaradu(placanja);
            ViewBag.NoviKorisnici = ZadnjihN(korisnici, k => k.DatumRegistracije, BrojStavkiNaPocetnoj);
            ViewBag.ZadnjaPlacanja = ZadnjihN(placanja, p => p.DatumPlacanja, BrojStavkiNaPocetnoj);
            ViewBag.MjestaVanFunkcije = PrvaMjestaVanFunkcije(parkingMjesta, BrojStavkiNaPocetnoj);
        }

        private static double IzracunajUkupnuZaradu(List<Placanje> placanja)
        {
            double ukupnaZarada = 0;
            foreach (var placanje in placanja)
            {
                if (placanje.StatusPlacanja == StatusPlacanja.Uspjesno)
                {
                    ukupnaZarada += placanje.Iznos;
                }
            }
            return ukupnaZarada;
        }

        private static List<ParkingMjesto> PrvaMjestaVanFunkcije(List<ParkingMjesto> parkingMjesta, int najvise)
        {
            var rezultat = new List<ParkingMjesto>(najvise);
            foreach (var mjesto in parkingMjesta)
            {
                if (mjesto.Status != StatusMjesta.VanFunkcije)
                {
                    continue;
                }

                rezultat.Add(mjesto);
                if (rezultat.Count == najvise)
                {
                    break;
                }
            }
            return rezultat;
        }

        private bool JeObicanPrijavljeniKorisnik()
        {
            return User.Identity?.IsAuthenticated == true
                && !User.IsInRole(UlogaAdministrator)
                && !User.IsInRole(UlogaOperater);
        }

        private async Task PopuniPodatkeKorisnikaAsync()
        {
            var korisnik = await _userManager.GetUserAsync(User);
            if (korisnik == null)
            {
                return;
            }

            var mojeRezervacije = await _rezervacijaService.GetByKorisnikIdAsync(korisnik.Id);

            ViewBag.MojeRezervacijeCount = mojeRezervacije.Count;
            ViewBag.MojaAktivnaRezervacija = NajranijaAktivna(mojeRezervacije);
        }

        private static Rezervacija? NajranijaAktivna(List<Rezervacija> rezervacije)
        {
            Rezervacija? najranija = null;
            foreach (var rezervacija in rezervacije)
            {
                if (rezervacija.StatusRezervacije == StatusRezervacije.Aktivna &&
                    (najranija == null || rezervacija.VrijemePocetka < najranija.VrijemePocetka))
                {
                    najranija = rezervacija;
                }
            }
            return najranija;
        }

        /// <summary>
        /// Vraća N najnovijih stavki (opadajuće po ključu) bez sortiranja cijele liste.
        /// Stabilno je kao OrderByDescending: stavke s istim ključem zadržavaju originalni redoslijed.
        /// </summary>
        private static List<T> ZadnjihN<T>(List<T> izvor, Func<T, DateTime> kljuc, int n)
        {
            var rezultat = new List<T>(n + 1);
            var kljucevi = new List<DateTime>(n + 1);

            foreach (var stavka in izvor)
            {
                var k = kljuc(stavka);

                int pozicija = rezultat.Count;
                while (pozicija > 0 && kljucevi[pozicija - 1] < k)
                {
                    pozicija--;
                }

                if (pozicija >= n)
                {
                    continue;
                }

                rezultat.Insert(pozicija, stavka);
                kljucevi.Insert(pozicija, k);

                if (rezultat.Count > n)
                {
                    rezultat.RemoveAt(n);
                    kljucevi.RemoveAt(n);
                }
            }

            return rezultat;
        }

        public IActionResult Privacy()
        {
            return View();
        }

        [ResponseCache(Duration = 0, Location = ResponseCacheLocation.None, NoStore = true)]
        public IActionResult Error()
        {
            return View(new ErrorViewModel { RequestId = Activity.Current?.Id ?? HttpContext.TraceIdentifier });
        }
    }
}