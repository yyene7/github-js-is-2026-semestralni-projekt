using System;
using System.Text;

namespace AudioGenerator
{
    /// <summary>
    /// Hlavní třída konzolové aplikace pro generování zvuku z wavetablů.
    /// Obsahuje vstupní bod programu, hlavní nabídku a pomocné metody pro komunikaci s uživatelem.
    /// </summary>
    internal static class Program
    {
        /// <summary>Název aplikace zobrazený v hlavičce.</summary>
        private const string NazevAplikace = "AUDIO GENERATOR";

        /// <summary>Jméno autora semestrální práce.</summary>
        private const string Autor = "Jan Šindler";

        /// <summary>Verze aplikace odpovídající aktuální etapě vývoje.</summary>
        private const string Verze = "0.1";

        /// <summary>
        /// Vstupní bod aplikace. Nastaví kódování konzole, zobrazí uvítání
        /// a spustí hlavní smyčku nabídky, která umožňuje opakované použití programu.
        /// </summary>
        private static void Main()
        {
            Console.OutputEncoding = Encoding.UTF8;

            ZobrazUvitani();

            bool pokracovat = true;
            while (pokracovat)
            {
                ZobrazHlavniNabidku();
                int volba = NactiVolbu(0, 3);

                switch (volba)
                {
                    case 1:
                        SpustitPruvodce();
                        break;
                    case 2:
                        ZobrazNapovedu();
                        break;
                    case 3:
                        ZobrazOProgramu();
                        break;
                    case 0:
                        pokracovat = false;
                        break;
                }
            }

            Console.WriteLine();
            ZapisZpravu("Aplikace byla ukončena. Děkuji za použití.");
        }

        /// <summary>
        /// Zobrazí úvodní uvítací obrazovku s názvem a verzí aplikace.
        /// </summary>
        private static void ZobrazUvitani()
        {
            VymazObrazovku();
            Console.ForegroundColor = ConsoleColor.Cyan;
            Console.WriteLine("==================================================");
            Console.WriteLine($"   {NazevAplikace}  -  {Autor}  (verze {Verze})");
            Console.WriteLine("   Konzolový generátor zvuku z wavetablů");
            Console.WriteLine("==================================================");
            Console.ResetColor();
            Console.WriteLine();
        }

        /// <summary>
        /// Vypíše hlavní nabídku dostupných akcí.
        /// </summary>
        private static void ZobrazHlavniNabidku()
        {
            Console.WriteLine();
            Console.ForegroundColor = ConsoleColor.Yellow;
            Console.WriteLine("Hlavní nabídka:");
            Console.ResetColor();
            Console.WriteLine("  1 - Nové generování zvuku (průvodce)");
            Console.WriteLine("  2 - Nápověda");
            Console.WriteLine("  3 - O programu");
            Console.WriteLine("  0 - Ukončit aplikaci");
        }

        /// <summary>
        /// Spustí průvodce generováním zvuku. V této etapě slouží jako připravené
        /// rozhraní, které bude v dalších etapách doplněno o volbu wavetablu a efektů.
        /// </summary>
        private static void SpustitPruvodce()
        {
            ZobrazNadpis("PRŮVODCE GENEROVÁNÍM ZVUKU");

            Console.WriteLine("Tato část aplikace je připravena pro další etapu vývoje.");
            Console.WriteLine("V průvodci bude možné zvolit:");
            Console.WriteLine("  - typ wavetablu a výšku tónu,");
            Console.WriteLine("  - řetězec úprav zvuku (ozvěna, simulace prostoru, ekvalizér),");
            Console.WriteLine("  - výsledné uložení zvuku do souboru .wav.");
            Console.WriteLine();

            CekejNaEnter();
        }

        /// <summary>
        /// Zobrazí krátkou nápovědu k ovládání aplikace.
        /// </summary>
        private static void ZobrazNapovedu()
        {
            ZobrazNadpis("NÁPOVĚDA");

            Console.WriteLine("Aplikace se ovládá zadáním čísla volby a potvrzením klávesou Enter.");
            Console.WriteLine("Pro návrat do hlavní nabídky slouží vždy volba 0.");
            Console.WriteLine("Při zadání neplatného vstupu aplikace zobrazí výzvu k opravě");
            Console.WriteLine("a neskončí, dokud není zadána platná hodnota.");
            Console.WriteLine();

            CekejNaEnter();
        }

        /// <summary>
        /// Zobrazí základní informace o programu a jeho autorovi.
        /// </summary>
        private static void ZobrazOProgramu()
        {
            ZobrazNadpis("O PROGRAMU");

            Console.WriteLine($"{NazevAplikace} - semestrální práce z předmětu Informační systémy.");
            Console.WriteLine($"Autor: {Autor}");
            Console.WriteLine($"Verze: {Verze}");
            Console.WriteLine("Program slouží k vytvoření krátkého zvuku a jeho uložení do souboru .wav.");
            Console.WriteLine();

            CekejNaEnter();
        }

        /// <summary>
        /// Načte od uživatele celočíselnou volbu a ověří, že leží v povoleném rozsahu.
        /// V případě neplatného vstupu výzvu opakuje.
        /// </summary>
        /// <param name="minimum">Nejnižší povolená hodnota.</param>
        /// <param name="maximum">Nejvyšší povolená hodnota.</param>
        /// <returns>Platná volba uživatele v zadaném rozsahu.</returns>
        private static int NactiVolbu(int minimum, int maximum)
        {
            while (true)
            {
                Console.Write($"Vaše volba ({minimum}-{maximum}): ");
                string? vstup = Console.ReadLine();

                if (int.TryParse(vstup, out int volba) && volba >= minimum && volba <= maximum)
                {
                    return volba;
                }

                ZapisChybu($"Neplatný vstup. Zadejte celé číslo v rozsahu {minimum} až {maximum}.");
            }
        }

        /// <summary>
        /// Vymaže obrazovku konzole. V případě, že výstup není směrován do
        /// skutečné konzole, vymazání přeskočí, aby nedošlo k pádu programu.
        /// </summary>
        private static void VymazObrazovku()
        {
            if (!Console.IsOutputRedirected)
            {
                Console.Clear();
            }
        }

        /// <summary>
        /// Zobrazí jednoznačně oddělený nadpis zvolené sekce.
        /// </summary>
        /// <param name="text">Text nadpisu.</param>
        private static void ZobrazNadpis(string text)
        {
            Console.WriteLine();
            Console.ForegroundColor = ConsoleColor.Yellow;
            Console.WriteLine("--------------------------------------------------");
            Console.WriteLine(text);
            Console.WriteLine("--------------------------------------------------");
            Console.ResetColor();
        }

        /// <summary>
        /// Vypíše běžnou informativní zprávu zelenou barvou.
        /// </summary>
        /// <param name="text">Text zprávy.</param>
        private static void ZapisZpravu(string text)
        {
            Console.ForegroundColor = ConsoleColor.Green;
            Console.WriteLine(text);
            Console.ResetColor();
        }

        /// <summary>
        /// Vypíše chybové hlášení červenou barvou.
        /// </summary>
        /// <param name="text">Text chybového hlášení.</param>
        private static void ZapisChybu(string text)
        {
            Console.ForegroundColor = ConsoleColor.Red;
            Console.WriteLine(text);
            Console.ResetColor();
        }

        /// <summary>
        /// Pozastaví běh programu a vyčká na stisk klávesy Enter.
        /// </summary>
        private static void CekejNaEnter()
        {
            Console.ForegroundColor = ConsoleColor.DarkGray;
            Console.Write("Pokračujte stiskem klávesy Enter...");
            Console.ResetColor();
            Console.ReadLine();
        }
    }
}
