using System;

namespace AudioGenerator
{
    /// <summary>
    /// Typy základních periodických průběhů (wavetablů), ze kterých aplikace vychází.
    /// </summary>
    internal enum Wavetable
    {
        /// <summary>Hladký sinusový průběh.</summary>
        Sinus,

        /// <summary>Obdélníkový průběh s ostrými hranami.</summary>
        Obdelnik,

        /// <summary>Trojúhelníkový průběh.</summary>
        Trojuhelnik,

        /// <summary>Pilový průběh.</summary>
        Pila
    }

    /// <summary>
    /// Vypočítá hodnotu vzorku zvoleného wavetablu pro zadanou fázi průběhu.
    /// </summary>
    internal static class WavetableFactory
    {
        /// <summary>
        /// Vypočítá hodnotu wavetablu v rozmezí -1 až 1 pro zadanou fázi.
        /// </summary>
        /// <param name="wavetable">Zvolený typ průběhu.</param>
        /// <param name="faze">Fáze průběhu v rozmezí 0 až 1, kde 0 představuje začátek periody.</param>
        /// <returns>Hodnota vzorku v rozmezí -1 až 1.</returns>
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

        /// <summary>
        /// Vrací textový název wavetablu vhodný pro zobrazení v nabídce.
        /// </summary>
        /// <param name="wavetable">Zvolený typ průběhu.</param>
        /// <returns>Název wavetablu.</returns>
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
