namespace CSharpEssential.Src;

/// <summary>
/// Demonstrasi penggunaan Class dan Object
/// </summary>
public static class ClassObject
{
    public static void Run()
    {
        Console.WriteLine("\n=== CLASS & OBJECT ===");
        
        // Membuat object dari class
        Console.WriteLine("\n1. Membuat dan menggunakan object:");
        Person person1 = new Person();
        person1.Name = "Alfin";
        person1.Age = 25;
        person1.City = "Jakarta";
        
        person1.Introduce();
        
        // Object initializer
        Console.WriteLine("\n2. Object initializer:");
        Person person2 = new Person
        {
            Name = "Budi",
            Age = 30,
            City = "Bandung"
        };
        
        person2.Introduce();
        
        // Constructor
        Console.WriteLine("\n3. Constructor dengan parameter:");
        Car car1 = new Car("Toyota", "Avanza", 2022);
        car1.DisplayInfo();
        
        Car car2 = new Car("Honda", "Civic", 2023);
        car2.DisplayInfo();
        car2.StartEngine();
        
        // Properties dengan getter/setter
        Console.WriteLine("\n4. Properties:");
        BankAccount account = new BankAccount("123456");
        Console.WriteLine($"   Nomor Rekening: {account.AccountNumber}");
        Console.WriteLine($"   Saldo: Rp {account.Balance:N2}");
        
        account.Deposit(1000000);
        account.Withdraw(250000);
        account.Withdraw(800000); // Akan gagal
        
        Console.WriteLine($"   Saldo akhir: Rp {account.Balance:N2}");
        
        // Static members
        Console.WriteLine("\n5. Static members:");
        Console.WriteLine($"   Jumlah total akun: {BankAccount.TotalAccounts}");
    }
}

// Class Person
public class Person
{
    public string Name { get; set; } = "";
    public int Age { get; set; }
    public string City { get; set; } = "";
    
    public void Introduce()
    {
        Console.WriteLine($"   Halo, nama saya {Name}, umur {Age} tahun, dari {City}");
    }
}

// Class Car dengan constructor
public class Car
{
    public string Brand { get; set; }
    public string Model { get; set; }
    public int Year { get; set; }
    
    // Constructor
    public Car(string brand, string model, int year)
    {
        Brand = brand;
        Model = model;
        Year = year;
    }
    
    public void DisplayInfo()
    {
        Console.WriteLine($"   Mobil: {Brand} {Model} ({Year})");
    }
    
    public void StartEngine()
    {
        Console.WriteLine($"   {Brand} {Model} mesin dinyalakan... Vroom!");
    }
}

// Class dengan encapsulation
public class BankAccount
{
    public static int TotalAccounts { get; private set; } = 0;
    
    public string AccountNumber { get; private set; }
    private decimal balance;
    
    public decimal Balance 
    { 
        get { return balance; }
    }
    
    public BankAccount(string accountNumber)
    {
        AccountNumber = accountNumber;
        balance = 0;
        TotalAccounts++;
    }
    
    public void Deposit(decimal amount)
    {
        if (amount > 0)
        {
            balance += amount;
            Console.WriteLine($"   Deposit Rp {amount:N2} berhasil");
        }
    }
    
    public void Withdraw(decimal amount)
    {
        if (amount > 0 && amount <= balance)
        {
            balance -= amount;
            Console.WriteLine($"   Penarikan Rp {amount:N2} berhasil");
        }
        else
        {
            Console.WriteLine($"   Penarikan Rp {amount:N2} gagal - saldo tidak cukup");
        }
    }
}
