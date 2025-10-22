namespace CSharpEssential.Src;

/// <summary>
/// Demonstrasi penggunaan tipe data dan variabel di C#
/// </summary>
public static class Variables
{
    public static void Run()
    {
        Console.WriteLine("\n=== VARIABLES & DATA TYPES ===");
        
        // Tipe data numerik
        int umur = 25;
        double tinggi = 175.5;
        decimal gaji = 5000000.50m;
        
        // Tipe data string dan char
        string nama = "Alfin";
        char inisial = 'A';
        
        // Tipe data boolean
        bool isActive = true;
        
        // Var - type inference
        var kota = "Jakarta";
        
        // Konstanta
        const double PI = 3.14159;
        
        // Output
        Console.WriteLine($"Nama: {nama}");
        Console.WriteLine($"Inisial: {inisial}");
        Console.WriteLine($"Umur: {umur} tahun");
        Console.WriteLine($"Tinggi: {tinggi} cm");
        Console.WriteLine($"Gaji: Rp {gaji:N2}");
        Console.WriteLine($"Status: {(isActive ? "Aktif" : "Tidak Aktif")}");
        Console.WriteLine($"Kota: {kota}");
        Console.WriteLine($"Nilai PI: {PI}");
        
        // Operasi matematika
        int a = 10, b = 3;
        Console.WriteLine($"\nOperasi Matematika:");
        Console.WriteLine($"{a} + {b} = {a + b}");
        Console.WriteLine($"{a} - {b} = {a - b}");
        Console.WriteLine($"{a} * {b} = {a * b}");
        Console.WriteLine($"{a} / {b} = {a / b}");
        Console.WriteLine($"{a} % {b} = {a % b}");
    }
}
