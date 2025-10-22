namespace CSharpEssential;

public class Loops
{
    public static void Demonstrate()
    {
        Console.WriteLine("\n=== LOOPS DEMONSTRATION ===");
        
        // For loop
        Console.WriteLine("\n-- For Loop --");
        Console.WriteLine("Counting from 1 to 5:");
        for (int i = 1; i <= 5; i++)
        {
            Console.WriteLine($"Count: {i}");
        }
        
        // While loop
        Console.WriteLine("\n-- While Loop --");
        Console.WriteLine("Countdown from 5:");
        int counter = 5;
        while (counter > 0)
        {
            Console.WriteLine($"Counter: {counter}");
            counter--;
        }
        
        // Do-while loop
        Console.WriteLine("\n-- Do-While Loop --");
        int number = 1;
        Console.WriteLine("Do-while loop (executes at least once):");
        do
        {
            Console.WriteLine($"Number: {number}");
            number++;
        } while (number <= 3);
        
        // Foreach loop with array
        Console.WriteLine("\n-- Foreach Loop with Array --");
        string[] fruits = { "Apple", "Banana", "Orange", "Mango" };
        Console.WriteLine("Fruits:");
        foreach (string fruit in fruits)
        {
            Console.WriteLine($"- {fruit}");
        }
        
        // Foreach loop with list
        Console.WriteLine("\n-- Foreach Loop with List --");
        List<int> numbers = new List<int> { 10, 20, 30, 40, 50 };
        Console.WriteLine("Numbers:");
        foreach (int num in numbers)
        {
            Console.WriteLine($"- {num}");
        }
        
        // Nested loops
        Console.WriteLine("\n-- Nested Loops --");
        Console.WriteLine("Multiplication table (3x3):");
        for (int i = 1; i <= 3; i++)
        {
            for (int j = 1; j <= 3; j++)
            {
                Console.Write($"{i * j}\t");
            }
            Console.WriteLine();
        }
        
        // Break statement
        Console.WriteLine("\n-- Break Statement --");
        Console.WriteLine("Loop with break at 3:");
        for (int i = 1; i <= 5; i++)
        {
            if (i == 3)
            {
                Console.WriteLine("Breaking at 3");
                break;
            }
            Console.WriteLine($"i = {i}");
        }
        
        // Continue statement
        Console.WriteLine("\n-- Continue Statement --");
        Console.WriteLine("Skip even numbers:");
        for (int i = 1; i <= 5; i++)
        {
            if (i % 2 == 0)
            {
                continue; // Skip even numbers
            }
            Console.WriteLine($"Odd number: {i}");
        }
    }
}
