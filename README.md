# Survival Simulator – 30 dní na přežití

Semestrální projekt: konzolová survival hra v jazyce C#.

## O hře
Cílem je přežít **30 herních dní** v divočině. Hráč si každý den vybírá jednu akci a sleduje zdraví, hlad, žízeň, energii a inventář. Výsledek ovlivňují náhodné události a počasí.

## Spuštění
Je potřeba **.NET 9 SDK**. V kořenové složce repozitáře spusťte:

```bash
dotnet run
```

Hru ovládáte zadáním čísla z nabídky a klávesou Enter.

## Pravidla
- Hra trvá nejvýše 30 dní. Zdraví na nule znamená prohru.
- Každý den se provede jedna úspěšně zvolená činnost.
- Nabídka: hledání jídla, hledání vody, sbírání dřeva, stavba přístřešku, odpočinek, lov, rozdělání ohně a léčení.
- Pokud hráč nemá potřebné suroviny nebo energii, může zkusit jinou akci bez ztráty dne.
- Náhodné události a počasí mohou ovlivnit zdraví, zásoby či energii.
- Jídlo a voda se na konci dne automaticky spotřebují, pokud jsou dostupné.
- Oheň chrání před chladem a spotřebovává dřevo.
- Po skončení hry se zobrazí statistiky a lze začít znovu.

## Vývoj ve třech etapách
1. **Etapa 1:** základní herní cyklus, stavy hráče, inventář, přístřešek, náhodné události a statistiky. Vychází z původního projektu.
2. **Etapa 2:** změny počasí, lov zvířat, oheň a možnost opakovat neproveditelnou akci.
3. **Etapa 3:** popis algoritmů, uživatelská příručka, příklady testování a podklady pro GitHub Wiki.

Etapy jsou doloženy skutečnými commity v historii tohoto repozitáře. Výchozí zdrojový program byl pro první etapu zjednodušen a přepsán do odpovídajícího funkčního základu, nejde o bitově identický obsah původního ZIPu.

## Použité konstrukce
`if / else`, `while`, `for`, jednorozměrné a dvourozměrné pole, `Random`, `int.TryParse`, vlastní metody, barvy konzole.

## Dokumentace
Podrobný text připravený pro GitHub Wiki najdete v souboru [WIKI.md](WIKI.md).

## Stav ověření
Kód byl zkontrolován na úrovni zdrojového textu, ale nebyl v tomto prostředí spuštěn přes .NET. Před odevzdáním proveďte `dotnet build`, `dotnet run` a doplňte skutečné screenshoty konzole na Wiki.

## Finální vyvážení (etapa 3)
- Volba 8: léčení obnoví až 25 zdraví za 2 jídla, 1 vodu a 10 energie, pouze pokud zdraví není plné.
- Odpočinek v přístřešku obnoví navíc až 5 zdraví.
- Náhodná událost nastává s pravděpodobností 50 %, počasí každý den.
- Aktuální den se vypisuje také u volby činnosti; konečný výsledek a počet dokončených dní jsou i pod statistikami.
- Test léčení: při sníženém zdraví a dostatku zásob zvolit 8 a ověřit obnovu zdraví a odečtení zásob. Následné počasí a spotřeba zásob mohou stav dále změnit.
