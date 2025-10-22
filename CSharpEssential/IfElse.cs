namespace CSharpEssential;

public class IfElse
{
    public static void Demonstrate()
    {
        Console.WriteLine("\n=== IF-ELSE DEMONSTRATION ===");
        
        // Simple if statement
        Console.WriteLine("\n-- Simple If Statement --");
        int age = 18;
        if (age >= 18)
        {
            Console.WriteLine("You are an adult.");
        }
        
        // If-else statement
        Console.WriteLine("\n-- If-Else Statement --");
        int score = 75;
        if (score >= 80)
        {
            Console.WriteLine("Grade: A");
        }
        else
        {
            Console.WriteLine("Grade: B or below");
        }
        
        // If-else-if ladder
        Console.WriteLine("\n-- If-Else-If Ladder --");
        int marks = 85;
        if (marks >= 90)
        {
            Console.WriteLine("Grade: A+");
        }
        else if (marks >= 80)
        {
            Console.WriteLine("Grade: A");
        }
        else if (marks >= 70)
        {
            Console.WriteLine("Grade: B");
        }
        else if (marks >= 60)
        {
            Console.WriteLine("Grade: C");
        }
        else
        {
            Console.WriteLine("Grade: D or F");
        }
        
        // Nested if statements
        Console.WriteLine("\n-- Nested If Statement --");
        int number = 15;
        if (number > 0)
        {
            Console.WriteLine($"{number} is positive");
            if (number % 2 == 0)
            {
                Console.WriteLine($"{number} is even");
            }
            else
            {
                Console.WriteLine($"{number} is odd");
            }
        }
        
        // Ternary operator
        Console.WriteLine("\n-- Ternary Operator --");
        int value = 10;
        string result = (value > 5) ? "Greater than 5" : "Less than or equal to 5";
        Console.WriteLine($"Value {value}: {result}");
        
        // Switch statement
        Console.WriteLine("\n-- Switch Statement --");
        int dayNumber = 3;
        string dayName = dayNumber switch
        {
            1 => "Monday",
            2 => "Tuesday",
            3 => "Wednesday",
            4 => "Thursday",
            5 => "Friday",
            6 => "Saturday",
            7 => "Sunday",
            _ => "Invalid day"
        };
        Console.WriteLine($"Day {dayNumber}: {dayName}");
    }
}
