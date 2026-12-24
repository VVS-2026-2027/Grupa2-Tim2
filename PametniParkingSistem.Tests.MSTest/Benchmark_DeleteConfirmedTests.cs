using Moq;
using PametniParkingSistem.Models;
using System.Diagnostics;

namespace PametniParkingSistem.Tests.MSTest
{
    // Mjerenje vremena i memorije za original i tri tuning verzije
    [TestClass]
    [DoNotParallelize]
    public class Benchmark_DeleteConfirmedTests
    {
        private const int Krugova = 20;
        private const int PozivaPoKrugu = 5000;

        public TestContext TestContext { get; set; } = null!;

        [TestMethod]
        [TestCategory("Benchmark")]
        public async Task Benchmark_OriginalITuningVerzije()
        {
            var vrijeme = new double[4, Krugova];
            var memorija = new double[4, Krugova];

            // Zagrijavanje: prva pokretanja su sporija, zato se ne računaju
            for (int krug = 0; krug < 2; krug++)
                for (int verzija = 0; verzija < 4; verzija++)
                    await Izmjeri(verzija);

            // Verzije se smjenjuju u svakom krugu, a početna se pomjera, da redoslijed ne utiče na rezultat
            for (int krug = 0; krug < Krugova; krug++)
            {
                for (int i = 0; i < 4; i++)
                {
                    int verzija = (krug + i) % 4;
                    var (us, bajtova) = await Izmjeri(verzija);
                    vrijeme[verzija, krug] = us;
                    memorija[verzija, krug] = bajtova;
                }
            }

            TestContext.WriteLine($"Poziva po verziji: {Krugova * PozivaPoKrugu}");
            TestContext.WriteLine("| Metoda | Vrijeme (us/poziv) | Memorija (B/poziv) |");
            TestContext.WriteLine("|---|---:|---:|");
            for (int verzija = 0; verzija < 4; verzija++)
            {
                string ime = "DeleteConfirmed" + (verzija == 0 ? "" : verzija.ToString());
                TestContext.WriteLine($"| {ime} | {Medijan(vrijeme, verzija):0.00} | {Medijan(memorija, verzija):0} |");
            }
        }

        // Jedan krug: vlasnik otkazuje rezervaciju koja ima plaćanje i email
        private static async Task<(double us, double bajtova)> Izmjeri(int verzija)
        {
            using var ok = new RezervacijaControllerOkruzenje();
            ok.Rezervacija.EmailZaObavijest = "samra@test.ba";
            ok.Placanja.Setup(p => p.GetUspjesnoPlacanjeZaRezervacijuAsync(1))
                .ReturnsAsync(new Placanje { Id = 1, RezervacijaId = 1 });
            var k = ok.Kontroler;

            GC.Collect();
            GC.WaitForPendingFinalizers();
            GC.Collect();

            long memorijaPrije = GC.GetTotalAllocatedBytes(true);
            var sat = Stopwatch.StartNew();

            for (int i = 0; i < PozivaPoKrugu; i++)
            {
                switch (verzija)
                {
                    case 1: await k.DeleteConfirmed1(1); break;
                    case 2: await k.DeleteConfirmed2(1); break;
                    case 3: await k.DeleteConfirmed3(1); break;
                    default: await k.DeleteConfirmed(1); break;
                }
            }

            sat.Stop();
            long memorijaPoslije = GC.GetTotalAllocatedBytes(true);

            return (sat.Elapsed.TotalMicroseconds / PozivaPoKrugu,
                    (memorijaPoslije - memorijaPrije) / (double)PozivaPoKrugu);
        }

        private static double Medijan(double[,] podaci, int verzija)
        {
            var v = Enumerable.Range(0, Krugova).Select(i => podaci[verzija, i]).OrderBy(x => x).ToArray();
            return (v[Krugova / 2 - 1] + v[Krugova / 2]) / 2;
        }
    }
}
