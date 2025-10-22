namespace CSharpEssential;

public class Variables
{
    public static void Demonstrate()
    {
        Console.WriteLine("\n=== VARIABLES DEMONSTRATION ===");
        
        // Integer types
        int number = 42;
        long bigNumber = 1234567890L;
        Console.WriteLine($"Integer: {number}");
        Console.WriteLine($"Long: {bigNumber}");
        
        // Floating point types
        float floatNumber = 3.14f;
        double doubleNumber = 3.14159265359;
        decimal decimalNumber = 19.99m;
        Console.WriteLine($"Float: {floatNumber}");
        Console.WriteLine($"Double: {doubleNumber}");
        Console.WriteLine($"Decimal: {decimalNumber}");
        
        // String and char
        string text = "Hello, C#!";
        char letter = 'A';
        Console.WriteLine($"String: {text}");
        Console.WriteLine($"Char: {letter}");
        
        // Boolean
        bool isTrue = true;
        bool isFalse = false;
        Console.WriteLine($"Boolean true: {isTrue}");
        Console.WriteLine($"Boolean false: {isFalse}");
        
        // Variable reassignment
        number = 100;
        Console.WriteLine($"Updated number: {number}");
        
        // Constant
        const double PI = 3.14159;
        Console.WriteLine($"Constant PI: {PI}");
    }
}
