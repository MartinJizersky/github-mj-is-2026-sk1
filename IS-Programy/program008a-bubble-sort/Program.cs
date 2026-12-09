using System.Diagnostics;

string again = "a";

// Řidící cyklus programu
// ToLower() převede vstup na malá písmena, takže program pokračuje při zadání "a" i "A" 
// Jakýkoli jiný vstup program ukončí
while(again.ToLower() == "a"){
    Console.Clear();
    Console.WriteLine("******************************************");
    Console.WriteLine("******* 5azení pole - Bubble sort ********");
    Console.WriteLine("******************************************");
    Console.WriteLine("************* Martin Jizerský ************");
    Console.WriteLine("******************************************");

    // Počet generovaných čísel
    Console.Write("Zadejte počet generovaných čísel (přirozené číslo):  ");
    int n;
    while(!int.TryParse(Console.ReadLine(), out n) || n <= 0){
        Console.Write("Nezadali jste přirozené číslo. Zadejte počet znovu:   ");
    }


    // Načtení dolní meze
    Console.Write("Zadejte dolní mez (celé číslo):  ");
    int lowerBound;
    while(!int.TryParse(Console.ReadLine(), out lowerBound)){
        Console.Write("Nezadali jste celé číslo. Zadejte dolní mez znovu:  ");
    }

    // Načtení horní meze
    Console.Write("Zadejte horní mez (celé číslo větší nebo rovno dolní meze):  ");
    int upperBound;
    while(!int.TryParse(Console.ReadLine(), out upperBound) || upperBound <= lowerBound){
        Console.Write("Nezadali jste celé číslo větší nebo rovno dolní meze. Zadejte horní mez znovu:  ");
    }

    // Rekapitulace zadaných hodnot
    Console.WriteLine();
    Console.WriteLine();
    Console.WriteLine("====================================================");
    Console.WriteLine($"Počet čísel: {n}, Dolní mez: {lowerBound}, Horní mez: {upperBound}");
    Console.WriteLine("====================================================");
    Console.WriteLine();
    Console.WriteLine();


   // Zde budeme pokračovat konkrétním algoritmem

    // Deklarace a alokace pole v paměti
    int[] myRandNumbs = new int[n];

    // Inicializace generátoru náhodných čísel
    Random myRandNumb = new  Random();      // Jiná proměnná
    //Random myRandNumb = new  Random(50);

    // Generování náhodných čísel a jejich uložení do pole
    Console.WriteLine("Vygenerováná pseudonáhodná čísla:  ");
    for (int i = 0; i < myRandNumbs.Length; i++) {
        myRandNumbs[i] = myRandNumb.Next(lowerBound, upperBound+1); 
        Console.Write($"{myRandNumbs[i]}; ");
    }


    // ===================================
    // Seřazení pole pomocí bubble sortu
    // ===================================

    // Proměnné pro analýzu toho algoritmu
    long numberCompare = 0; // Počet porovnání dvou prvků
    long numberChange = 0;  // Počet provedených výměn (prohození prvků)

    // Stopky pro změření reálného času řazení
    // Musíme použít using System.Diagnostics;
    Stopwatch myStopwatch = new Stopwatch();
    myStopwatch.Start();

    // Vnější cyklus: určuje počet průchodů polem (pro n prvků stačí n-1 průchodů)
    for(int i = 0; i < n-1; i++){
        // Vnitřní cyklus: porovnává sousední prvky a "největší/nejmenší" probublává na konec
        // Neprocházíme již seřazené prvky ("- 1")
        numberCompare++;

        for(int j = 0; j < n - 1 - i; j++){
            // Pokud je levý prvek větší/menší než pravý, prohodíme je
            if(myRandNumbs[j] > myRandNumbs[j + 1]){
                // Prohození hodnot pomocí pomocné proměnné (tzv. trojúhelníková výměna)
                int tmp = myRandNumbs[j+1];
                myRandNumbs[j+1] = myRandNumbs[j];
                myRandNumbs[j] = tmp;
                numberChange++;
            }
        }

    }
    myStopwatch.Stop();
    // Výpis seřazeného pole
    Console.WriteLine();
    Console.WriteLine();
    Console.WriteLine("***************************************");
    Console.WriteLine("Seřazená čísla pomocí algoritmu bubble sort:  ");
    for(int i = 0; i < n; i++)
    {
        Console.Write($"{myRandNumbs[i]}; ");
    }
    Console.WriteLine();

    // Výpis výsledků analýzy algoritmu:
    Console.WriteLine($"Počet porovnání: {numberCompare}");
    Console.WriteLine($"Počet prohození: {numberChange}");
    Console.WriteLine($"Čas potřebný na seřazení: {myStopwatch.Elapsed}");
    Console.WriteLine();




    // Dotaz směrem k uživateli na opakování
    Console.WriteLine("");
    Console.Write("Pro opakování programu stiskněte klávesu a. Následně potvrďte klávesou Enter:  ");
    again = Console.ReadLine() ?? "";

}