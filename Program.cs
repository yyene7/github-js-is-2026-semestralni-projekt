using System;
using System.Globalization;
using System.IO;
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
        private const string Verze = "1.0";

        /// <summary>Cílová úroveň špičky výstupního zvuku v dBFS.</summary>
        private const double CilovaUrovenDbfs = -3.0;

        /// <summary>Název složky, do které se ukládají vygenerované zvukové soubory.</summary>
        private const string SlozkaVystupu = "vystup";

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
        /// Provede uživatele vytvořením zvuku: umožní zvolit wavetable, výšku tónu,
        /// délku a následně i řetězec úprav zvuku, ze kterých vygeneruje výsledný signál.
        /// </summary>
        private static void SpustitPruvodce()
        {
            ZobrazNadpis("PRŮVODCE GENEROVÁNÍM ZVUKU");

            Console.WriteLine("Krok 1 z 5: volba wavetablu");
            Wavetable wavetable = NactiWavetable();

            Console.WriteLine();
            Console.WriteLine("Krok 2 z 5: volba výšky tónu");
            double frekvence = NactiFrekvenci();

            Console.WriteLine();
            Console.WriteLine("Krok 3 z 5: volba délky tónu");
            double delka = NactiDesetinneCislo(0.1, 10.0, "Délka tónu v sekundách (0,1-10): ");

            double[] vzorky = ToneGenerator.VygenerujTon(wavetable, frekvence, delka);

            Console.WriteLine();
            Console.WriteLine("Krok 4 z 5: úpravy zvuku");
            vzorky = ProvestUpravyZvuku(vzorky);

            Console.WriteLine();
            Console.WriteLine("Krok 5 z 5: uložení zvuku");
            vzorky = ZpracovaniSignalu.SoftLimiter(vzorky, 0.95);
            vzorky = ZpracovaniSignalu.Normalizovat(vzorky, CilovaUrovenDbfs);

            ZobrazNadpis("VÝSLEDEK GENEROVÁNÍ");
            ZapisZpravu($"Wavetable: {WavetableFactory.Nazev(wavetable)}");
            ZapisZpravu($"Výška tónu: {frekvence:F2} Hz");
            ZapisZpravu($"Délka: {delka:F2} s");
            ZapisZpravu($"Počet vzorků: {vzorky.Length} (vzorkovací frekvence {ToneGenerator.VzorkovaciFrekvence} Hz)");
            ZapisZpravu($"Výsledná úroveň špičky: {CilovaUrovenDbfs:F0} dBFS");

            string nazevSouboru = NactiNazevSouboru();
            Directory.CreateDirectory(SlozkaVystupu);
            string cesta = Path.Combine(SlozkaVystupu, nazevSouboru);

            try
            {
                WavWriter.Ulozit(cesta, vzorky);
                Console.WriteLine();
                ZapisZpravu($"Zvuk byl uložen do souboru: {Path.GetFullPath(cesta)}");
            }
            catch (IOException ex)
            {
                ZapisChybu($"Soubor se nepodařilo uložit: {ex.Message}");
            }

            CekejNaEnter();
        }

        /// <summary>
        /// Umožňuje postupně skládat úpravy zvuku do řetězce.
        /// Uživatel může libovolnou úpravu použít opakovaně nebo řetězec ukončit.
        /// </summary>
        /// <param name="vzorky">Vstupní vzorky vygenerovaného tónu.</param>
        /// <returns>Vzorky signálu po průchodu řetězcem úprav.</returns>
        private static double[] ProvestUpravyZvuku(double[] vzorky)
        {
            bool upravovat = true;
            while (upravovat)
            {
                Console.WriteLine();
                Console.ForegroundColor = ConsoleColor.Yellow;
                Console.WriteLine("Dostupné úpravy zvuku:");
                Console.ResetColor();
                Console.WriteLine("  1 - Přidat ozvěnu");
                Console.WriteLine("  2 - Přidat simulaci prostoru");
                Console.WriteLine("  3 - Použít ekvalizér");
                Console.WriteLine("  4 - Zvýraznit zvolené frekvenční pásmo");
                Console.WriteLine("  0 - Dokončit úpravy");

                int volba = NactiVolbu(0, 4, "Úprava");

                switch (volba)
                {
                    case 1:
                        vzorky = PouzijOzvenu(vzorky);
                        break;
                    case 2:
                        vzorky = PouzijProstor(vzorky);
                        break;
                    case 3:
                        vzorky = PouzijEkvalizer(vzorky);
                        break;
                    case 4:
                        vzorky = PouzijZvyrazneni(vzorky);
                        break;
                    case 0:
                        upravovat = false;
                        break;
                }

                if (volba != 0)
                {
                    ZapisZpravu("Úprava byla použita a přidána do řetězce.");
                }
            }

            return vzorky;
        }

        /// <summary>
        /// Načte parametry ozvěny a použije ji na signál.
        /// </summary>
        /// <param name="vzorky">Vstupní vzorky signálu.</param>
        /// <returns>Upravené vzorky signálu.</returns>
        private static double[] PouzijOzvenu(double[] vzorky)
        {
            double zpozdeni = NactiDesetinneCislo(50.0, 1500.0, "Zpoždění ozvěny v ms (50-1500): ");
            double opakovani = NactiDesetinneCislo(0.0, 0.9, "Míra opakování (0-0,9): ");
            double zapojeni = NactiDesetinneCislo(0.0, 1.0, "Míra zapojení (0-1): ");
            return Efekty.Ozvena(vzorky, zpozdeni, opakovani, zapojeni);
        }

        /// <summary>
        /// Načte parametry simulace prostoru a použije ji na signál.
        /// </summary>
        /// <param name="vzorky">Vstupní vzorky signálu.</param>
        /// <returns>Upravené vzorky signálu.</returns>
        private static double[] PouzijProstor(double[] vzorky)
        {
            double velikost = NactiDesetinneCislo(0.0, 1.0, "Velikost prostoru (0-1): ");
            double zapojeni = NactiDesetinneCislo(0.0, 1.0, "Míra zapojení (0-1): ");
            return Efekty.Prostor(vzorky, velikost, zapojeni);
        }

        /// <summary>
        /// Načte parametry ekvalizéru a použije ho na signál.
        /// </summary>
        /// <param name="vzorky">Vstupní vzorky signálu.</param>
        /// <returns>Upravené vzorky signálu.</returns>
        private static double[] PouzijEkvalizer(double[] vzorky)
        {
            double basyDb = NactiDesetinneCislo(-12.0, 12.0, "Zesílení basů v dB (-12 až 12): ");
            double vyskyDb = NactiDesetinneCislo(-12.0, 12.0, "Zesílení výšek v dB (-12 až 12): ");
            return Efekty.Ekvalizer(vzorky, basyDb, vyskyDb);
        }

        /// <summary>
        /// Načte parametry zvýraznění frekvenčního pásma a použije je na signál.
        /// </summary>
        /// <param name="vzorky">Vstupní vzorky signálu.</param>
        /// <returns>Upravené vzorky signálu.</returns>
        private static double[] PouzijZvyrazneni(double[] vzorky)
        {
            double stredniFrekvence = NactiDesetinneCislo(100.0, 8000.0, "Střední frekvence pásma v Hz (100-8000): ");
            double ziskDb = NactiDesetinneCislo(0.0, 12.0, "Míra zvýraznění v dB (0-12): ");
            return Efekty.ZvyraznitPasmo(vzorky, stredniFrekvence, ziskDb);
        }

        /// <summary>
        /// Zobrazí nabídku wavetablů a načte volbu uživatele.
        /// </summary>
        /// <returns>Zvolený typ wavetablu.</returns>
        private static Wavetable NactiWavetable()
        {
            Console.WriteLine("Dostupné wavetably:");
            Console.WriteLine("  1 - Sinus");
            Console.WriteLine("  2 - Obdélník");
            Console.WriteLine("  3 - Trojúhelník");
            Console.WriteLine("  4 - Pila");

            int volba = NactiVolbu(1, 4, "Wavetable");
            return (Wavetable)(volba - 1);
        }

        /// <summary>
        /// Načte výšku tónu. Uživatel může zvolit notu ze seznamu,
        /// nebo zadat frekvenci přímo v hertzích.
        /// </summary>
        /// <returns>Frekvence tónu v hertzích.</returns>
        private static double NactiFrekvenci()
        {
            Console.WriteLine("  1 - Vybrat notu ze seznamu");
            Console.WriteLine("  2 - Zadat frekvenci přímo v Hz");

            int volba = NactiVolbu(1, 2, "Způsob zadání");

            if (volba == 1)
            {
                return NactiNotu();
            }

            return NactiDesetinneCislo(20.0, 20000.0, "Frekvence v Hz (20-20000): ");
        }

        /// <summary>
        /// Zobrazí seznam not a načte od uživatele notu a oktávu,
        /// ze kterých vypočítá odpovídající frekvenci.
        /// </summary>
        /// <returns>Frekvence zvolené noty v hertzích.</returns>
        private static double NactiNotu()
        {
            Console.WriteLine("Nabídka not:");
            for (int i = 0; i < Noty.NazvyNot.Length; i++)
            {
                Console.Write($"  {i + 1,2} = {Noty.NazvyNot[i],-2}   ");
                if ((i + 1) % 4 == 0)
                {
                    Console.WriteLine();
                }
            }

            Console.WriteLine();
            int indexNoty = NactiVolbu(1, 12, "Nota") - 1;
            int oktava = NactiVolbu(0, 8, "Oktáva");

            double frekvence = Noty.Frekvence(indexNoty, oktava);
            ZapisZpravu($"Zvolená nota {Noty.NazvyNot[indexNoty]}{oktava} odpovídá {frekvence:F2} Hz.");
            return frekvence;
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
        /// <param name="vyzva">Text výzvy zobrazený před zadáním hodnoty.</param>
        /// <returns>Platná volba uživatele v zadaném rozsahu.</returns>
        private static int NactiVolbu(int minimum, int maximum, string vyzva = "Vaše volba")
        {
            while (true)
            {
                Console.Write($"{vyzva} ({minimum}-{maximum}): ");
                string? vstup = Console.ReadLine();

                if (int.TryParse(vstup, out int volba) && volba >= minimum && volba <= maximum)
                {
                    return volba;
                }

                ZapisChybu($"Neplatný vstup. Zadejte celé číslo v rozsahu {minimum} až {maximum}.");
            }
        }

        /// <summary>
        /// Načte od uživatele desetinné číslo a ověří, že leží v povoleném rozsahu.
        /// Přijímá jak desetinnou tečku, tak desetinnou čárku.
        /// </summary>
        /// <param name="minimum">Nejnižší povolená hodnota.</param>
        /// <param name="maximum">Nejvyšší povolená hodnota.</param>
        /// <param name="vyzva">Text výzvy zobrazený před zadáním hodnoty.</param>
        /// <returns>Platná hodnota uživatele v zadaném rozsahu.</returns>
        private static double NactiDesetinneCislo(double minimum, double maximum, string vyzva)
        {
            while (true)
            {
                Console.Write(vyzva);
                string vstup = (Console.ReadLine() ?? string.Empty).Replace(',', '.');

                if (double.TryParse(vstup, NumberStyles.Float, CultureInfo.InvariantCulture, out double hodnota)
                    && hodnota >= minimum && hodnota <= maximum)
                {
                    return hodnota;
                }

                ZapisChybu($"Neplatný vstup. Zadejte číslo v rozsahu {minimum} až {maximum}.");
            }
        }

        /// <summary>
        /// Načte od uživatele název výstupního souboru a ověří jeho platnost.
        /// Pokud název nemá příponu, doplní automaticky příponu .wav.
        /// </summary>
        /// <returns>Platný název souboru včetně přípony .wav.</returns>
        private static string NactiNazevSouboru()
        {
            while (true)
            {
                Console.Write("Název souboru (např. ton1): ");
                string nazev = (Console.ReadLine() ?? string.Empty).Trim();

                if (nazev.Length == 0)
                {
                    ZapisChybu("Název souboru nesmí být prázdný.");
                    continue;
                }

                if (nazev.IndexOfAny(Path.GetInvalidFileNameChars()) >= 0)
                {
                    ZapisChybu("Název souboru obsahuje nepovolené znaky.");
                    continue;
                }

                if (!nazev.EndsWith(".wav", StringComparison.OrdinalIgnoreCase))
                {
                    nazev += ".wav";
                }

                return nazev;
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
