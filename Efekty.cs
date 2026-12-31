using System;

namespace AudioGenerator
{
    /// <summary>
    /// Obsahuje jednotlivé úpravy zvuku, které lze postupně skládat do řetězce.
    /// Každá metoda přijímá pole vzorků a vrací nové pole upravených vzorků.
    /// </summary>
    internal static class Efekty
    {
        /// <summary>
        /// Přidá k signálu ozvěnu (zpožděnou a postupně slábnoucí kopii signálu).
        /// </summary>
        /// <param name="vzorky">Vstupní vzorky signálu.</param>
        /// <param name="zpozdeniMs">Zpoždění ozvěny v milisekundách.</param>
        /// <param name="miraOpakovani">Míra opakování ozvěny v rozmezí 0 až 1.</param>
        /// <param name="miraZapojeni">Poměr mezi původním a upraveným signálem v rozmezí 0 až 1.</param>
        /// <returns>Upravené vzorky signálu.</returns>
        public static double[] Ozvena(double[] vzorky, double zpozdeniMs, double miraOpakovani, double miraZapojeni)
        {
            int zpozdeniVzorku = (int)Math.Round(zpozdeniMs / 1000.0 * ToneGenerator.VzorkovaciFrekvence);
            double[] vystup = (double[])vzorky.Clone();

            for (int i = zpozdeniVzorku; i < vystup.Length; i++)
            {
                vystup[i] += miraOpakovani * vystup[i - zpozdeniVzorku];
            }

            return Smichat(vzorky, vystup, miraZapojeni);
        }

        /// <summary>
        /// Simuluje prostor pomocí několika postupně slábnoucích odrazů zvuku.
        /// </summary>
        /// <param name="vzorky">Vstupní vzorky signálu.</param>
        /// <param name="velikostProstoru">Velikost simulovaného prostoru v rozmezí 0 až 1.</param>
        /// <param name="miraZapojeni">Poměr mezi původním a upraveným signálem v rozmezí 0 až 1.</param>
        /// <returns>Upravené vzorky signálu.</returns>
        public static double[] Prostor(double[] vzorky, double velikostProstoru, double miraZapojeni)
        {
            int zakladniZpozdeni = (int)Math.Round((20.0 + velikostProstoru * 120.0) / 1000.0 * ToneGenerator.VzorkovaciFrekvence);
            int[] nasobky = { 1, 2, 3, 5 };
            double[] urovne = { 0.60, 0.40, 0.25, 0.15 };

            double[] vystup = (double[])vzorky.Clone();

            for (int odraz = 0; odraz < nasobky.Length; odraz++)
            {
                int zpozdeni = zakladniZpozdeni * nasobky[odraz];
                double uroven = urovne[odraz];

                for (int i = zpozdeni; i < vystup.Length; i++)
                {
                    vystup[i] += uroven * vzorky[i - zpozdeni];
                }
            }

            return Smichat(vzorky, vystup, miraZapojeni);
        }

        /// <summary>
        /// Dvoupásmový ekvalizér. Signál rozdělí na nízké a vysoké frekvence
        /// a každou část zesílí nebo zeslabí zadaným ziskem v decibelech.
        /// </summary>
        /// <param name="vzorky">Vstupní vzorky signálu.</param>
        /// <param name="ziskBasyDb">Zisk nízkých frekvencí v decibelech.</param>
        /// <param name="ziskVyskyDb">Zisk vysokých frekvencí v decibelech.</param>
        /// <returns>Upravené vzorky signálu.</returns>
        public static double[] Ekvalizer(double[] vzorky, double ziskBasyDb, double ziskVyskyDb)
        {
            double koeficient = KoeficientDolniPropusti(800.0);
            double ziskBasy = DecibelyNaZisk(ziskBasyDb);
            double ziskVysky = DecibelyNaZisk(ziskVyskyDb);

            double[] vystup = new double[vzorky.Length];
            double dolni = 0.0;

            for (int i = 0; i < vzorky.Length; i++)
            {
                dolni += koeficient * (vzorky[i] - dolni);
                double vysky = vzorky[i] - dolni;

                vystup[i] = dolni * ziskBasy + vysky * ziskVysky;
            }

            return vystup;
        }

        /// <summary>
        /// Zvýrazní vybrané frekvenční pásmo. Pásmo se získá rozdílem dvou
        /// dolních propustí a jeho zesílená část se přičte k původnímu signálu.
        /// </summary>
        /// <param name="vzorky">Vstupní vzorky signálu.</param>
        /// <param name="stredniFrekvence">Střední frekvence zvýrazňovaného pásma v hertzích.</param>
        /// <param name="ziskDb">Míra zvýraznění pásma v decibelech.</param>
        /// <returns>Upravené vzorky signálu.</returns>
        public static double[] ZvyraznitPasmo(double[] vzorky, double stredniFrekvence, double ziskDb)
        {
            double horniMez = stredniFrekvence * 1.5;
            double dolniMez = stredniFrekvence / 1.5;

            double koeficientHorni = KoeficientDolniPropusti(horniMez);
            double koeficientDolni = KoeficientDolniPropusti(dolniMez);
            double zisk = DecibelyNaZisk(ziskDb) - 1.0;

            double[] vystup = new double[vzorky.Length];
            double dolniPropustHorni = 0.0;
            double dolniPropustDolni = 0.0;

            for (int i = 0; i < vzorky.Length; i++)
            {
                dolniPropustHorni += koeficientHorni * (vzorky[i] - dolniPropustHorni);
                dolniPropustDolni += koeficientDolni * (vzorky[i] - dolniPropustDolni);

                double pasmo = dolniPropustHorni - dolniPropustDolni;
                vystup[i] = vzorky[i] + zisk * pasmo;
            }

            return vystup;
        }

        /// <summary>
        /// Smíchá původní a upravený signál podle zadaného poměru.
        /// </summary>
        /// <param name="puvodni">Původní vzorky signálu.</param>
        /// <param name="upraveny">Upravené vzorky signálu.</param>
        /// <param name="miraZapojeni">Poměr upraveného signálu v rozmezí 0 až 1.</param>
        /// <returns>Smíchané vzorky signálu.</returns>
        private static double[] Smichat(double[] puvodni, double[] upraveny, double miraZapojeni)
        {
            double[] vystup = new double[puvodni.Length];

            for (int i = 0; i < puvodni.Length; i++)
            {
                vystup[i] = puvodni[i] * (1.0 - miraZapojeni) + upraveny[i] * miraZapojeni;
            }

            return vystup;
        }

        /// <summary>
        /// Vypočítá koeficient jednoduché jednopólové dolní propusti pro zadanou mezní frekvenci.
        /// </summary>
        /// <param name="mezniFrekvence">Mezní frekvence propusti v hertzích.</param>
        /// <returns>Koeficient propusti.</returns>
        private static double KoeficientDolniPropusti(double mezniFrekvence)
        {
            return 1.0 - Math.Exp(-2.0 * Math.PI * mezniFrekvence / ToneGenerator.VzorkovaciFrekvence);
        }

        /// <summary>
        /// Převede zisk v decibelech na násobek amplitudy.
        /// </summary>
        /// <param name="decibely">Zisk v decibelech.</param>
        /// <returns>Násobek amplitudy.</returns>
        private static double DecibelyNaZisk(double decibely)
        {
            return Math.Pow(10.0, decibely / 20.0);
        }
    }
}
