# Survival Simulator – 30 dní na přežití

**Semestrální projekt – konzolová aplikace v C#**

## 1. Popis problému a zadání

### Cíl
Vytvořit textovou survival hru, ve které se hráč snaží přežít **30 dní v divočině**. Musí spravovat zdraví, hlad, žízeň, energii a zásoby. Každý den zvolí jednu aktivitu. Náhodná událost nastává s pravděpodobností 50 %. Hru ztěžují náhodné události a počasí.

### Omezení
- Jedna dokončená aktivita za den.
- Hra se ovládá textově v konzoli.
- Rozsahy stavů hráče jsou 0 až 100; zdraví 0 znamená konec hry.
- Přístřešek se staví za 5 dřeva a 20 energie.
- Oheň vyžaduje 3 dřeva a 10 energie a následně spotřebovává dřevo.
- Lov může být neúspěšný; používá náhodnou pravděpodobnost.

## 2. Vývoj po etapách

### Etapa 1 – základní přežití
Základ ze studentského projektu: hlavní nabídka, herní cyklus, stavy hráče, inventář, hledání vody a jídla, dřevo, přístřešek, odpočinek, pět náhodných událostí a statistiky. V projektu jsou `TryParse`, podmínky, cykly, pole a práce s barvami.

### Etapa 2 – rozšíření
- Nový lov: odečte 25 energie; s pravděpodobností 60 % získá hráč 4 jídla.
- Nový oheň: pro vytvoření vyžaduje 3 dřeva a 10 energie; chrání před chladem. Na konci dne spotřebuje 1 další dřevo, případně zhasne.
- Počasí: každý den náhodně slunečno, déšť, vítr nebo mráz. Déšť snižuje žízeň, vítr může ubrat energii a mráz zdraví.
- Neproveditelné akce již neukončí den; uživatel může zvolit jinou.

### Etapa 3 – dokončení a dokumentace
README, algoritmizace, diagram, příručka a testovací scénáře. Aktualizovaná hra byla spuštěna uživatelem a její průběh je doložen screenshoty níže.

## 3. Algoritmizace

### Použité datové struktury
- `int den, zdravi, hlad, zizen, energie` – stav hráče.
- `int drevo, jidlo, voda` – inventář.
- `bool pristres, ohen` – trvalá ochrana přístřešku a aktuální existence ohně.
- `int[] statistiky` – počet úspěšně provedených akcí (osm typů).
- `string[,] udalosti` – dvourozměrné pole: název a popis pěti událostí.
- `string[] pocasi` – seznam čtyř typů počasí.
- `Random nahoda` – generuje náhodný počet zásob, událost, počasí a výsledek lovu.

### Hlavní algoritmus
1. Zobrazí se úvodní menu a metoda `NactiVolbu` ověří vstup.
2. U nové hry se nastaví počáteční zdraví, energie, zásoby a počítadla.
3. Dokud den nepřesáhne 30 a hráč má zdraví nad nulou, zobrazí se stav a nabídka.
4. Vybraná akce ověří potřebnou energii a zásoby. Při nesplnění se nabídka opakuje.
5. Po provedené akci program náhodně vybere počasí a s pravděpodobností 50 % událost.
6. Proběhne spotřeba dřeva v ohni, jídla a vody. Následuje změna hladu, žízně a případně zdraví.
7. Program omezí hodnoty na interval 0–100 a přejde na další den.
8. Nakonec se vypíše vítězství/prohra a statistiky. Uživatel může hrát znovu.

### Vývojový diagram
```mermaid
flowchart TD
    A([Start]) --> B[Hlavní menu]
    B --> C{Nová hra?}
    C -- Pravidla --> B
    C -- Konec --> Z([Konec programu])
    C -- Ano --> D[Inicializace stavu a inventáře]
    D --> E{Den <= 30 a zdraví > 0?}
    E -- Ano --> F[Výpis stavu a volba činnosti]
    F --> G{Lze akci provést?}
    G -- Ne --> F
    G -- Ano --> H[Úprava zásob a energie]
    H --> I[Náhodné počasí]
    I --> J[Náhodná událost s 50% šancí]
    J --> K[Oheň a spotřeba zásob]
    K --> L[Hlad, žízeň, zdraví]
    L --> M[Další den]
    M --> E
    E -- Ne --> N[Výsledek a statistiky]
    N --> O{Nová hra?}
    O -- Ano --> B
    O -- Ne --> Z
```

### Důležitá část kódu – bezpečné načítání
```csharp
int NactiVolbu(int minimum, int maximum)
{
    int volba;
    while (!int.TryParse(Console.ReadLine(), out volba)
           || volba < minimum || volba > maximum)
    {
        Console.Write($"Neplatna volba. Zadej cislo od {minimum} do {maximum}: ");
    }
    return volba;
}
```
`TryParse` zabrání pádu při zadání textu a kontrola intervalu vyloučí nedostupné volby.

### Důležitá část kódu – náhodný lov
```csharp
energie -= 25;
if (nahoda.Next(0, 100) < 60)
{
    jidlo += 4;
}
```
`Next(0, 100)` vrací celé číslo 0–99. Podmínka je pravdivá pro 60 ze 100 možností.

## 4. Uživatelská příručka

### Požadavky
.NET 9 SDK, terminál nebo Visual Studio / VS Code.

### Spuštění
```bash
dotnet run
```
### Ovládání
1. V hlavní nabídce stiskněte 1 (nová hra), 2 (pravidla), nebo 3 (konec).
2. V každém dni zvolte jednu z aktivit 1–8.
3. Sledujte zdraví, hlad, žízeň, energii, dřevo, jídlo a vodu.
4. Po události a spotřebě zásob potvrďte pokračování Enterem.
5. Hra končí po 30 dnech nebo při smrti hráče; výsledkem jsou souhrnné statistiky.
6. Po skončení lze zadáním `a` spustit novou hru.

### Přehled akcí
| Akce | Cena | Účinek |
|---|---|---|
| Hledat jídlo | 15 energie | 1–3 jídla |
| Hledat vodu | 10 energie | 1–3 vody |
| Sbírat dřevo | 15 energie | 1–3 dřeva |
| Postavit přístřešek | 5 dřeva, 20 energie | Chrání proti některým událostem a počasí |
| Odpočívat | – | +25 energie, v přístřešku také +5 zdraví |
| Léčit se | 2 jídla, 1 voda, 10 energie | +25 zdraví, nejvýše 100 |
| Lovit | 25 energie | 60 % šance získat 4 jídla |
| Rozdělat oheň | 3 dřeva, 10 energie | Ochrana proti chladu, spotřeba dalšího dřeva |

## 5. Testování a ukázky

**Testovací scénáře:** Platná nabídka, vstup mimo rozsah a prohra jsou doloženy screenshoty; ostatní scénáře zůstávají k ověření.

| Scénář | Postup | Očekávaný výsledek |
|---|---|---|
| Platná nabídka | Zadat `1` | Spuštění nové hry |
| Nečíselný vstup | Zadat `abc` | Nová výzva bez pádu programu |
| Vstup mimo rozsah | Zadat `99` | Upozornění a nový dotaz |
| Nedostatek energie | Snížit energii a zkusit lov | Výzva k jiné akci, den nepokročí |
| Oheň | Nashromáždit dřevo a zapálit | Odečtení dřeva, oheň chrání |
| Výhra | Přežít všech 30 dní | Vítězná hláška a statistiky |
| Prohra | Nechat zdraví klesnout na 0 | Prohra a statistiky |

### Screenshoty z reálného spuštění

**1. Hlavní nabídka**

![Hlavní nabídka](https://raw.githubusercontent.com/tobiasrojik/SurvivalSimulator/main/01-menu.png)

**2. První herní den – stav hráče, inventář a osm aktivit**

![Herní den](https://raw.githubusercontent.com/tobiasrojik/SurvivalSimulator/main/02-herni-den.png)

**3. Počasí a náhodná událost**

![Náhodná událost](https://raw.githubusercontent.com/tobiasrojik/SurvivalSimulator/main/03-nahodna-udalost.png)

**4. Ošetření neplatného vstupu – číslo 99 mimo rozsah 1–8**

![Chybný vstup](https://raw.githubusercontent.com/tobiasrojik/SurvivalSimulator/main/04-chybny-vstup.png)

**5. Konec hry – prohra po 18 dnech a závěrečné statistiky**

![Konec hry](https://raw.githubusercontent.com/tobiasrojik/SurvivalSimulator/main/05-konec-hry.png)

Screenshoty dokládají skutečné spuštění aktualizované hry, běžný průběh, zachycení vstupu mimo rozsah a ukončení hry při nulovém zdraví. Ostatní testovací scénáře nejsou těmito snímky ověřeny.


## 6. Závěr
Projekt ukazuje práci s C# větvením, cykly, poli, generátorem náhodných čísel, validací vstupů, metodami a konzolovým rozhraním. Etapy jsou zaznamenány historií commitů repozitáře.

## Finální vyvážení (etapa 3)
- Volba 8: léčení obnoví až 25 zdraví za 2 jídla, 1 vodu a 10 energie, pouze pokud zdraví není plné.
- Odpočinek v přístřešku obnoví navíc až 5 zdraví.
- Náhodná událost nastává s pravděpodobností 50 %, počasí každý den.
- Aktuální den se vypisuje také u volby činnosti; konečný výsledek a počet dokončených dní jsou i pod statistikami.
- Test léčení: při sníženém zdraví a dostatku zásob zvolit 8 a ověřit obnovu zdraví a odečtení zásob. Následné počasí a spotřeba zásob mohou stav dále změnit.
