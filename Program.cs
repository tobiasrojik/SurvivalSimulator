// Survival Simulator - 30 dni na preziti
// Etapa 1: zakladni verze podle puvodniho studentskeho projektu.

string again = "a";
while (again.ToLower() == "a")
{
    Console.Clear();
    Console.ForegroundColor = ConsoleColor.Green;
    Console.WriteLine("************************************************");
    Console.WriteLine("************ SURVIVAL SIMULATOR ****************");
    Console.WriteLine("*************** 30 DNI NA PREZITI **************");
    Console.WriteLine("************************************************");
    Console.ResetColor();
    Console.WriteLine("Tvym ukolem je prezit 30 dni v divocine.");
    Console.WriteLine("1. Nova hra\n2. Pravidla\n3. Konec");
    Console.Write("Vyber moznost: ");
    int menu = NactiVolbu(1, 3);

    if (menu == 2)
    {
        Console.WriteLine("Kazdy den zvol jednu cinnost. Hlidej hlad, zizen, energii a zdravi.");
        Console.WriteLine("Stiskni Enter pro navrat.");
        Console.ReadLine();
    }
    else if (menu == 3)
    {
        again = "k";
    }
    else
    {
        int den = 1, zdravi = 100, hlad = 20, zizen = 20, energie = 80;
        int drevo = 2, jidlo = 3, voda = 3;
        bool pristres = false;
        bool ohen = false; // Ohen chrani pred zimou, ale spotrebovava drevo
        // Poradi: jidlo, voda, drevo, pristres, odpocinek
        int[] statistiky = new int[8];
        string[] pocasi = { "Slunecno", "Dest", "Vitr", "Mraz" };
        string[,] udalosti = new string[5, 2]
        {
            { "Opusteny batoh", "Nasel jsi 2 jidla." },
            { "Lehke zraneni", "Ztracis 10 zdravi." },
            { "Slunecny den", "Ziskavas 10 energie." },
            { "Dest", "Ziskavas 2 vody." },
            { "Studena noc", "Bez pristresku ztracis 10 zdravi." }
        };
        Random nahoda = new Random();

        while (den <= 30 && zdravi > 0)
        {
            Console.Clear();
            VypisStav(den, zdravi, hlad, zizen, energie, drevo, jidlo, voda, pristres);
            Console.WriteLine("Ohen: " + (ohen ? "Hori" : "Nehori"));
            Console.WriteLine("1. Hledat jidlo\n2. Hledat vodu\n3. Sbirat drevo");
            Console.WriteLine("4. Postavit pristres\n5. Odpocivat");
            Console.WriteLine("6. Lovit zvirata\n7. Rozdelat ohen");
            Console.WriteLine("8. Lecit se");
            Console.WriteLine($"DEN {den} / 30");
            Console.Write("Vyber cinnost: ");
            int cinnost = NactiVolbu(1, 8);
            bool platnaAkce = true;
            if (cinnost == 1)
            {
                if (energie >= 15)
                {
                    int zisk = nahoda.Next(1, 4);
                    jidlo += zisk;
                    energie -= 15;
                    statistiky[0]++;
                    Console.WriteLine("Nasel jsi " + zisk + " jidla.");
                }
                else { Console.WriteLine("Nemas dost energie."); platnaAkce = false; }
            }
            else if (cinnost == 2)
            {
                if (energie >= 10)
                {
                    int zisk = nahoda.Next(1, 4);
                    voda += zisk;
                    energie -= 10;
                    statistiky[1]++;
                    Console.WriteLine("Nasel jsi " + zisk + " vody.");
                }
                else { Console.WriteLine("Nemas dost energie."); platnaAkce = false; }
            }
            else if (cinnost == 3)
            {
                if (energie >= 15)
                {
                    int zisk = nahoda.Next(1, 4);
                    drevo += zisk;
                    energie -= 15;
                    statistiky[2]++;
                    Console.WriteLine("Nasel jsi " + zisk + " dreva.");
                }
                else { Console.WriteLine("Nemas dost energie."); platnaAkce = false; }
            }
            else if (cinnost == 4)
            {
                if (pristres) { Console.WriteLine("Pristres uz mas."); platnaAkce = false; }
                else if (drevo >= 5 && energie >= 20)
                {
                    drevo -= 5;
                    energie -= 20;
                    pristres = true;
                    statistiky[3]++;
                    Console.WriteLine("Postavil jsi pristres.");
                }
                else { Console.WriteLine("Potrebujes 5 dreva a 20 energie."); platnaAkce = false; }
            }
            else if (cinnost == 5)
            {
                energie = Math.Min(100, energie + 25);
                statistiky[4]++;
                if (pristres) zdravi = Math.Min(100, zdravi + 5);
                Console.WriteLine("Odpocinul sis.");
            }
            else if (cinnost == 6)
            {
                if (energie < 25)
                {
                    Console.WriteLine("Na lov potrebujes 25 energie.");
                    platnaAkce = false;
                }
                else
                {
                    energie -= 25;
                    statistiky[5]++;
                    if (nahoda.Next(0, 100) < 60)
                    {
                        jidlo += 4;
                        Console.WriteLine("Uspesny lov! Ziskal jsi 4 jidla.");
                    }
                    else Console.WriteLine("Lov se nepovedl. Spotreboval jsi energii.");
                }
            }
            else if (cinnost == 7)
            {
                if (ohen)
                {
                    Console.WriteLine("Ohen uz hori.");
                    platnaAkce = false;
                }
                else if (drevo < 3 || energie < 10)
                {
                    Console.WriteLine("Na ohen potrebujes 3 dreva a 10 energie.");
                    platnaAkce = false;
                }
                else
                {
                    drevo -= 3;
                    energie -= 10;
                    ohen = true;
                    statistiky[6]++;
                    Console.WriteLine("Rozdelal jsi ohen.");
                }
            }

            else if (cinnost == 8)
            {
                if (jidlo < 2 || voda < 1 || energie < 10 || zdravi == 100)
                {
                    Console.WriteLine("Leceni vyzaduje 2 jidla, 1 vodu, 10 energie a chybejici zdravi.");
                    platnaAkce = false;
                }
                else
                {
                    jidlo -= 2;
                    voda--;
                    energie -= 10;
                    zdravi = Math.Min(100, zdravi + 25);
                    statistiky[7]++;
                    Console.WriteLine("Vylecil ses.");
                }
            }

            // Neplatna cinnost den nespotrebuje.
            if (!platnaAkce)
            {
                Console.WriteLine("Stiskni Enter a zvol jinou cinnost.");
                Console.ReadLine();
                continue;
            }

            // Etapa 2: pocasi se meni kazdy den.
            int indexPocasi = nahoda.Next(0, pocasi.Length);
            Console.WriteLine("POCASI: " + pocasi[indexPocasi]);
            if (indexPocasi == 1) // Dest
            {
                zizen = Math.Max(0, zizen - 10);
                if (!pristres) energie = Math.Max(0, energie - 5);
            }
            else if (indexPocasi == 2 && !pristres) // Vitr
            {
                energie = Math.Max(0, energie - 10);
                Console.WriteLine("Silny vitr te unavil.");
            }
            else if (indexPocasi == 3 && !pristres && !ohen) // Mraz
            {
                zdravi -= 12;
                Console.WriteLine("Mrzne! Bez ohne a pristresku ztracis 12 zdravi.");
            }

            if (nahoda.Next(0, 100) < 50)
            {
            int cislo = nahoda.Next(0, 5);
            Console.ForegroundColor = ConsoleColor.Yellow;
            Console.WriteLine("NAHODNA UDALOST: " + udalosti[cislo, 0]);
            Console.ResetColor();
            Console.WriteLine(udalosti[cislo, 1]);
            if (cislo == 0) jidlo += 2;
            if (cislo == 1) zdravi -= 10;
            if (cislo == 2) energie = Math.Min(100, energie + 10);
            if (cislo == 3) voda += 2;
            if (cislo == 4 && !pristres && !ohen) zdravi -= 10;

            }
            else Console.WriteLine("Dnes bez nahodne udalosti.");

            // Ohen v noci potrebuje palivo, jinak zhasne.
            if (ohen)
            {
                if (drevo > 0) { drevo--; Console.WriteLine("Ohen spotreboval 1 drevo."); }
                else { ohen = false; Console.WriteLine("Ohen zhasl - doslo drevo."); }
            }

            hlad += 15;
            zizen += 20;
            if (jidlo > 0) { jidlo--; hlad -= 30; }
            else hlad += 10;
            if (voda > 0) { voda--; zizen -= 35; }
            else zizen += 10;
            if (hlad >= 70) { zdravi -= 10; Console.WriteLine("Mas velky hlad!"); }
            if (zizen >= 70) { zdravi -= 15; Console.WriteLine("Mas velkou zizen!"); }

            hlad = Math.Clamp(hlad, 0, 100);
            zizen = Math.Clamp(zizen, 0, 100);
            energie = Math.Clamp(energie, 0, 100);
            zdravi = Math.Clamp(zdravi, 0, 100);
            Console.WriteLine("Konec dne. Enter pro pokracovani.");
            Console.ReadLine();
            den++;
        }

        Console.Clear();
        Console.ForegroundColor = zdravi > 0 ? ConsoleColor.Green : ConsoleColor.Red;
        Console.WriteLine(zdravi > 0 ? "PREZIL JSI 30 DNI!" : "KONEC HRY - NEPREZIL JSI.");
        Console.ResetColor();
        Console.WriteLine("KONECNE STATISTIKY");
        Console.WriteLine($"Zdravi: {zdravi}; Hlad: {hlad}; Zizen: {zizen}; Energie: {energie}");
        Console.WriteLine($"Drevo: {drevo}; Jidlo: {jidlo}; Voda: {voda}");
        Console.WriteLine("Pristres: " + (pristres ? "Ano" : "Ne") + "; Ohen: " + (ohen ? "Hori" : "Nehori"));
        string[] nazvy = { "Jidlo", "Voda", "Drevo", "Pristres", "Odpocinek", "Lov", "Ohen", "Leceni" };
        for (int i = 0; i < statistiky.Length; i++)
            Console.WriteLine($"{nazvy[i]}: {statistiky[i]}");
        Console.WriteLine($"Dokoncene dny: {den - 1}/30");
        Console.ForegroundColor = zdravi > 0 ? ConsoleColor.Green : ConsoleColor.Red;
        Console.WriteLine(zdravi > 0 ? "VITEZSTVI - PREZIL JSI 30 DNI!" : "PROHRA - NEPREZIL JSI.");
        Console.ResetColor();
        Console.Write("Pro novou hru zadej a: ");
        again = Console.ReadLine() ?? "";
    }
}
Console.WriteLine("Program byl ukoncen.");

int NactiVolbu(int minimum, int maximum)
{
    int volba;
    while (!int.TryParse(Console.ReadLine(), out volba) || volba < minimum || volba > maximum)
        Console.Write($"Neplatna volba. Zadej cislo od {minimum} do {maximum}: ");
    return volba;
}

void VypisStav(int den, int zdravi, int hlad, int zizen, int energie,
               int drevo, int jidlo, int voda, bool pristres)
{
    Console.WriteLine($"************** DEN {den} / 30 **************");
    Console.ForegroundColor = zdravi <= 30 ? ConsoleColor.Red : ConsoleColor.Green;
    Console.WriteLine($"Zdravi: {zdravi}/100");
    Console.ResetColor();
    Console.WriteLine($"Hlad: {hlad}/100; Zizen: {zizen}/100; Energie: {energie}/100");
    Console.WriteLine($"INVENTAR - Drevo: {drevo}; Jidlo: {jidlo}; Voda: {voda}");
    Console.WriteLine("Pristres: " + (pristres ? "Ano" : "Ne"));
}
