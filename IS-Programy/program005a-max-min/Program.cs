string again = "a";

// Řídící ciklus programu
// ToLower() převede vstup na malá písmena, takže program nerozlišuje a nebo A spustí se při obojím 
// jakýkoli jiný vstup program ukončí
while(again.ToLower() == "a")
{
    Console.Clear();
        Console.WriteLine("***********************************");
        Console.WriteLine("*****Generátor Max, Min hodiny*****");
        Console.WriteLine("***********************************");
        Console.WriteLine("************Petr Pivoňka***********");
        Console.WriteLine("***********************************");
    
    // načtení počet náhorných čísel (větší než nula)
        Console.Write("Zadejte počet generevaných čísel (přirozené číslo): ");
        int n;
        while(!int.TryParse(Console.ReadLine(), out n) || n <= 0)   {
            Console.Write("Nezadali jste přirozené číslo. Zadejte číslo znovu: ");
        
    }
    // načtení dolní meze
        Console.Write("Zadejte dolní mez generátoru (celé číslo): ");
        int lowerbound;
        while(!int.TryParse(Console.ReadLine(), out lowerbound))   {
            Console.Write("Nezadali jsme celé číslo. Zadejte druhé číslo znovu: ");
            
    }
     // načtení horní meze
        Console.Write("Zadejte horní mez generátoru (celé číslo větší nebo rovno hodnotě dolní meze): ");
        int upperbound;
        while(!int.TryParse(Console.ReadLine(), out upperbound)|| upperbound < lowerbound)   {
            Console.Write("Nezadali jsme celé číslo. Zadejte druhé číslo znovu: ");
    }
        Console.WriteLine();
        Console.WriteLine("=======================");
        Console.WriteLine($"počet generovaných čísel: {n}");
        Console.WriteLine($"Dolní mez: {lowerbound}");
        Console.WriteLine($"Horní mez: {upperbound}");
        Console.WriteLine("=======================");
        Console.WriteLine(); 
    // zde bude konkréntní algoritmus

    // Deklarce a alokace pole v paměri
    int[] myRanNumbs = new int[n];   

    // inicializace generátoru náhodných čísel
    Random myRanNumb = new Random();
    //Random myRanNumb = new Random(50);

   

    // Generování náhorných čísel a uložení do pole
    Console.WriteLine("Vygenerovaná pseudonáhorná čísla:");
    for (int i = 0; i < myRanNumbs.Length; i++)
    {
        myRanNumbs[i] = myRanNumb.Next(lowerbound, upperbound + 1);
        Console.Write($"{myRanNumbs[i]}; ");

        
    }
    int max = myRanNumbs[0];
    int min = myRanNumbs[0];
    //int maxposition = 0;
    //int minposition = 0;

    for (int i = 1; i < n; i++)
    {
         if (myRanNumbs[i] > max)
        {
            max = myRanNumbs[i];
            //maxposition = i;
        }
        if (myRanNumbs[i] < min)
        {
            min = myRanNumbs[i];
            //minposition = i;
        }

    }
    int maxnum = 0;
    int minnum = 0;
    for (int i = 0; i < n; i++)
    {
        if (myRanNumbs[i] == myRanNumbs.Max())
        {
            maxnum++;
        }
        if (myRanNumbs[i] == myRanNumbs.Min())
        {
            minnum++;

        }
    }
    Console.WriteLine();
    Console.WriteLine("=======================");
    Console.WriteLine($"Maximum z generátoru: {max}, a je jich {maxnum}");
    Console.WriteLine($"Minimum z generátoru: {min}, a je jich {minnum}");
    Console.Write("Pozice maxima: ");
    for (int i = 0; i < n; i++)
    {
        if (myRanNumbs[i] == myRanNumbs.Max())
        {
            Console.Write($"{i}; ");
        }
    }
    Console.WriteLine();
    Console.Write("Pozice minim: ");
    for (int i = 0; i < n; i++)
    {
        if (myRanNumbs[i] == myRanNumbs.Min())
        {
            Console.Write($"{i}; ");
        }
    }
    Console.WriteLine();
    Console.WriteLine("=======================");
    Console.WriteLine();

    //vykreslení obrazce přesípacích hodin
     if (max >= 3)
    {
        // vnějěí cyklus řídí vykreslování jednstlivých řádků
        for (int i = 0; i < max ; i++)
        {
            int spaces = 0; // proměná pro počet mezer v aktuálním řádku
            int stars = 0; // proměná pro počet hvězd v aktuálním řádku
            if (i < max / 2) // horní polovina přesípacích hodin
            {
                spaces = i; // mezery jsou přímo úměrnné i
                stars = max - (2 * i);  // Hvězdy ubívají při každém řádku o 2
                
            }
            else // dolní polovina
            {
                spaces = max - i - 1;
                stars = max - (2 * spaces);
            }
            // samostatné vykreslení aktualního řádku
            // první jsou mezery
            for (int sp = 0; sp < spaces; sp++)
            {
                Console.Write(" ");
            }
            // hned poté jsou hvezdy
            for (int st = 0; st < stars; st++)
            {
                Console.Write("*");
            }
            Console.WriteLine();
        }   
    }
    else
    {
        Console.WriteLine("Maximun je menší jak 3 => obrazec se nevykreslí");
    }
        //Dotaz směrem k uživateli na opakovaní
        Console.WriteLine();
        Console.Write("Pro opakovaní programu stiskněte klavesu A. Poté potvrďte klavesou Enter: ");
        again = Console.ReadLine() ?? "";
        
}