string again = "a";

// Řídící ciklus programu
// ToLower() převede vstup na malá písmena, takže program nerozlišuje a nebo A spustí se při obojím 
// jakýkoli jiný vstup program ukončí
while(again.ToLower() == "a")
{
    Console.Clear();
        Console.WriteLine("***********************************");
        Console.WriteLine("**Generátor pseudonáhorných čísel**");
        Console.WriteLine("**převádění z desitkové do binárn**");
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
    int maxposition = 0;
    int minposition = 0;

    for (int i = 1; i < n; i++)
    {
         if (myRanNumbs[i] > max)
        {
            max = myRanNumbs[i];
            maxposition = i;
        }
        if (myRanNumbs[i] < min)
        {
            min = myRanNumbs[i];
            minposition = i;
        }

    }
    Console.WriteLine();
    Console.WriteLine("=======================");
    Console.WriteLine($"Maximum z generátoru: {max}");
    Console.WriteLine($"Pozice Maxima z generátoru: {maxposition}");
    Console.WriteLine($"Minimum z generátoru: {min}");
    Console.WriteLine($"Pozice minima z generátoru: {minposition}");
    Console.WriteLine("=======================");

    // převod maximálního čísla do binární soustavy

    //ošetření speciálních případů
    if(max ==0)
    {
        Console.WriteLine($"Maximální číslo ({max}) v binární soustavě");
        Console.WriteLine("Binární zápis maxima je 0");
    }
    else if (max < 0)
    {
        Console.WriteLine("Maximum je záporné nebudu to řešit");
    }
    else
    {
    // počítadlo, kolik bitů jsme získali
    int count = 0;
    //pracovní proměná aby se nepřepsala původní max
    int tempmax = max;
    // Pole pro uložení jednitlivých zbytků (datový typ int má max 32 bitů, velikost 32 tedy vždy postačí)
    int[] remainders = new int[32];
    while(tempmax > 0)
    {
        // zbytek po dělení bude vždy 0 nebo 1
        remainders[count] = tempmax%2;

        //Zbytek po dělení 2 (posun na další řád)
        tempmax = tempmax/2;

        count++;
    }
    Console.WriteLine("=======================");
    Console.WriteLine($"Maximální číslo ({max}) v binární soustavě");
    //výpis zbytku v opačném pořadí
    for(int i = count - 1; i >= 0; i--)
    {
        Console.Write($"{remainders[i]} ");
    }
    Console.WriteLine();
    Console.WriteLine("=======================");
}
        //Dotaz směrem k uživateli na opakovaní
        Console.WriteLine();
        Console.Write("Pro opakovaní programu stiskněte klavesu A. Poté potvrďte klavesou Enter: ");
        again = Console.ReadLine() ?? "";

      
        
}