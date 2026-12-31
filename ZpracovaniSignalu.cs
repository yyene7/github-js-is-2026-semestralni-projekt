using System;

namespace AudioGenerator
{
    /// <summary>
    /// Závěrečné zpracování signálu před uložením do souboru.
    /// Obsahuje jemné omezení špiček a normalizaci hlasitosti.
    /// </summary>
    internal static class ZpracovaniSignalu
    {
        /// <summary>
        /// Jemně omezí špičky signálu (soft-limiter), aby nedošlo k ostrému ořezu.
        /// Vzorky pod zvoleným prahem zůstávají nezměněné, vzorky nad prahem
        /// se plynule stlačí.
        /// </summary>
        /// <param name="vzorky">Vstupní vzorky signálu.</param>
        /// <param name="prah">Hodnota, od které se špičky začínají stlačovat (0 až 1).</param>
        /// <returns>Vzorky signálu po jemném omezení.</returns>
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

        /// <summary>
        /// Normalizuje signál tak, aby jeho nejvyšší vzorek odpovídal zadané
        /// úrovni v decibelech vůči plné stupnici (dBFS).
        /// </summary>
        /// <param name="vzorky">Vstupní vzorky signálu.</param>
        /// <param name="cilovaUrovenDbfs">Cílová úroveň špičky v dBFS (například -3).</param>
        /// <returns>Normalizované vzorky signálu.</returns>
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
