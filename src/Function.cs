namespace CSharpEssential.Src;

/// <summary>
/// Demonstrasi penggunaan function/method dengan parameter dan return value
/// </summary>
public static class Function
{
    public static void Run()
    {
        Console.WriteLine("\n=== FUNCTIONS / METHODS ===");
        
        // Function tanpa parameter dan return value
        Console.WriteLine("\n1. Function tanpa parameter:");
        Greeting();
        
        // Function dengan parameter
        Console.WriteLine("\n2. Function dengan parameter:");
        GreetingWithName("Alfin");
        
        // Function dengan return value
        Console.WriteLine("\n3. Function dengan return value:");
        int hasil = Tambah(10, 5);
        Console.WriteLine($"   10 + 5 = {hasil}");
        
        // Function dengan multiple parameters
        Console.WriteLine("\n4. Function dengan multiple parameters:");
        DisplayInfo("Alfin", 25, "Jakarta");
        
        // Function dengan default parameter
        Console.WriteLine("\n5. Function dengan default parameter:");
        PrintMessage("Hello");
        PrintMessage("Hello", 3);
        
        // Function dengan out parameter
        Console.WriteLine("\n6. Function dengan out parameter:");
        int quotient, remainder;
        Divide(17, 5, out quotient, out remainder);
        Console.WriteLine($"   17 / 5 = {quotient} sisa {remainder}");
        
        // Function dengan ref parameter
        Console.WriteLine("\n7. Function dengan ref parameter:");
        int number = 10;
        Console.WriteLine($"   Sebelum: {number}");
        DoubleValue(ref number);
        Console.WriteLine($"   Sesudah: {number}");
        
        // Expression-bodied function
        Console.WriteLine("\n8. Expression-bodied function:");
        int luas = HitungLuasPersegi(5);
        Console.WriteLine($"   Luas persegi (sisi 5): {luas}");
    }
    
    // Function tanpa parameter dan return value
    private static void Greeting()
    {
        Console.WriteLine("   Selamat datang di C# Essential!");
    }
    
    // Function dengan parameter
    private static void GreetingWithName(string nama)
    {
        Console.WriteLine($"   Halo, {nama}!");
    }
    
    // Function dengan return value
    private static int Tambah(int a, int b)
    {
        return a + b;
    }
    
    // Function dengan multiple parameters
    private static void DisplayInfo(string nama, int umur, string kota)
    {
        Console.WriteLine($"   Nama: {nama}, Umur: {umur}, Kota: {kota}");
    }
    
    // Function dengan default parameter
    private static void PrintMessage(string message, int count = 1)
    {
        for (int i = 0; i < count; i++)
        {
            Console.WriteLine($"   {message}");
        }
    }
    
    // Function dengan out parameter
    private static void Divide(int dividend, int divisor, out int quotient, out int remainder)
    {
        quotient = dividend / divisor;
        remainder = dividend % divisor;
    }
    
    // Function dengan ref parameter
    private static void DoubleValue(ref int value)
    {
        value *= 2;
    }
    
    // Expression-bodied function
    private static int HitungLuasPersegi(int sisi) => sisi * sisi;
}
