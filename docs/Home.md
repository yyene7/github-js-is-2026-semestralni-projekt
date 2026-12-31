# Audio Generator

Konzolová aplikace v jazyce C# pro generování zvuků z wavetablů a jejich ukládání do souboru `.wav`.
Semestrální práce do předmětu Informační systémy, autor Jan Šindler.

## 1. Popis problému a zadání

Cílem programu je umožnit uživateli v prostředí konzole vytvořit jednoduchý zvuk a uložit jej do souboru ve formátu WAV. Uživatel nemusí mít žádné znalosti o zpracování signálu – program jej provede průvodcem, ve kterém postupně zvolí základní tvar vlny, výšku a délku tónu a případné zvukové úpravy.

Program řeší tyto dílčí úkoly:

- výpočet vzorků základního periodického průběhu (wavetablu),
- převod hudebních not na frekvence v hertzích,
- aplikaci zvukových úprav (ozvěna, simulace prostoru, ekvalizér, zvýraznění frekvenčního pásma),
- závěrečné ošetření hlasitosti (soft-limiter a normalizace),
- zápis výsledných vzorků do souboru WAV.

**Omezení programu:**

- Běží pouze v prostředí konzole (CMD), bez grafického rozhraní.
- Vytváří monofonní zvuk (jeden kanál), vzorkovací frekvence je pevně dána na 44100 Hz.
- Výstupem je soubor formátu WAV, 16 bitů na vzorek (PCM).
- Zvuk se skládá z jednoho tónu s volitelnými úpravami, nejde o skladbu více not.

**Použité programátorské konstrukce:**

- větvení (`if`, `switch`) a cykly (`while`, `for`, `foreach`),
- jednorozměrná pole (pole vzorků typu `double[]`),
- vlastní metody rozdělené podle funkce,
- práce s konzolí, barvami (`Console.ForegroundColor`) a kódováním,
- ošetření chybných vstupů pomocí `TryParse` a kontroly rozsahu.

## 2. Rozbor řešení (algoritmizace)

### Hlavní myšlenka

Program funguje jako průvodce složený z několika kroků. Každý krok načte od uživatele jednu volbu, ověří ji a převede na hodnotu, se kterou pracují další části programu. Vzorky zvuku jsou po celou dobu uloženy v jednom poli `double[]`, kde hodnota `-1` představuje nejnižší a `1` nejvyšší výchylku signálu.

### Spuštění a hlavní nabídka

Vstupní bod `Main` nastaví kódování konzole a spustí smyčku `while`, která zobrazuje hlavní nabídku, dokud uživatel nezvolí ukončení. Tím je splněn požadavek na opakované spuštění bez nutnosti program ukončovat.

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
        // ...
        case 0:
            pokracovat = false;
            break;
    }
}
```

### Vývojový diagram průvodce

```mermaid
flowchart TD
    A[Spustení aplikace] --> B[Hlavní nabídka]
    B --> C{Volba v nabídce}
    C -->|1| D[Průvodce generováním]
    D --> E[Volba wavetablu]
    E --> F[Volba výšky tónu]
    F --> G[Volba délky tónu]
    G --> H[Generování vzorků]
    H --> I[Řetězec úprav zvuku]
    I --> J[Soft-limiter a normalizace na -3 dBFS]
    J --> K[Uložení do souboru .wav]
    K --> B
    C -->|2| L[Nápověda]
    C -->|3| M[O programu]
    L --> B
    M --> B
    C -->|0| N[Ukončení aplikace]
```

### Generování tónu

Hodnotu wavetablu pro zadanou fázi (v rozmezí 0 až 1) vypočítá třída `WavetableFactory`. Pro každý typ průběhu platí jiný vzorec, například pro sinus jde o funkci `Math.Sin`.

```csharp
case Wavetable.Sinus:
    return Math.Sin(2.0 * Math.PI * faze);
case Wavetable.Pila:
    return 2.0 * faze - 1.0;
```

Třída `ToneGenerator` poté vyplní pole vzorků. Fáze se zvyšuje o hodnotu `frekvence / vzorkovacíFrekvence`, tedy o tolik, kolik period se za jeden vzorek posuneme. Jakmile fáze přesáhne `1`, odečte se celá část, aby se průběh opakoval.

```csharp
double prirustekFaze = frekvence / VzorkovaciFrekvence;
double faze = 0.0;

for (int i = 0; i < pocetVzorku; i++)
{
    vzorky[i] = WavetableFactory.Vzorek(wavetable, faze);
    faze += prirustekFaze;
    if (faze >= 1.0)
    {
        faze -= Math.Floor(faze);
    }
}
```

### Převod not na frekvenci

Frekvence tónu se počítá z referenčního komorního A (440 Hz) pomocí rovnoměrně temperovaného ladění. Každý půltón odpovídá násobení druhou odmocninou ze dvanácti.

```csharp
int midi = 12 * (oktava + 1) + indexNoty;
return 440.0 * Math.Pow(2.0, (midi - 69) / 12.0);
```

### Úpravy zvuku

Úpravy jsou realizovány jako čisté metody, které přijímají pole vzorků a vracejí nové pole. Díky tomu je lze skládat do řetězce v libovolném pořadí a opakovaně.

- **Ozvěna** – ke vzorku se přičítá předchozí vzorek posunutý o zvolené zpoždění, násobený mírou opakování.
- **Simulace prostoru** – obdobný princip, ale s několika odrazy o různých zpožděních a úrovních, čímž vzniká dojem prostoru.
- **Ekvalizér** – signál se jednoduchou dolní propustí rozdělí na nízké a vysoké frekvence, každá část se zesílí zadaným ziskem v decibelech a obě části se sečtou.
- **Zvýraznění pásma** – pásmo se získá rozdílem dvou dolních propustí (horní a dolní mez) a jeho zesílená část se přičte k původnímu signálu.

### Závěrečné ošetření a uložení

Před uložením se signál zbaví nežádoucích špiček funkcí soft-limiter (vzorky pod prahem zůstávají, vzorky nad prahem se plynule stlačí funkcí `Math.Tanh`) a následně se normalizuje tak, aby nejvyšší vzorek odpovídal úrovni -3 dBFS. Tím se zabrání přebuzení zvuku.

Zápis do souboru provádí třída `WavWriter`, která zapíše hlavičku WAV (identifikátory `RIFF`, `WAVE`, `fmt `, `data`, vzorkovací frekvenci, počet kanálů a bitovou hloubku) a poté jednotlivé vzorky převedené na 16bitová celá čísla.

## 3. Uživatelská příručka a ukázky běhu

### Ovládání

1. Aplikaci spusťte příkazem `dotnet run`.
2. V hlavní nabídce zadejte číslo volby a potvrďte klávesou Enter. Volba `1` spustí průvodce, volba `0` aplikaci ukončí.
3. V průvodci postupně zvolte wavetable, výšku tónu, délku a případné úpravy zvuku.
4. Na konci zadejte název souboru. Soubor se uloží do složky `vystup` ve formátu `.wav`.
5. Při neplatném vstupu program zobrazí červené hlášení a výzvu zopakuje.

### Ukázka běžného chodu

```
==================================================
   AUDIO GENERATOR  -  Jan Šindler  (verze 1.0)
   Konzolový generátor zvuku z wavetablů
==================================================

Hlavní nabídka:
  1 - Nové generování zvuku (průvodce)
  2 - Nápověda
  3 - O programu
  0 - Ukončit aplikaci
Vaše volba (0-3):

--------------------------------------------------
PRŮVODCE GENEROVÁNÍM ZVUKU
--------------------------------------------------
Krok 1 z 5: volba wavetablu
Dostupné wavetably:
  1 - Sinus
  2 - Obdélník
  3 - Trojúhelník
  4 - Pila
Wavetable (1-4): 2

Krok 2 z 5: volba výšky tónu
  1 - Vybrat notu ze seznamu
  2 - Zadat frekvenci přímo v Hz
Způsob zadání (1-2): 1
Nabídka not:
   1 = C       2 = C#      3 = D       4 = D#
   5 = E       6 = F       7 = F#      8 = G
   9 = G#     10 = A      11 = A#     12 = B

Nota (1-12): 5
Oktáva (0-8): 4
Zvolená nota E4 odpovídá 329.63 Hz.

Krok 3 z 5: volba délky tónu
Délka tónu v sekundách (0,1-10): 0.5

Krok 4 z 5: úpravy zvuku

Dostupné úpravy zvuku:
  1 - Přidat ozvěnu
  2 - Přidat simulaci prostoru
  3 - Použít ekvalizér
  4 - Zvýraznit zvolené frekvenční pásmo
  0 - Dokončit úpravy
Úprava (0-4): 1
Zpoždění ozvěny v ms (50-1500): 250
Míra opakování (0-0,9): 0.4
Míra zapojení (0-1): 0.5
Úprava byla použita a přidána do řetězce.
Úprava (0-4): 0

Krok 5 z 5: uložení zvuku

--------------------------------------------------
VÝSLEDEK GENEROVÁNÍ
--------------------------------------------------
Wavetable: Obdélník
Výška tónu: 329.63 Hz
Délka: 0.50 s
Počet vzorků: 22050 (vzorkovací frekvence 44100 Hz)
Výsledná úroveň špičky: -3 dBFS
Název souboru (např. ton1): demo_ukazka
Zvuk byl uložen do souboru: ...\github-js-is-2026-semestralni-projekt\vystup\demo_ukazka.wav
```

### Ukázka zachycení chybného vstupu

Při neplatném vstupu program neskončí, ale zobrazí hlášení a výzvu zopakuje:

```
Vaše volba (0-3): 9
Neplatný vstup. Zadejte celé číslo v rozsahu 0 až 3.
Vaše volba (0-3): abc
Neplatný vstup. Zadejte celé číslo v rozsahu 0 až 3.
Vaše volba (0-3):
```

```
Wavetable (1-4): 7
Neplatný vstup. Zadejte celé číslo v rozsahu 1 až 4.
Wavetable (1-4):
```

### Screenshoty

_Bude doplněno – proložte tuto část snímky obrazovky z reálného běhu programu (běžný chod a zachycení chybného vstupu)._
