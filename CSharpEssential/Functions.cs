namespace CSharpEssential;

public class Functions
{
    public static void Demonstrate()
    {
        Console.WriteLine("\n=== FUNCTIONS DEMONSTRATION ===");
        
        // Simple function call
        Console.WriteLine("\n-- Simple Function (No parameters, No return) --");
        Greet();
        
        // Function with parameters
        Console.WriteLine("\n-- Function with Parameters --");
        GreetPerson("Alice");
        GreetPerson("Bob");
        
        // Function with return value
        Console.WriteLine("\n-- Function with Return Value --");
        int sum = Add(5, 3);
        Console.WriteLine($"5 + 3 = {sum}");
        
        // Function with multiple parameters
        Console.WriteLine("\n-- Function with Multiple Parameters --");
        int product = Multiply(4, 7);
        Console.WriteLine($"4 * 7 = {product}");
        
        // Function with default parameters
        Console.WriteLine("\n-- Function with Default Parameters --");
        DisplayMessage("Hello");
        DisplayMessage("Welcome", 3);
        
        // Function with out parameter
        Console.WriteLine("\n-- Function with Out Parameter --");
        int quotient, remainder;
        Divide(17, 5, out quotient, out remainder);
        Console.WriteLine($"17 / 5 = {quotient} remainder {remainder}");
        
        // Function with ref parameter
        Console.WriteLine("\n-- Function with Ref Parameter --");
        int value = 10;
        Console.WriteLine($"Before: value = {value}");
        ModifyValue(ref value);
        Console.WriteLine($"After: value = {value}");
        
        // Function overloading
        Console.WriteLine("\n-- Function Overloading --");
        Console.WriteLine($"Add(5, 3) = {Add(5, 3)}");
        Console.WriteLine($"Add(5.5, 3.2) = {Add(5.5, 3.2)}");
        Console.WriteLine($"Add(1, 2, 3) = {Add(1, 2, 3)}");
        
        // Lambda expression
        Console.WriteLine("\n-- Lambda Expression --");
        Func<int, int> square = x => x * x;
        Console.WriteLine($"Square of 5: {square(5)}");
        
        // Expression-bodied method
        Console.WriteLine("\n-- Expression-bodied Method --");
        Console.WriteLine($"Cube of 3: {Cube(3)}");
    }
    
    // Simple function without parameters and return value
    public static void Greet()
    {
        Console.WriteLine("Hello, World!");
    }
    
    // Function with parameter
    public static void GreetPerson(string name)
    {
        Console.WriteLine($"Hello, {name}!");
    }
    
    // Function with return value
    public static int Add(int a, int b)
    {
        return a + b;
    }
    
    // Function with multiple parameters
    public static int Multiply(int a, int b)
    {
        return a * b;
    }
    
    // Function with default parameter
    public static void DisplayMessage(string message, int times = 1)
    {
        for (int i = 0; i < times; i++)
        {
            Console.WriteLine(message);
        }
    }
    
    // Function with out parameters
    public static void Divide(int dividend, int divisor, out int quotient, out int remainder)
    {
        quotient = dividend / divisor;
        remainder = dividend % divisor;
    }
    
    // Function with ref parameter
    public static void ModifyValue(ref int value)
    {
        value = value * 2;
    }
    
    // Function overloading - same name, different parameters
    public static double Add(double a, double b)
    {
        return a + b;
    }
    
    public static int Add(int a, int b, int c)
    {
        return a + b + c;
    }
    
    // Expression-bodied method
    public static int Cube(int x) => x * x * x;
}
