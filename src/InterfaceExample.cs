namespace CSharpEssential.Src;

/// <summary>
/// Demonstrasi penggunaan Interface
/// </summary>
public static class InterfaceExample
{
    public static void Run()
    {
        Console.WriteLine("\n=== INTERFACE ===");
        
        // Implementasi interface
        Console.WriteLine("\n1. Interface Implementation:");
        
        IShape circle = new Circle2(5);
        IShape rectangle = new Rectangle2(4, 6);
        IShape triangle = new Triangle(3, 8);
        
        Console.WriteLine($"   Circle - Area: {circle.GetArea():F2}, Perimeter: {circle.GetPerimeter():F2}");
        Console.WriteLine($"   Rectangle - Area: {rectangle.GetArea():F2}, Perimeter: {rectangle.GetPerimeter():F2}");
        Console.WriteLine($"   Triangle - Area: {triangle.GetArea():F2}, Perimeter: {triangle.GetPerimeter():F2}");
        
        // Multiple interfaces
        Console.WriteLine("\n2. Multiple Interfaces:");
        
        Printer printer = new Printer();
        printer.Print("Hello World");
        printer.Scan("Document.pdf");
        
        // Interface polymorphism
        Console.WriteLine("\n3. Interface Polymorphism:");
        
        List<IPayment> payments = new List<IPayment>
        {
            new CreditCardPayment("1234-5678-9012-3456"),
            new BankTransferPayment("BCA", "1234567890"),
            new EWalletPayment("GoPay", "081234567890")
        };
        
        foreach (IPayment payment in payments)
        {
            payment.ProcessPayment(150000);
        }
        
        // Interface with properties
        Console.WriteLine("\n4. Interface with Properties:");
        
        IVehicle car = new Car3("Toyota", 180);
        IVehicle bike = new Bike("Polygon", 30);
        
        car.DisplayInfo();
        car.Move();
        
        bike.DisplayInfo();
        bike.Move();
    }
}

// Interface untuk shape
public interface IShape
{
    double GetArea();
    double GetPerimeter();
}

public class Circle2 : IShape
{
    public double Radius { get; set; }
    
    public Circle2(double radius)
    {
        Radius = radius;
    }
    
    public double GetArea()
    {
        return Math.PI * Radius * Radius;
    }
    
    public double GetPerimeter()
    {
        return 2 * Math.PI * Radius;
    }
}

public class Rectangle2 : IShape
{
    public double Width { get; set; }
    public double Height { get; set; }
    
    public Rectangle2(double width, double height)
    {
        Width = width;
        Height = height;
    }
    
    public double GetArea()
    {
        return Width * Height;
    }
    
    public double GetPerimeter()
    {
        return 2 * (Width + Height);
    }
}

public class Triangle : IShape
{
    public double Base { get; set; }
    public double Height { get; set; }
    
    public Triangle(double baseLength, double height)
    {
        Base = baseLength;
        Height = height;
    }
    
    public double GetArea()
    {
        return 0.5 * Base * Height;
    }
    
    public double GetPerimeter()
    {
        // Simplified - assuming equilateral for demo
        return Base * 3;
    }
}

// Multiple interfaces
public interface IPrintable
{
    void Print(string content);
}

public interface IScannable
{
    void Scan(string document);
}

public class Printer : IPrintable, IScannable
{
    public void Print(string content)
    {
        Console.WriteLine($"   Printing: {content}");
    }
    
    public void Scan(string document)
    {
        Console.WriteLine($"   Scanning: {document}");
    }
}

// Payment interfaces
public interface IPayment
{
    void ProcessPayment(decimal amount);
}

public class CreditCardPayment : IPayment
{
    public string CardNumber { get; set; }
    
    public CreditCardPayment(string cardNumber)
    {
        CardNumber = cardNumber;
    }
    
    public void ProcessPayment(decimal amount)
    {
        Console.WriteLine($"   Processing Credit Card payment: Rp {amount:N2}");
        Console.WriteLine($"   Card: {CardNumber}");
    }
}

public class BankTransferPayment : IPayment
{
    public string BankName { get; set; }
    public string AccountNumber { get; set; }
    
    public BankTransferPayment(string bankName, string accountNumber)
    {
        BankName = bankName;
        AccountNumber = accountNumber;
    }
    
    public void ProcessPayment(decimal amount)
    {
        Console.WriteLine($"   Processing Bank Transfer: Rp {amount:N2}");
        Console.WriteLine($"   Bank: {BankName}, Account: {AccountNumber}");
    }
}

public class EWalletPayment : IPayment
{
    public string WalletName { get; set; }
    public string PhoneNumber { get; set; }
    
    public EWalletPayment(string walletName, string phoneNumber)
    {
        WalletName = walletName;
        PhoneNumber = phoneNumber;
    }
    
    public void ProcessPayment(decimal amount)
    {
        Console.WriteLine($"   Processing E-Wallet payment: Rp {amount:N2}");
        Console.WriteLine($"   Wallet: {WalletName}, Phone: {PhoneNumber}");
    }
}

// Interface with properties
public interface IVehicle
{
    string Brand { get; set; }
    int MaxSpeed { get; set; }
    void Move();
    void DisplayInfo();
}

public class Car3 : IVehicle
{
    public string Brand { get; set; }
    public int MaxSpeed { get; set; }
    
    public Car3(string brand, int maxSpeed)
    {
        Brand = brand;
        MaxSpeed = maxSpeed;
    }
    
    public void Move()
    {
        Console.WriteLine($"   {Brand} bergerak dengan 4 roda");
    }
    
    public void DisplayInfo()
    {
        Console.WriteLine($"   Car: {Brand}, Max Speed: {MaxSpeed} km/h");
    }
}

public class Bike : IVehicle
{
    public string Brand { get; set; }
    public int MaxSpeed { get; set; }
    
    public Bike(string brand, int maxSpeed)
    {
        Brand = brand;
        MaxSpeed = maxSpeed;
    }
    
    public void Move()
    {
        Console.WriteLine($"   {Brand} bergerak dengan 2 roda");
    }
    
    public void DisplayInfo()
    {
        Console.WriteLine($"   Bike: {Brand}, Max Speed: {MaxSpeed} km/h");
    }
}
