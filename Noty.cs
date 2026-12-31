using System;

namespace AudioGenerator
{
    /// <summary>
    /// Pomocné výpočty pro převod hudebních not na frekvence v hertzích.
    /// </summary>
    internal static class Noty
    {
        /// <summary>Referenční frekvence komorního A (A4) v hertzích.</summary>
        private const double ReferencniFrekvence = 440.0;

        /// <summary>Číslo referenčního tónu A4 v systému MIDI.</summary>
        private const int ReferencniMidi = 69;

        /// <summary>Názvy not v rámci jedné oktávy včetně půltónů.</summary>
        public static readonly string[] NazvyNot =
        {
            "C", "C#", "D", "D#", "E", "F", "F#", "G", "G#", "A", "A#", "B"
        };

        /// <summary>
        /// Vypočítá frekvenci tónu v hertzích podle indexu noty a čísla oktávy.
        /// </summary>
        /// <param name="indexNoty">Index noty v poli <see cref="NazvyNot"/> v rozmezí 0 až 11.</param>
        /// <param name="oktava">Číslo oktávy, například 4 pro jednočárkovanou oktávu.</param>
        /// <returns>Frekvence tónu v hertzích.</returns>
        public static double Frekvence(int indexNoty, int oktava)
        {
            int midi = 12 * (oktava + 1) + indexNoty;
            return ReferencniFrekvence * Math.Pow(2.0, (midi - ReferencniMidi) / 12.0);
        }
    }
}
