using System;

namespace AudioGenerator
{
    // Pomocné výpočty pro převod hudebních not na frekvence v hertzích.
    internal static class Noty
    {
        // Referenční frekvence komorního A (A4) a jeho číslo v systému MIDI.
        private const double ReferencniFrekvence = 440.0;
        private const int ReferencniMidi = 69;

        // Názvy not v rámci jedné oktávy včetně půltónů.
        public static readonly string[] NazvyNot =
        {
            "C", "C#", "D", "D#", "E", "F", "F#", "G", "G#", "A", "A#", "B"
        };

        // Vypočítá frekvenci tónu z indexu noty (0 až 11) a čísla oktávy.
        public static double Frekvence(int indexNoty, int oktava)
        {
            int midi = 12 * (oktava + 1) + indexNoty;
            return ReferencniFrekvence * Math.Pow(2.0, (midi - ReferencniMidi) / 12.0);
        }
    }
}
