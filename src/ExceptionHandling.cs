namespace CSharpEssential.Src;

/// <summary>
/// Demonstrasi Exception Handling dengan try-catch-finally
/// </summary>
public static class ExceptionHandling
{
    public static void Run()
    {
        Console.WriteLine("\n=== EXCEPTION HANDLING ===");
        
        // Basic try-catch
        Console.WriteLine("\n1. Basic Try-Catch:");
        try
        {
            int[] numbers = { 1, 2, 3 };
            Console.WriteLine($"   Mengakses index 5: {numbers[5]}"); // Akan error
        }
        catch (IndexOutOfRangeException ex)
        {
            Console.WriteLine($"   Error: {ex.Message}");
        }
        
        // Try-catch dengan multiple catch blocks
        Console.WriteLine("\n2. Multiple Catch Blocks:");
        try
        {
            string input = "abc";
            int number = int.Parse(input); // Akan error
            Console.WriteLine($"   Number: {number}");
        }
        catch (FormatException ex)
        {
            Console.WriteLine($"   Format Error: {ex.Message}");
        }
        catch (OverflowException ex)
        {
            Console.WriteLine($"   Overflow Error: {ex.Message}");
        }
        catch (Exception ex)
        {
            Console.WriteLine($"   General Error: {ex.Message}");
        }
        
        // Try-catch-finally
        Console.WriteLine("\n3. Try-Catch-Finally:");
        try
        {
            Console.WriteLine("   Membuka resource...");
            int result = Divide(10, 0); // Akan error
            Console.WriteLine($"   Result: {result}");
        }
        catch (DivideByZeroException ex)
        {
            Console.WriteLine($"   Error: {ex.Message}");
        }
        finally
        {
            Console.WriteLine("   Finally block: Membersihkan resource...");
        }
        
        // Throwing exceptions
        Console.WriteLine("\n4. Throwing Custom Exception:");
        try
        {
            ValidateAge(-5);
        }
        catch (ArgumentException ex)
        {
            Console.WriteLine($"   Validation Error: {ex.Message}");
        }
        
        // Custom exception class
        Console.WriteLine("\n5. Custom Exception Class:");
        try
        {
            WithdrawMoney(1000, 500);
            WithdrawMoney(1000, 1500); // Akan error
        }
        catch (InsufficientFundsException ex)
        {
            Console.WriteLine($"   {ex.Message}");
            Console.WriteLine($"   Current Balance: Rp {ex.CurrentBalance:N2}");
            Console.WriteLine($"   Requested Amount: Rp {ex.RequestedAmount:N2}");
        }
        
        // Using pattern
        Console.WriteLine("\n6. Safe Parsing:");
        string[] inputs = { "123", "abc", "456" };
        foreach (string input in inputs)
        {
            if (int.TryParse(input, out int value))
            {
                Console.WriteLine($"   '{input}' berhasil diparse: {value}");
            }
            else
            {
                Console.WriteLine($"   '{input}' gagal diparse");
            }
        }
        
        // Null reference handling
        Console.WriteLine("\n7. Null Reference Handling:");
        string? nullString = null;
        try
        {
            int length = nullString!.Length; // Akan error
            Console.WriteLine($"   Length: {length}");
        }
        catch (NullReferenceException ex)
        {
            Console.WriteLine($"   Null Reference Error: {ex.Message}");
        }
        
        // Safe null handling
        string? safeString = null;
        int safeLength = safeString?.Length ?? 0;
        Console.WriteLine($"   Safe null handling: Length = {safeLength}");
    }
    
    private static int Divide(int a, int b)
    {
        if (b == 0)
        {
            throw new DivideByZeroException("Tidak bisa membagi dengan nol!");
        }
        return a / b;
    }
    
    private static void ValidateAge(int age)
    {
        if (age < 0)
        {
            throw new ArgumentException("Umur tidak boleh negatif!");
        }
        if (age > 150)
        {
            throw new ArgumentException("Umur tidak valid!");
        }
    }
    
    private static void WithdrawMoney(decimal balance, decimal amount)
    {
        if (amount > balance)
        {
            throw new InsufficientFundsException(
                "Saldo tidak mencukupi untuk penarikan!", 
                balance, 
                amount
            );
        }
        Console.WriteLine($"   Penarikan Rp {amount:N2} berhasil");
    }
}

// Custom exception class
public class InsufficientFundsException : Exception
{
    public decimal CurrentBalance { get; }
    public decimal RequestedAmount { get; }
    
    public InsufficientFundsException(string message, decimal currentBalance, decimal requestedAmount) 
        : base(message)
    {
        CurrentBalance = currentBalance;
        RequestedAmount = requestedAmount;
    }
}
