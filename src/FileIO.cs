namespace CSharpEssential.Src;

/// <summary>
/// Demonstrasi operasi baca tulis file
/// </summary>
public static class FileIO
{
    private static readonly string BaseDirectory = Path.Combine(Directory.GetCurrentDirectory(), "temp_files");
    
    public static void Run()
    {
        Console.WriteLine("\n=== FILE INPUT/OUTPUT ===");
        
        // Pastikan folder temp ada
        EnsureTempDirectory();
        
        // Write text to file
        Console.WriteLine("\n1. Menulis text ke file:");
        string textFile = Path.Combine(BaseDirectory, "example.txt");
        WriteTextToFile(textFile, "Hello, C# File IO!\nIni adalah baris kedua.\nBaris ketiga.");
        Console.WriteLine($"   File ditulis: {textFile}");
        
        // Read text from file
        Console.WriteLine("\n2. Membaca text dari file:");
        string content = ReadTextFromFile(textFile);
        Console.WriteLine($"   Isi file:\n{content}");
        
        // Append to file
        Console.WriteLine("\n3. Menambahkan text ke file:");
        AppendToFile(textFile, "\nBaris tambahan dari append.");
        content = ReadTextFromFile(textFile);
        Console.WriteLine($"   Isi file setelah append:\n{content}");
        
        // Read line by line
        Console.WriteLine("\n4. Membaca file baris per baris:");
        ReadFileLineByLine(textFile);
        
        // Write and read array
        Console.WriteLine("\n5. Menulis dan membaca array:");
        string arrayFile = Path.Combine(BaseDirectory, "data.txt");
        string[] dataArray = { "Apel", "Mangga", "Jeruk", "Pisang", "Anggur" };
        WriteArrayToFile(arrayFile, dataArray);
        Console.WriteLine($"   Array ditulis ke: {arrayFile}");
        
        string[] readArray = ReadArrayFromFile(arrayFile);
        Console.WriteLine("   Array yang dibaca:");
        foreach (string item in readArray)
        {
            Console.WriteLine($"   - {item}");
        }
        
        // File operations
        Console.WriteLine("\n6. Operasi file:");
        string sourceFile = Path.Combine(BaseDirectory, "source.txt");
        string destFile = Path.Combine(BaseDirectory, "destination.txt");
        
        File.WriteAllText(sourceFile, "File untuk dicopy");
        Console.WriteLine($"   File dibuat: {sourceFile}");
        
        if (File.Exists(sourceFile))
        {
            File.Copy(sourceFile, destFile, true);
            Console.WriteLine($"   File dicopy ke: {destFile}");
        }
        
        // Directory operations
        Console.WriteLine("\n7. Operasi directory:");
        string subDir = Path.Combine(BaseDirectory, "subdirectory");
        if (!Directory.Exists(subDir))
        {
            Directory.CreateDirectory(subDir);
            Console.WriteLine($"   Directory dibuat: {subDir}");
        }
        
        string[] files = Directory.GetFiles(BaseDirectory);
        Console.WriteLine($"   Jumlah file di {BaseDirectory}: {files.Length}");
        Console.WriteLine("   Daftar file:");
        foreach (string file in files)
        {
            Console.WriteLine($"   - {Path.GetFileName(file)}");
        }
        
        // File info
        Console.WriteLine("\n8. Informasi file:");
        FileInfo fileInfo = new FileInfo(textFile);
        Console.WriteLine($"   Nama: {fileInfo.Name}");
        Console.WriteLine($"   Ukuran: {fileInfo.Length} bytes");
        Console.WriteLine($"   Dibuat: {fileInfo.CreationTime}");
        Console.WriteLine($"   Terakhir diubah: {fileInfo.LastWriteTime}");
        
        // Cleanup
        Console.WriteLine("\n9. Membersihkan file temporary:");
        CleanupTempFiles();
        Console.WriteLine("   File temporary dihapus");
    }
    
    private static void EnsureTempDirectory()
    {
        if (!Directory.Exists(BaseDirectory))
        {
            Directory.CreateDirectory(BaseDirectory);
        }
    }
    
    private static void WriteTextToFile(string filePath, string content)
    {
        try
        {
            File.WriteAllText(filePath, content);
        }
        catch (Exception ex)
        {
            Console.WriteLine($"   Error menulis file: {ex.Message}");
        }
    }
    
    private static string ReadTextFromFile(string filePath)
    {
        try
        {
            return File.ReadAllText(filePath);
        }
        catch (Exception ex)
        {
            Console.WriteLine($"   Error membaca file: {ex.Message}");
            return string.Empty;
        }
    }
    
    private static void AppendToFile(string filePath, string content)
    {
        try
        {
            File.AppendAllText(filePath, content);
        }
        catch (Exception ex)
        {
            Console.WriteLine($"   Error append file: {ex.Message}");
        }
    }
    
    private static void ReadFileLineByLine(string filePath)
    {
        try
        {
            string[] lines = File.ReadAllLines(filePath);
            for (int i = 0; i < lines.Length; i++)
            {
                Console.WriteLine($"   Line {i + 1}: {lines[i]}");
            }
        }
        catch (Exception ex)
        {
            Console.WriteLine($"   Error membaca file: {ex.Message}");
        }
    }
    
    private static void WriteArrayToFile(string filePath, string[] data)
    {
        try
        {
            File.WriteAllLines(filePath, data);
        }
        catch (Exception ex)
        {
            Console.WriteLine($"   Error menulis array: {ex.Message}");
        }
    }
    
    private static string[] ReadArrayFromFile(string filePath)
    {
        try
        {
            return File.ReadAllLines(filePath);
        }
        catch (Exception ex)
        {
            Console.WriteLine($"   Error membaca array: {ex.Message}");
            return Array.Empty<string>();
        }
    }
    
    private static void CleanupTempFiles()
    {
        try
        {
            if (Directory.Exists(BaseDirectory))
            {
                Directory.Delete(BaseDirectory, true);
            }
        }
        catch (Exception ex)
        {
            Console.WriteLine($"   Error cleanup: {ex.Message}");
        }
    }
}
