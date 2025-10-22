namespace CSharpEssential;

public class Operators
{
    public static void Demonstrate()
    {
        Console.WriteLine("\n=== OPERATORS DEMONSTRATION ===");
        
        // Arithmetic operators
        Console.WriteLine("\n-- Arithmetic Operators --");
        int a = 10;
        int b = 3;
        Console.WriteLine($"a = {a}, b = {b}");
        Console.WriteLine($"Addition (a + b): {a + b}");
        Console.WriteLine($"Subtraction (a - b): {a - b}");
        Console.WriteLine($"Multiplication (a * b): {a * b}");
        Console.WriteLine($"Division (a / b): {a / b}");
        Console.WriteLine($"Modulus (a % b): {a % b}");
        
        // Comparison operators
        Console.WriteLine("\n-- Comparison Operators --");
        Console.WriteLine($"a == b: {a == b}");
        Console.WriteLine($"a != b: {a != b}");
        Console.WriteLine($"a > b: {a > b}");
        Console.WriteLine($"a < b: {a < b}");
        Console.WriteLine($"a >= b: {a >= b}");
        Console.WriteLine($"a <= b: {a <= b}");
        
        // Logical operators
        Console.WriteLine("\n-- Logical Operators --");
        bool x = true;
        bool y = false;
        Console.WriteLine($"x = {x}, y = {y}");
        Console.WriteLine($"x AND y (x && y): {x && y}");
        Console.WriteLine($"x OR y (x || y): {x || y}");
        Console.WriteLine($"NOT x (!x): {!x}");
        
        // Increment and decrement
        Console.WriteLine("\n-- Increment/Decrement Operators --");
        int counter = 5;
        Console.WriteLine($"Initial counter: {counter}");
        Console.WriteLine($"Post-increment (counter++): {counter++}");
        Console.WriteLine($"After post-increment: {counter}");
        Console.WriteLine($"Pre-increment (++counter): {++counter}");
        Console.WriteLine($"After pre-increment: {counter}");
        
        // Assignment operators
        Console.WriteLine("\n-- Assignment Operators --");
        int value = 10;
        Console.WriteLine($"Initial value: {value}");
        value += 5; // value = value + 5
        Console.WriteLine($"After += 5: {value}");
        value -= 3; // value = value - 3
        Console.WriteLine($"After -= 3: {value}");
        value *= 2; // value = value * 2
        Console.WriteLine($"After *= 2: {value}");
        value /= 4; // value = value / 4
        Console.WriteLine($"After /= 4: {value}");
    }
}
