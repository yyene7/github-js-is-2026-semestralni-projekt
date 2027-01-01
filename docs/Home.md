# Audio Generator

Konzolová aplikace v jazyce C# pro generování zvuku z wavetablů a jeho uložení do souboru `.wav`.
Semestrální práce do předmětu Informační systémy – autor Jan Šindler.

## 1. Popis problému a zadání

Program umožní uživateli v prostředí konzole (CMD) vytvořit jednoduchý tón a uložit jej jako soubor WAV. Uživatel nepotřebuje žádné znalosti o zpracování signálu – provede jej průvodce, ve kterém číselnými volbami zvolí wavetable, výšku a délku tónu, případné úpravy a název souboru. Aplikace nemá grafické rozhraní.

Dílčí úkoly:

- výpočet vzorků wavetablu a převod hudebních not na frekvence,
- generování tónu do pole vzorků,
- úpravy zvuku (ozvěna, simulace prostoru, ekvalizér, zvýraznění frekvenčního pásma),
- soft-limiter, normalizace na −3 dBFS a zápis do souboru WAV.

Omezení:

- Běží pouze v konzoli, zvuk je monofonní, vzorkovací frekvence je 44100 Hz, 16 bitů na vzorek (PCM).
- Jde o jeden tón s úpravami, nikoli o skladbu více not.

Použité konstrukce: větvení (`if`, `switch`) a cykly (`while`, `for`), jednorozměrná pole (`double[]`), vlastní metody, práce s konzolí a barvami a ošetření chybných vstupů pomocí `TryParse` a kontroly rozsahu.

## 2. Rozbor řešení (algoritmizace)

Hlavní myšlenkou je průvodce krok za krokem: každý krok načte jednu volbu, ověří ji a převede na hodnotu pro další zpracování. Všechny vzorky jsou po celou dobu uloženy v jednom poli `double[]` (hodnota −1 až 1). Hlavní smyčka `while` v metodě `Main` zajišťuje opakované spuštění programu bez nutnosti jej ukončovat.

```csharp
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
        case 0:
            pokracovat = false;
            break;
    }
}
```

Vývojový diagram průvodce:

```mermaid
flowchart TD
    A[Spuštění aplikace] --> B[Hlavní nabídka]
    B --> C{Volba v nabídce}
    C -->|1| D[Wavetable]
    D --> E[Výška tónu]
    E --> F[Délka tónu]
    F --> G[Úpravy zvuku]
    G --> H[Soft-limiter a normalizace]
    H --> I[Uložení do .wav]
    I --> B
    C -->|2| J[Nápověda]
    C -->|3| K[O programu]
    J --> B
    K --> B
    C -->|0| L[Ukončení]
```

Klíčové části kódu:

- **Wavetable** – hodnota vzorku pro fázi 0 až 1, například pro sinus `Math.Sin(2π · fáze)`.
- **Generování tónu** – fáze roste o `frekvence / 44100`; po překročení hodnoty 1 se odečte celá část, aby se průběh opakoval.
- **Noty** – frekvence se počítá z komorního A (440 Hz): `440 · 2^((midi − 69) / 12)`.
- **Úpravy zvuku** – metody typu „pole → nové pole", které lze skládat do řetězce.
- **Závěrečné ošetření** – soft-limiter (`Math.Tanh`) a normalizace na −3 dBFS; třída `WavWriter` zapíše hlavičku RIFF/WAVE a vzorky jako 16bitová celá čísla.

## 3. Uživatelská příručka a ukázky běhu

Ovládání:

1. Aplikaci spusťte příkazem `dotnet run`.
2. V hlavní nabídce zadejte číslo volby a potvrďte klávesou Enter (volba `1` spustí průvodce, volba `0` aplikaci ukončí).
3. V průvodci postupně zvolte wavetable, výšku tónu, délku, případné úpravy a název souboru.
4. Soubor se uloží do složky `vystup` ve formátu `.wav`.

Hlavní nabídka:

![Hlavní nabídka](https://raw.githubusercontent.com/yyene7/github-js-is-2026-semestralni-projekt/main/docs/img/bezeny-chod.png)

### Průběh generování krok za krokem

Po spuštění se zobrazí úvodní obrazovka s názvem programu, autorem a verzí. Celý průvodce se spouští volbou `1` v hlavní nabídce.

![Úvodní obrazovka](https://raw.githubusercontent.com/yyene7/github-js-is-2026-semestralni-projekt/main/docs/img/uvodni-obrazovka.png)

**Krok 1 – volba wavetablu.** Uživatel zvolí jeden ze čtyř základních průběhů: sinus, obdélník, trojúhelník nebo pila.

![Krok 1 – volba wavetablu](https://raw.githubusercontent.com/yyene7/github-js-is-2026-semestralni-projekt/main/docs/img/wavetables.png)

**Krok 2 – volba výšky tónu.** Výšku lze zadat dvěma způsoby: výběrem noty ze seznamu, nebo přímým zadáním frekvence v Hz. Při výběru noty program zobrazí nabídku dvanácti not a po zvolení noty i oktávy vypočítá odpovídající frekvenci (na obrázku C1 = 32,70 Hz).

![Krok 2 – volba noty](https://raw.githubusercontent.com/yyene7/github-js-is-2026-semestralni-projekt/main/docs/img/noty.png)

**Krok 3 a 4 – délka tónu a úpravy zvuku.** Ve třetím kroku se zadá délka v sekundách. Ve čtvrtém kroku se vybírají úpravy zvuku (ozvěna, simulace prostoru, ekvalizér, zvýraznění pásma); úpravy se skládají do řetězce a ukončí se volbou `0`.

![Krok 3 a 4 – délka a nabídka úprav](https://raw.githubusercontent.com/yyene7/github-js-is-2026-semestralni-projekt/main/docs/img/krok3-4.png)

**Úprava – ozvěna.** Příklad zadání parametrů jedné úpravy: zpoždění, míra opakování a míra zapojení. Po použití program potvrdí, že byla úprava přidána do řetězce, a nabídne další.

![Úprava – ozvěna](https://raw.githubusercontent.com/yyene7/github-js-is-2026-semestralni-projekt/main/docs/img/uprava-ozvena.png)

**Krok 5 – výsledek a uložení.** Program vypíše souhrn (wavetable, frekvence, délka, počet vzorků a výsledná úroveň) a cestu k vytvořenému souboru `.wav`.

![Krok 5 – výsledek a uložení](https://raw.githubusercontent.com/yyene7/github-js-is-2026-semestralni-projekt/main/docs/img/krok5-ulozeni.png)

**Nápověda.** Volba `2` v hlavní nabídce zobrazí stručné vysvětlení ovládání.

![Nápověda](https://raw.githubusercontent.com/yyene7/github-js-is-2026-semestralni-projekt/main/docs/img/napoveda.png)

### Zachycení chybného vstupu

Neplatný vstup program neukončí; zobrazí červené hlášení a výzvu k opakování.

![Neplatný vstup – způsob zadání](https://raw.githubusercontent.com/yyene7/github-js-is-2026-semestralni-projekt/main/docs/img/chybny-vstup-1.png)

![Neplatný vstup – wavetable](https://raw.githubusercontent.com/yyene7/github-js-is-2026-semestralni-projekt/main/docs/img/chybny-vstup-2.png)

![Neplatný vstup – frekvence](https://raw.githubusercontent.com/yyene7/github-js-is-2026-semestralni-projekt/main/docs/img/chybny-vstup-3.png)
