using System;

namespace AudioGenerator
{
    // Typy základních periodických průběhů (wavetablů).
    internal enum Wavetable
    {
        Sinus,
        Obdelnik,
        Trojuhelnik,
        Pila
    }

    // Vypočítá hodnotu vzorku wavetablu pro zadanou fázi průběhu.
    internal static class WavetableFactory
    {
        // Vrátí hodnotu wavetablu v rozmezí -1 až 1 pro fázi 0 až 1.
        public static double Vzorek(Wavetable wavetable, double faze)
        {
            switch (wavetable)
            {
                case Wavetable.Sinus:
                    return Math.Sin(2.0 * Math.PI * faze);

                case Wavetable.Obdelnik:
                    return faze < 0.5 ? 1.0 : -1.0;

                case Wavetable.Trojuhelnik:
                    return 4.0 * Math.Abs(faze - 0.5) - 1.0;

                case Wavetable.Pila:
                    return 2.0 * faze - 1.0;

                default:
                    return 0.0;
            }
        }

        // Vrátí textový název wavetablu pro zobrazení v nabídce.
        public static string Nazev(Wavetable wavetable)
        {
            switch (wavetable)
            {
                case Wavetable.Sinus:
                    return "Sinus";
                case Wavetable.Obdelnik:
                    return "Obdélník";
                case Wavetable.Trojuhelnik:
                    return "Trojúhelník";
                case Wavetable.Pila:
                    return "Pila";
                default:
                    return "Neznámý";
            }
        }
    }
}
