namespace CSharpEssential.Src;

/// <summary>
/// Demonstrasi penggunaan if, else, dan switch-case
/// </summary>
public static class Conditional
{
    public static void Run()
    {
        Console.WriteLine("\n=== CONDITIONAL STATEMENTS ===");
        
        // If-Else
        Console.WriteLine("\n1. If-Else Statement:");
        int nilai = 85;
        
        if (nilai >= 90)
        {
            Console.WriteLine($"Nilai {nilai}: Grade A - Excellent!");
        }
        else if (nilai >= 80)
        {
            Console.WriteLine($"Nilai {nilai}: Grade B - Good!");
        }
        else if (nilai >= 70)
        {
            Console.WriteLine($"Nilai {nilai}: Grade C - Average");
        }
        else
        {
            Console.WriteLine($"Nilai {nilai}: Grade D - Need Improvement");
        }
        
        // Ternary Operator
        Console.WriteLine("\n2. Ternary Operator:");
        int umur = 20;
        string status = umur >= 17 ? "Dewasa" : "Anak-anak";
        Console.WriteLine($"Umur {umur}: {status}");
        
        // Switch-Case
        Console.WriteLine("\n3. Switch-Case Statement:");
        string hari = "Senin";
        
        switch (hari)
        {
            case "Senin":
                Console.WriteLine($"{hari}: Semangat awal minggu!");
                break;
            case "Rabu":
                Console.WriteLine($"{hari}: Pertengahan minggu");
                break;
            case "Jumat":
                Console.WriteLine($"{hari}: Weekend is coming!");
                break;
            case "Sabtu":
            case "Minggu":
                Console.WriteLine($"{hari}: Hari libur!");
                break;
            default:
                Console.WriteLine($"{hari}: Hari biasa");
                break;
        }
        
        // Switch Expression (C# 8.0+)
        Console.WriteLine("\n4. Switch Expression:");
        int bulan = 12;
        string musim = bulan switch
        {
            12 or 1 or 2 => "Musim Hujan",
            3 or 4 or 5 => "Peralihan ke Kemarau",
            6 or 7 or 8 => "Musim Kemarau",
            9 or 10 or 11 => "Peralihan ke Hujan",
            _ => "Bulan tidak valid"
        };
        Console.WriteLine($"Bulan {bulan}: {musim}");
    }
}
