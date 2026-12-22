using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Identity;
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Routing;
using PametniParkingSistem.Enums;
using PametniParkingSistem.Models;
using PametniParkingSistem.Services.Interfaces;

namespace PametniParkingSistem.Controllers
{
    [Authorize]
    public class RecenzijaController : Controller
    {
        private const string DetaljiAkcija = "Details";
        private const string RezervacijaKontroler = "Rezervacija";
        private const string KljucGreske = "Error";
        private const string KljucUspjeha = "Success";
        private const string KljucRezervacije = "RezervacijaId";
        private const string RezervacijaNijeZavrsena = "Recenziju možete ostaviti samo za završenu rezervaciju.";
        private const string RecenzijaVecPostoji = "Za ovu rezervaciju već postoji recenzija.";
        private const string RecenzijaDodana = "Recenzija je uspješno dodana.";

        private readonly IRecenzijaService _service;
        private readonly IRezervacijaService _rezervacijaService;
        private readonly UserManager<Korisnik> _userManager;

        public RecenzijaController(
            IRecenzijaService service,
            IRezervacijaService rezervacijaService,
            UserManager<Korisnik> userManager)
        {
            _service = service;
            _rezervacijaService = rezervacijaService;
            _userManager = userManager;
        }

        [AllowAnonymous]
        public async Task<IActionResult> Index()
        {
            return View(await _service.GetAllAsync());
        }

        public async Task<IActionResult> Details(int? id)
        {
            if (id == null) return NotFound();

            var recenzija = await _service.GetByIdAsync(id.Value);
            if (recenzija == null) return NotFound();

            return View(recenzija);
        }

        public async Task<IActionResult> Create(int rezervacijaId)
        {
            var korisnik = await _userManager.GetUserAsync(User);

            if (korisnik == null)
                return Unauthorized();

            var rezervacija = await _rezervacijaService.GetByIdAsync(rezervacijaId);

            if (rezervacija == null)
                return NotFound();

            if (rezervacija.KorisnikId != korisnik.Id)
                return Forbid();

            if (rezervacija.StatusRezervacije != StatusRezervacije.Zavrsena)
            {
                TempData["Error"] = "Recenziju možete ostaviti samo za završenu rezervaciju.";
                return RedirectToAction("Details", "Rezervacija", new { id = rezervacijaId });
            }

            if (await _service.ExistsForRezervacijaAsync(rezervacijaId))
            {
                TempData["Error"] = "Za ovu rezervaciju već postoji recenzija.";
                return RedirectToAction("Details", "Rezervacija", new { id = rezervacijaId });
            }

            ViewBag.RezervacijaId = rezervacijaId;

            return View(new Recenzija
            {
                RezervacijaId = rezervacijaId,
                Ocjena = 5
            });
        }

        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> Create(int rezervacijaId, Recenzija recenzija)
        {
            var korisnik = await _userManager.GetUserAsync(User);

            if (korisnik == null)
                return Unauthorized();

            var rezervacija = await _rezervacijaService.GetByIdAsync(rezervacijaId);

            if (rezervacija == null)
                return NotFound();

            if (rezervacija.KorisnikId != korisnik.Id)
                return Forbid();

            if (rezervacija.StatusRezervacije != StatusRezervacije.Zavrsena)
            {
                TempData["Error"] = "Recenziju možete ostaviti samo za završenu rezervaciju.";
                return RedirectToAction("Details", "Rezervacija", new { id = rezervacijaId });
            }

            if (await _service.ExistsForRezervacijaAsync(rezervacijaId))
            {
                TempData["Error"] = "Za ovu rezervaciju već postoji recenzija.";
                return RedirectToAction("Details", "Rezervacija", new { id = rezervacijaId });
            }

            if (!ModelState.IsValid)
            {
                ViewBag.RezervacijaId = rezervacijaId;
                return View(recenzija);
            }

            recenzija.KorisnikId = korisnik.Id;
            recenzija.RezervacijaId = rezervacijaId;
            recenzija.Datum = DateTime.Now;
            recenzija.Obrisan = false;

            await _service.AddAsync(recenzija);

            TempData["Success"] = "Recenzija je uspješno dodana.";

            return RedirectToAction("Details", "Rezervacija", new { id = rezervacijaId });
        }

        [NonAction]
        public async Task<IActionResult> Create1(int rezervacijaId, Recenzija recenzija)
        {
            var korisnik = await _userManager.GetUserAsync(User);

            if (korisnik == null)
                return Unauthorized();

            var korisnikId = korisnik.Id;

            var rezervacija = await _rezervacijaService.GetByIdAsync(rezervacijaId);

            if (rezervacija == null)
                return NotFound();

            if (rezervacija.KorisnikId != korisnikId)
                return Forbid();

            if (rezervacija.StatusRezervacije != StatusRezervacije.Zavrsena)
            {
                TempData["Error"] = "Recenziju možete ostaviti samo za završenu rezervaciju.";
                return RedirectToAction("Details", "Rezervacija", new { id = rezervacijaId });
            }

            if (await _service.ExistsForRezervacijaAsync(rezervacijaId))
            {
                TempData["Error"] = "Za ovu rezervaciju već postoji recenzija.";
                return RedirectToAction("Details", "Rezervacija", new { id = rezervacijaId });
            }

            if (!ModelState.IsValid)
            {
                ViewBag.RezervacijaId = rezervacijaId;
                return View(recenzija);
            }

            recenzija.KorisnikId = korisnikId;
            recenzija.RezervacijaId = rezervacijaId;
            recenzija.Datum = DateTime.Now;
            recenzija.Obrisan = false;

            await _service.AddAsync(recenzija);

            TempData["Success"] = "Recenzija je uspješno dodana.";

            return RedirectToAction("Details", "Rezervacija", new { id = rezervacijaId });
        }

        [NonAction]
        public async Task<IActionResult> Create2(int rezervacijaId, Recenzija recenzija)
        {
            var korisnik = await _userManager.GetUserAsync(User);

            if (korisnik == null)
                return Unauthorized();

            var korisnikId = korisnik.Id;

            var rezervacija = await _rezervacijaService.GetByIdAsync(rezervacijaId);

            if (rezervacija == null)
                return NotFound();

            if (rezervacija.KorisnikId != korisnikId)
                return Forbid();

            if (rezervacija.StatusRezervacije != StatusRezervacije.Zavrsena)
            {
                TempData["Error"] = "Recenziju možete ostaviti samo za završenu rezervaciju.";
                return RedirectToAction("Details", "Rezervacija", new { id = rezervacijaId });
            }

            if (await _service.ExistsForRezervacijaAsync(rezervacijaId))
            {
                TempData["Error"] = "Za ovu rezervaciju već postoji recenzija.";
                return RedirectToAction("Details", "Rezervacija", new { id = rezervacijaId });
            }

            if (!ModelState.IsValid)
            {
                ViewData["RezervacijaId"] = rezervacijaId;
                return View(recenzija);
            }

            recenzija.KorisnikId = korisnikId;
            recenzija.RezervacijaId = rezervacijaId;
            recenzija.Datum = DateTime.Now;
            recenzija.Obrisan = false;

            await _service.AddAsync(recenzija);

            TempData["Success"] = "Recenzija je uspješno dodana.";

            return RedirectToAction("Details", "Rezervacija", new { id = rezervacijaId });
        }

        [NonAction]
        public async Task<IActionResult> Create3(int rezervacijaId, Recenzija recenzija)
        {
            var korisnik = await _userManager.GetUserAsync(User);

            if (korisnik == null)
                return Unauthorized();

            var korisnikId = korisnik.Id;

            var rezervacija = await _rezervacijaService.GetByIdAsync(rezervacijaId);

            if (rezervacija == null)
                return NotFound();

            if (rezervacija.KorisnikId != korisnikId)
                return Forbid();

            if (rezervacija.StatusRezervacije != StatusRezervacije.Zavrsena)
            {
                TempData["Error"] = "Recenziju možete ostaviti samo za završenu rezervaciju.";
                return RedirectToAction("Details", "Rezervacija", new RouteValueDictionary { ["id"] = rezervacijaId });
            }

            if (await _service.ExistsForRezervacijaAsync(rezervacijaId))
            {
                TempData["Error"] = "Za ovu rezervaciju već postoji recenzija.";
                return RedirectToAction("Details", "Rezervacija", new RouteValueDictionary { ["id"] = rezervacijaId });
            }

            if (!ModelState.IsValid)
            {
                ViewData["RezervacijaId"] = rezervacijaId;
                return View(recenzija);
            }

            recenzija.KorisnikId = korisnikId;
            recenzija.RezervacijaId = rezervacijaId;
            recenzija.Datum = DateTime.Now;
            recenzija.Obrisan = false;

            await _service.AddAsync(recenzija);

            TempData["Success"] = "Recenzija je uspješno dodana.";

            return RedirectToAction("Details", "Rezervacija", new RouteValueDictionary { ["id"] = rezervacijaId });
        }

        [NonAction]
        public async Task<IActionResult> CreateRefaktorisan1(int rezervacijaId, Recenzija recenzija)
        {
            var korisnik = await _userManager.GetUserAsync(User);

            if (korisnik == null)
                return Unauthorized();

            var korisnikId = korisnik.Id;

            var rezervacija = await _rezervacijaService.GetByIdAsync(rezervacijaId);

            if (rezervacija == null)
                return NotFound();

            if (rezervacija.KorisnikId != korisnikId)
                return Forbid();

            if (rezervacija.StatusRezervacije != StatusRezervacije.Zavrsena)
            {
                TempData[KljucGreske] = RezervacijaNijeZavrsena;
                return RedirectToAction(DetaljiAkcija, RezervacijaKontroler, new { id = rezervacijaId });
            }

            if (await _service.ExistsForRezervacijaAsync(rezervacijaId))
            {
                TempData[KljucGreske] = RecenzijaVecPostoji;
                return RedirectToAction(DetaljiAkcija, RezervacijaKontroler, new { id = rezervacijaId });
            }

            if (!ModelState.IsValid)
            {
                ViewData[KljucRezervacije] = rezervacijaId;
                return View(recenzija);
            }

            recenzija.KorisnikId = korisnikId;
            recenzija.RezervacijaId = rezervacijaId;
            recenzija.Datum = DateTime.Now;
            recenzija.Obrisan = false;

            await _service.AddAsync(recenzija);

            TempData[KljucUspjeha] = RecenzijaDodana;

            return RedirectToAction(DetaljiAkcija, RezervacijaKontroler, new { id = rezervacijaId });
        }

        [NonAction]
        public async Task<IActionResult> CreateRefaktorisan2(int rezervacijaId, Recenzija recenzija)
        {
            var korisnik = await _userManager.GetUserAsync(User);

            if (korisnik == null)
                return Unauthorized();

            var korisnikId = korisnik.Id;

            var rezervacija = await _rezervacijaService.GetByIdAsync(rezervacijaId);

            if (rezervacija == null)
                return NotFound();

            if (rezervacija.KorisnikId != korisnikId)
                return Forbid();

            if (rezervacija.StatusRezervacije != StatusRezervacije.Zavrsena)
            {
                TempData[KljucGreske] = RezervacijaNijeZavrsena;
                return PreusmjeriNaRezervaciju(rezervacijaId);
            }

            if (await _service.ExistsForRezervacijaAsync(rezervacijaId))
            {
                TempData[KljucGreske] = RecenzijaVecPostoji;
                return PreusmjeriNaRezervaciju(rezervacijaId);
            }

            if (!ModelState.IsValid)
            {
                ViewData[KljucRezervacije] = rezervacijaId;
                return View(recenzija);
            }

            recenzija.KorisnikId = korisnikId;
            recenzija.RezervacijaId = rezervacijaId;
            recenzija.Datum = DateTime.Now;
            recenzija.Obrisan = false;

            await _service.AddAsync(recenzija);

            TempData[KljucUspjeha] = RecenzijaDodana;

            return PreusmjeriNaRezervaciju(rezervacijaId);
        }

        [NonAction]
        public async Task<IActionResult> CreateRefaktorisan(int rezervacijaId, Recenzija recenzija)
        {
            var (korisnikId, odbijanje) = await ProvjeriPravoNaRecenzijuAsync(rezervacijaId);

            if (odbijanje != null)
                return odbijanje;

            if (!ModelState.IsValid)
            {
                ViewData[KljucRezervacije] = rezervacijaId;
                return View(recenzija);
            }

            await SacuvajRecenzijuAsync(recenzija, korisnikId, rezervacijaId);

            return PreusmjeriNaRezervaciju(rezervacijaId);
        }

        private async Task<(string KorisnikId, IActionResult? Odbijanje)> ProvjeriPravoNaRecenzijuAsync(int rezervacijaId)
        {
            var korisnik = await _userManager.GetUserAsync(User);

            if (korisnik == null)
                return (string.Empty, Unauthorized());

            var korisnikId = korisnik.Id;
            var rezervacija = await _rezervacijaService.GetByIdAsync(rezervacijaId);

            if (rezervacija == null)
                return (korisnikId, NotFound());

            if (rezervacija.KorisnikId != korisnikId)
                return (korisnikId, Forbid());

            if (rezervacija.StatusRezervacije != StatusRezervacije.Zavrsena)
                return (korisnikId, PreusmjeriSGreskom(rezervacijaId, RezervacijaNijeZavrsena));

            if (await _service.ExistsForRezervacijaAsync(rezervacijaId))
                return (korisnikId, PreusmjeriSGreskom(rezervacijaId, RecenzijaVecPostoji));

            return (korisnikId, null);
        }

        private async Task SacuvajRecenzijuAsync(Recenzija recenzija, string korisnikId, int rezervacijaId)
        {
            recenzija.KorisnikId = korisnikId;
            recenzija.RezervacijaId = rezervacijaId;
            recenzija.Datum = DateTime.Now;
            recenzija.Obrisan = false;

            await _service.AddAsync(recenzija);

            TempData[KljucUspjeha] = RecenzijaDodana;
        }

        private IActionResult PreusmjeriSGreskom(int rezervacijaId, string poruka)
        {
            TempData[KljucGreske] = poruka;
            return PreusmjeriNaRezervaciju(rezervacijaId);
        }

        private RedirectToActionResult PreusmjeriNaRezervaciju(int rezervacijaId)
        {
            return RedirectToAction(DetaljiAkcija, RezervacijaKontroler,
                new { id = rezervacijaId });
        }

        [Authorize(Roles = "Administrator,Operater")]
        public async Task<IActionResult> Delete(int? id)
        {
            if (id == null) return NotFound();

            var recenzija = await _service.GetByIdAsync(id.Value);
            if (recenzija == null) return NotFound();

            return View(recenzija);
        }

        [HttpPost, ActionName("Delete")]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> DeleteConfirmed(int id)
        {
            var recenzija = await _service.GetByIdAsync(id);

            if (recenzija == null)
                return NotFound();

            if (!User.IsInRole("Administrator") && !User.IsInRole("Operater"))
                return Forbid();

            await _service.DeleteAsync(id);

            TempData["Success"] = "Recenzija je obrisana.";

            return RedirectToAction(nameof(Index));
        }
    }
}