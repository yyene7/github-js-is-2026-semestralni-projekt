using System;
using System.IO;

namespace AudioGenerator
{
    /// <summary>
    /// Ukládá zvuková data do souboru ve formátu WAV (PCM, 16 bitů, jeden kanál).
    /// </summary>
    internal static class WavWriter
    {
        /// <summary>Počet bitů na jeden vzorek ve výstupním souboru.</summary>
        private const int BituNaVzorek = 16;

        /// <summary>Počet zvukových kanálů ve výstupním souboru.</summary>
        private const short PocetKanalu = 1;

        /// <summary>
        /// Zapíše pole vzorků do souboru WAV. Hodnoty vzorků se očekávají v rozmezí -1 až 1.
        /// </summary>
        /// <param name="cesta">Cesta k souboru, do kterého se zvuk uloží.</param>
        /// <param name="vzorky">Vzorky signálu v rozmezí -1 až 1.</param>
        public static void Ulozit(string cesta, double[] vzorky)
        {
            using FileStream proud = new FileStream(cesta, FileMode.Create, FileAccess.Write);
            using BinaryWriter zapisovac = new BinaryWriter(proud);

            int velikostDat = vzorky.Length * (BituNaVzorek / 8);
            int bajtuZaSekundu = ToneGenerator.VzorkovaciFrekvence * PocetKanalu * (BituNaVzorek / 8);
            short zarovnaniBloku = (short)(PocetKanalu * (BituNaVzorek / 8));

            zapisovac.Write(new char[] { 'R', 'I', 'F', 'F' });
            zapisovac.Write(36 + velikostDat);
            zapisovac.Write(new char[] { 'W', 'A', 'V', 'E' });

            zapisovac.Write(new char[] { 'f', 'm', 't', ' ' });
            zapisovac.Write(16);
            zapisovac.Write((short)1);
            zapisovac.Write(PocetKanalu);
            zapisovac.Write(ToneGenerator.VzorkovaciFrekvence);
            zapisovac.Write(bajtuZaSekundu);
            zapisovac.Write(zarovnaniBloku);
            zapisovac.Write((short)BituNaVzorek);

            zapisovac.Write(new char[] { 'd', 'a', 't', 'a' });
            zapisovac.Write(velikostDat);

            foreach (double vzorek in vzorky)
            {
                double omezeny = Math.Clamp(vzorek, -1.0, 1.0);
                short hodnota = (short)Math.Round(omezeny * 32767.0);
                zapisovac.Write(hodnota);
            }
        }
    }
}
