# Audio Generator

Konzolová aplikace v jazyce C# pro generování jednoduchých zvuků z wavetablů a jejich ukládání do souboru ve formátu WAV.

Semestrální práce do předmětu Informační systémy.
Autor: Jan Šindler

## Popis

Aplikace běží výhradně v prostředí konzole (CMD). Uživatel projde průvodcem, ve kterém zvolí:

1. typ wavetablu (Sinus, Obdélník, Trojúhelník, Pila),
2. výšku tónu (nota ze seznamu, nebo frekvence v Hz),
3. délku tónu v sekundách,
4. řetězec úprav zvuku (ozvěna, simulace prostoru, ekvalizér, zvýraznění frekvenčního pásma),
5. název výstupního souboru.

Výsledný zvuk se po jemném omezení špiček (soft-limiter) normalizuje na úroveň -3 dBFS a uloží do složky `vystup` jako soubor `.wav`.

## Požadavky

- .NET SDK 10.0 nebo novější

## Spuštění

```bash
dotnet run
```

Program umožňuje opakované použití bez nutnosti ukončení. Ukončí se volbou `0` v hlavní nabídce.

## Struktura projektu

| Soubor | Popis |
|--------|-------|
| `Program.cs` | Vstupní bod, hlavní nabídka, průvodce a načítání vstupů |
| `Wavetable.cs` | Definice wavetablů a výpočet hodnoty vzorku |
| `Noty.cs` | Převod hudebních not na frekvence |
| `ToneGenerator.cs` | Generování tónu do pole vzorků |
| `Efekty.cs` | Úpravy zvuku (ozvěna, prostor, ekvalizér, zvýraznění pásma) |
| `ZpracovaniSignalu.cs` | Soft-limiter a normalizace hlasitosti |
| `WavWriter.cs` | Uložení vzorků do souboru WAV |

## Dokumentace

Podrobná dokumentace je zpracována na GitHub Wiki (soubor `docs/Home.md` obsahuje její zdrojový text).
