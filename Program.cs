using CSharpEssential.Src;

namespace CSharpEssential;

/// <summary>
/// Program utama dengan menu interaktif untuk menjalankan berbagai contoh C# Essential
/// </summary>
class Program
{
    static void Main(string[] args)
    {
        Console.Clear();
        Console.WriteLine("╔════════════════════════════════════════════════════════════╗");
        Console.WriteLine("║          SELAMAT DATANG DI C# ESSENTIAL                    ║");
        Console.WriteLine("║          Pembelajaran Dasar Pemrograman C#                 ║");
        Console.WriteLine("╚════════════════════════════════════════════════════════════╝");
        
        bool running = true;
        
        while (running)
        {
            DisplayMenu();
            string? choice = Console.ReadLine();
            Console.Clear();
            
            switch (choice)
            {
                case "1":
                    Variables.Run();
                    break;
                
                case "2":
                    Conditional.Run();
                    break;
                
                case "3":
                    Loop.Run();
                    break;
                
                case "4":
                    Function.Run();
                    break;
                
                case "5":
                    ArrayList.Run();
                    break;
                
                case "6":
                    ClassObject.Run();
                    break;
                
                case "7":
                    Inheritance.Run();
                    break;
                
                case "8":
                    InterfaceExample.Run();
                    break;
                
                case "9":
                    ExceptionHandling.Run();
                    break;
                
                case "10":
                    FileIO.Run();
                    break;
                
                case "0":
                    running = false;
                    Console.WriteLine("\n╔════════════════════════════════════════════════════════════╗");
                    Console.WriteLine("║  Terima kasih telah menggunakan C# Essential!              ║");
                    Console.WriteLine("║  Selamat belajar! 🚀                                       ║");
                    Console.WriteLine("╚════════════════════════════════════════════════════════════╝\n");
                    break;
                
                default:
                    Console.WriteLine("\n❌ Pilihan tidak valid! Silakan pilih menu yang tersedia.\n");
                    break;
            }
            
            if (running && choice != "0")
            {
                Console.WriteLine("\n" + new string('─', 60));
                Console.Write("Tekan Enter untuk kembali ke menu...");
                Console.ReadLine();
                Console.Clear();
            }
        }
    }
    
    static void DisplayMenu()
    {
        Console.WriteLine("\n╔════════════════════════════════════════════════════════════╗");
        Console.WriteLine("║                    MENU UTAMA                              ║");
        Console.WriteLine("╠════════════════════════════════════════════════════════════╣");
        Console.WriteLine("║  1.  Variables & Data Types                                ║");
        Console.WriteLine("║  2.  Conditional Statements (if, else, switch)             ║");
        Console.WriteLine("║  3.  Loop Statements (for, while, foreach)                 ║");
        Console.WriteLine("║  4.  Functions / Methods                                   ║");
        Console.WriteLine("║  5.  Array & List<T>                                       ║");
        Console.WriteLine("║  6.  Class & Object                                        ║");
        Console.WriteLine("║  7.  Inheritance & Polymorphism                            ║");
        Console.WriteLine("║  8.  Interface                                             ║");
        Console.WriteLine("║  9.  Exception Handling                                    ║");
        Console.WriteLine("║  10. File Input/Output                                     ║");
        Console.WriteLine("║                                                            ║");
        Console.WriteLine("║  0.  Keluar                                                ║");
        Console.WriteLine("╚════════════════════════════════════════════════════════════╝");
        Console.Write("\nPilih menu (0-10): ");
    }
}
