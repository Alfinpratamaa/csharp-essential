namespace CSharpEssential.Src;

/// <summary>
/// Demonstrasi penggunaan for, while, dan foreach
/// </summary>
public static class Loop
{
    public static void Run()
    {
        Console.WriteLine("\n=== LOOP STATEMENTS ===");
        
        // For Loop
        Console.WriteLine("\n1. For Loop - Hitung 1 sampai 5:");
        for (int i = 1; i <= 5; i++)
        {
            Console.WriteLine($"   Iterasi ke-{i}");
        }
        
        // While Loop
        Console.WriteLine("\n2. While Loop - Countdown dari 5:");
        int count = 5;
        while (count > 0)
        {
            Console.WriteLine($"   {count}...");
            count--;
        }
        Console.WriteLine("   Selesai!");
        
        // Do-While Loop
        Console.WriteLine("\n3. Do-While Loop:");
        int num = 1;
        do
        {
            Console.WriteLine($"   Angka: {num}");
            num++;
        } while (num <= 3);
        
        // Foreach Loop
        Console.WriteLine("\n4. Foreach Loop - Iterasi array:");
        string[] buah = { "Apel", "Mangga", "Jeruk", "Pisang" };
        foreach (string item in buah)
        {
            Console.WriteLine($"   - {item}");
        }
        
        // Nested Loop
        Console.WriteLine("\n5. Nested Loop - Pattern:");
        for (int i = 1; i <= 3; i++)
        {
            Console.Write("   ");
            for (int j = 1; j <= i; j++)
            {
                Console.Write("* ");
            }
            Console.WriteLine();
        }
        
        // Break dan Continue
        Console.WriteLine("\n6. Break dan Continue:");
        for (int i = 1; i <= 10; i++)
        {
            if (i == 5)
            {
                Console.WriteLine("   [Skip 5 dengan continue]");
                continue;
            }
            if (i == 8)
            {
                Console.WriteLine("   [Stop di 8 dengan break]");
                break;
            }
            Console.WriteLine($"   Angka: {i}");
        }
    }
}
