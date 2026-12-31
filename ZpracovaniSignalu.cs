using System;

namespace AudioGenerator
{
    // Závěrečné zpracování signálu: jemné omezení špiček a normalizace hlasitosti.
    internal static class ZpracovaniSignalu
    {
        // Jemně omezí špičky signálu; vzorky nad prahem se plynule stlačí (0 až 1).
        public static double[] SoftLimiter(double[] vzorky, double prah)
        {
            double[] vystup = new double[vzorky.Length];

            for (int i = 0; i < vzorky.Length; i++)
            {
                double velikost = Math.Abs(vzorky[i]);

                if (velikost <= prah)
                {
                    vystup[i] = vzorky[i];
                }
                else
                {
                    double prebytek = velikost - prah;
                    double stlaceno = prah + (1.0 - prah) * Math.Tanh(prebytek / (1.0 - prah));
                    vystup[i] = Math.Sign(vzorky[i]) * stlaceno;
                }
            }

            return vystup;
        }

        // Normalizuje signál tak, aby nejvyšší vzorek odpovídal zadané úrovni v dBFS.
        public static double[] Normalizovat(double[] vzorky, double cilovaUrovenDbfs)
        {
            double maximum = 0.0;
            foreach (double vzorek in vzorky)
            {
                double velikost = Math.Abs(vzorek);
                if (velikost > maximum)
                {
                    maximum = velikost;
                }
            }

            if (maximum <= 0.0)
            {
                return (double[])vzorky.Clone();
            }

            double cilovaAmplituda = Math.Pow(10.0, cilovaUrovenDbfs / 20.0);
            double meritko = cilovaAmplituda / maximum;

            double[] vystup = new double[vzorky.Length];
            for (int i = 0; i < vzorky.Length; i++)
            {
                vystup[i] = vzorky[i] * meritko;
            }

            return vystup;
        }
    }
}
