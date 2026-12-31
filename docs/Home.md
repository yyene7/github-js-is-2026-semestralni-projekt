# Audio Generator

Konzolová aplikace v jazyce C# pro generování zvuku z wavetablů a jeho uložení do souboru `.wav`.
Semestrální práce do předmětu Informační systémy – autor Jan Šindler.

## 1. Popis problému a zadání

Program v prostředí konzole (CMD) vytvoří jednoduchý tón a uloží jej jako soubor WAV. Uživatel projde průvodcem, ve kterém volbami zvolí wavetable, výšku a délku tónu, případné úpravy a název souboru. Aplikace nemá grafické rozhraní.

- převod hudebních not na frekvence a výpočet vzorků wavetablu,
- generování tónu do pole vzorků,
- úpravy zvuku: ozvěna, simulace prostoru, ekvalizér, zvýraznění frekvenčního pásma,
- soft-limiter, normalizace na −3 dBFS a zápis do souboru WAV.

Omezení: běží pouze v konzoli, zvuk je monofonní (44100 Hz, 16bit PCM) a jde o jeden tón, nikoli o skladbu více not.

Použité konstrukce: větvení a cykly, jednorozměrná pole (`double[]`), vlastní metody, práce s konzolí a barvami a ošetření chybných vstupů pomocí `TryParse` a kontroly rozsahu.

## 2. Rozbor řešení (algoritmizace)

Program funguje jako průvodce krok za krokem – každý krok ověří volbu a převede ji na hodnotu pro další zpracování. Všechny vzorky jsou uloženy v jednom poli `double[]` (hodnota −1 až 1). Smyčka `while` v metodě `Main` umožňuje opakované spuštění programu.

```mermaid
flowchart TD
    A[Spuštění aplikace] --> B[Hlavní nabídka]
    B --> C{Volba v nabídce}
    C -->|1| D[Wavetable, výška, délka, úpravy]
    D --> E[Soft-limiter a normalizace]
    E --> F[Uložení do .wav]
    F --> B
    C -->|2| G[Nápověda]
    C -->|3| H[O programu]
    C -->|0| I[Ukončení]
    G --> B
    H --> B
```

Klíčové části kódu:

- **Wavetable** – hodnota vzorku pro fázi 0 až 1 (pro sinus `Math.Sin(2π · fáze)`).
- **Generování tónu** – fáze roste o `frekvence / 44100`, po překročení hodnoty 1 se odečte celá část.
- **Noty** – frekvence z komorního A (440 Hz): `440 · 2^((midi − 69) / 12)`.
- **Závěrečné ošetření** – soft-limiter (`Math.Tanh`), normalizace na −3 dBFS a zápis hlavičky i vzorků do WAV.

## 3. Uživatelská příručka a ukázky běhu

1. Aplikaci spusťte příkazem `dotnet run`.
2. V nabídce zadejte číslo volby a potvrďte Enter (volba `1` spustí průvodce, `0` ukončí program).
3. V průvodci zvolte wavetable, výšku, délku, úpravy a název souboru; soubor se uloží do složky `vystup`.
4. Při neplatném vstupu program neskončí, zobrazí červené hlášení a výzvu zopakuje.

Běžný chod – hlavní nabídka:

![Hlavní nabídka](img/bezeny-chod.png)

Chybný vstup – program vyzve k opakování zadání:

![Způsob zadání](img/chybny-vstup-1.png)

![Wavetable](img/chybny-vstup-2.png)

![Frekvence](img/chybny-vstup-3.png)
