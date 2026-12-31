using System;

namespace AudioGenerator
{
    // Generuje zvukový signál (posloupnost vzorků) ze zvoleného wavetablu.
    internal static class ToneGenerator
    {
        // Vzorkovací frekvence použitá pro generování zvuku v hertzích.
        public const int VzorkovaciFrekvence = 44100;

        // Vygeneruje tón zadané frekvence a délky jako pole vzorků v rozmezí -1 až 1.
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
