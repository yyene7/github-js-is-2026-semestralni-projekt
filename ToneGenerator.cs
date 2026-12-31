using System;

namespace AudioGenerator
{
    /// <summary>
    /// Generuje zvukový signál (posloupnost vzorků) ze zvoleného wavetablu.
    /// </summary>
    internal static class ToneGenerator
    {
        /// <summary>Vzorkovací frekvence použitá pro generování zvuku v hertzích.</summary>
        public const int VzorkovaciFrekvence = 44100;

        /// <summary>
        /// Vygeneruje tón zvolené frekvence a délky jako pole vzorků v rozmezí -1 až 1.
        /// </summary>
        /// <param name="wavetable">Zvolený typ průběhu.</param>
        /// <param name="frekvence">Frekvence tónu v hertzích.</param>
        /// <param name="delkaSekundy">Délka tónu v sekundách.</param>
        /// <returns>Pole vzorků vygenerovaného tónu.</returns>
        public static double[] VygenerujTon(Wavetable wavetable, double frekvence, double delkaSekundy)
        {
            int pocetVzorku = (int)Math.Round(delkaSekundy * VzorkovaciFrekvence);
            double[] vzorky = new double[pocetVzorku];

            double prirustekFaze = frekvence / VzorkovaciFrekvence;
            double faze = 0.0;

            for (int i = 0; i < pocetVzorku; i++)
            {
                vzorky[i] = WavetableFactory.Vzorek(wavetable, faze);

                faze += prirustekFaze;
                if (faze >= 1.0)
                {
                    faze -= Math.Floor(faze);
                }
            }

            return vzorky;
        }
    }
}
