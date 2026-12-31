using System;
using System.Globalization;
using System.IO;
using System.Text;

namespace AudioGenerator
{
    // Hlavní třída aplikace: vstupní bod, hlavní nabídka a komunikace s uživatelem.
    internal static class Program
    {
        private const string NazevAplikace = "AUDIO GENERATOR";
        private const string Autor = "Jan Šindler";
        private const string Verze = "1.0";
        private const double CilovaUrovenDbfs = -3.0;
        private const string SlozkaVystupu = "vystup";

        // Vstupní bod: nastaví kódování a spustí hlavní smyčku nabídky.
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

        // Zobrazí úvodní uvítací obrazovku s názvem a verzí aplikace.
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

        // Vypíše hlavní nabídku dostupných akcí.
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

        // Provede uživatele vytvořením zvuku (wavetable, výška, délka a úpravy).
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

        // Umožňuje skládat úpravy zvuku do řetězce (lze použít i opakovaně).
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

        // Načte parametry ozvěny a použije ji na signál.
        private static double[] PouzijOzvenu(double[] vzorky)
        {
            double zpozdeni = NactiDesetinneCislo(50.0, 1500.0, "Zpoždění ozvěny v ms (50-1500): ");
            double opakovani = NactiDesetinneCislo(0.0, 0.9, "Míra opakování (0-0,9): ");
            double zapojeni = NactiDesetinneCislo(0.0, 1.0, "Míra zapojení (0-1): ");
            return Efekty.Ozvena(vzorky, zpozdeni, opakovani, zapojeni);
        }

        // Načte parametry simulace prostoru a použije ji na signál.
        private static double[] PouzijProstor(double[] vzorky)
        {
            double velikost = NactiDesetinneCislo(0.0, 1.0, "Velikost prostoru (0-1): ");
            double zapojeni = NactiDesetinneCislo(0.0, 1.0, "Míra zapojení (0-1): ");
            return Efekty.Prostor(vzorky, velikost, zapojeni);
        }

        // Načte parametry ekvalizéru a použije ho na signál.
        private static double[] PouzijEkvalizer(double[] vzorky)
        {
            double basyDb = NactiDesetinneCislo(-12.0, 12.0, "Zesílení basů v dB (-12 až 12): ");
            double vyskyDb = NactiDesetinneCislo(-12.0, 12.0, "Zesílení výšek v dB (-12 až 12): ");
            return Efekty.Ekvalizer(vzorky, basyDb, vyskyDb);
        }

        // Načte parametry zvýraznění frekvenčního pásma a použije je na signál.
        private static double[] PouzijZvyrazneni(double[] vzorky)
        {
            double stredniFrekvence = NactiDesetinneCislo(100.0, 8000.0, "Střední frekvence pásma v Hz (100-8000): ");
            double ziskDb = NactiDesetinneCislo(0.0, 12.0, "Míra zvýraznění v dB (0-12): ");
            return Efekty.ZvyraznitPasmo(vzorky, stredniFrekvence, ziskDb);
        }

        // Zobrazí nabídku wavetablů a načte volbu uživatele.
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

        // Načte výšku tónu (nota ze seznamu nebo frekvence přímo v Hz).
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

        // Zobrazí seznam not a načte notu a oktávu; vrátí odpovídající frekvenci.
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

        // Zobrazí krátkou nápovědu k ovládání aplikace.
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

        // Zobrazí základní informace o programu a jeho autorovi.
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

        // Načte celočíselnou volbu a ověří rozsah (při chybě výzvu opakuje).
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

        // Načte desetinné číslo a ověří rozsah (přijímá tečku i čárku).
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

        // Načte název výstupního souboru a případně doplní příponu .wav.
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

        // Vymaže obrazovku; pokud je výstup přesměrován, vymazání přeskočí.
        private static void VymazObrazovku()
        {
            if (!Console.IsOutputRedirected)
            {
                Console.Clear();
            }
        }

        // Zobrazí jednoznačně oddělený nadpis zvolené sekce.
        private static void ZobrazNadpis(string text)
        {
            Console.WriteLine();
            Console.ForegroundColor = ConsoleColor.Yellow;
            Console.WriteLine("--------------------------------------------------");
            Console.WriteLine(text);
            Console.WriteLine("--------------------------------------------------");
            Console.ResetColor();
        }

        // Vypíše běžnou informativní zprávu zelenou barvou.
        private static void ZapisZpravu(string text)
        {
            Console.ForegroundColor = ConsoleColor.Green;
            Console.WriteLine(text);
            Console.ResetColor();
        }

        // Vypíše chybové hlášení červenou barvou.
        private static void ZapisChybu(string text)
        {
            Console.ForegroundColor = ConsoleColor.Red;
            Console.WriteLine(text);
            Console.ResetColor();
        }

        // Pozastaví běh programu a vyčká na stisk klávesy Enter.
        private static void CekejNaEnter()
        {
            Console.ForegroundColor = ConsoleColor.DarkGray;
            Console.Write("Pokračujte stiskem klávesy Enter...");
            Console.ResetColor();
            Console.ReadLine();
        }
    }
}
