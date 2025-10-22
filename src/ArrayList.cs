namespace CSharpEssential.Src;

/// <summary>
/// Demonstrasi penggunaan Array dan List<T>
/// </summary>
public static class ArrayList
{
    public static void Run()
    {
        Console.WriteLine("\n=== ARRAY & LIST ===");
        
        // Array - Fixed size
        Console.WriteLine("\n1. Array (fixed size):");
        int[] numbers = { 10, 20, 30, 40, 50 };
        Console.WriteLine($"   Panjang array: {numbers.Length}");
        Console.WriteLine($"   Elemen pertama: {numbers[0]}");
        Console.WriteLine($"   Elemen terakhir: {numbers[numbers.Length - 1]}");
        
        Console.WriteLine("   Semua elemen:");
        for (int i = 0; i < numbers.Length; i++)
        {
            Console.WriteLine($"   Index[{i}] = {numbers[i]}");
        }
        
        // String Array
        Console.WriteLine("\n2. String Array:");
        string[] fruits = new string[3];
        fruits[0] = "Apel";
        fruits[1] = "Mangga";
        fruits[2] = "Jeruk";
        
        foreach (string fruit in fruits)
        {
            Console.WriteLine($"   - {fruit}");
        }
        
        // Multi-dimensional Array
        Console.WriteLine("\n3. Multi-dimensional Array:");
        int[,] matrix = {
            { 1, 2, 3 },
            { 4, 5, 6 }
        };
        
        Console.WriteLine($"   Dimensi: {matrix.GetLength(0)} x {matrix.GetLength(1)}");
        for (int i = 0; i < matrix.GetLength(0); i++)
        {
            Console.Write("   ");
            for (int j = 0; j < matrix.GetLength(1); j++)
            {
                Console.Write($"{matrix[i, j]} ");
            }
            Console.WriteLine();
        }
        
        // List<T> - Dynamic size
        Console.WriteLine("\n4. List<T> (dynamic size):");
        List<string> cities = new List<string>();
        cities.Add("Jakarta");
        cities.Add("Bandung");
        cities.Add("Surabaya");
        
        Console.WriteLine($"   Jumlah kota: {cities.Count}");
        Console.WriteLine("   Daftar kota:");
        foreach (string city in cities)
        {
            Console.WriteLine($"   - {city}");
        }
        
        // List operations
        Console.WriteLine("\n5. List Operations:");
        List<int> scores = new List<int> { 85, 90, 75, 95, 80 };
        
        Console.WriteLine($"   Skor awal: {string.Join(", ", scores)}");
        scores.Add(88); // Tambah elemen
        Console.WriteLine($"   Setelah Add: {string.Join(", ", scores)}");
        
        scores.Remove(75); // Hapus elemen
        Console.WriteLine($"   Setelah Remove 75: {string.Join(", ", scores)}");
        
        scores.Sort(); // Urutkan
        Console.WriteLine($"   Setelah Sort: {string.Join(", ", scores)}");
        
        bool contains = scores.Contains(90);
        Console.WriteLine($"   Apakah ada skor 90? {contains}");
        
        int index = scores.IndexOf(90);
        Console.WriteLine($"   Index skor 90: {index}");
    }
}
