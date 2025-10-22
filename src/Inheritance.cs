namespace CSharpEssential.Src;

/// <summary>
/// Demonstrasi Inheritance dan Polymorphism
/// </summary>
public static class Inheritance
{
    public static void Run()
    {
        Console.WriteLine("\n=== INHERITANCE & POLYMORPHISM ===");
        
        // Base class
        Console.WriteLine("\n1. Base Class:");
        Animal animal = new Animal("Generic Animal");
        animal.DisplayInfo();
        animal.MakeSound();
        
        // Derived classes
        Console.WriteLine("\n2. Inheritance - Derived Classes:");
        Dog dog = new Dog("Buddy", "Golden Retriever");
        dog.DisplayInfo();
        dog.MakeSound();
        dog.Fetch();
        
        Cat cat = new Cat("Whiskers", "Persian");
        cat.DisplayInfo();
        cat.MakeSound();
        cat.Climb();
        
        // Polymorphism
        Console.WriteLine("\n3. Polymorphism:");
        Animal[] animals = { 
            new Dog("Max", "Labrador"), 
            new Cat("Luna", "Siamese"),
            new Dog("Rocky", "Bulldog")
        };
        
        foreach (Animal a in animals)
        {
            Console.WriteLine($"   {a.Name}:");
            a.MakeSound();
        }
        
        // Method overriding
        Console.WriteLine("\n4. Method Overriding:");
        Shape circle = new Circle(5);
        Shape rectangle = new Rectangle(4, 6);
        
        Console.WriteLine($"   Circle - Area: {circle.CalculateArea():F2}");
        Console.WriteLine($"   Rectangle - Area: {rectangle.CalculateArea():F2}");
        
        // Abstract class usage
        Console.WriteLine("\n5. Abstract Class:");
        Vehicle car = new Car2("Toyota Camry");
        Vehicle motorcycle = new Motorcycle("Honda CBR");
        
        car.Start();
        car.Stop();
        
        motorcycle.Start();
        motorcycle.Stop();
    }
}

// Base class
public class Animal
{
    public string Name { get; set; }
    
    public Animal(string name)
    {
        Name = name;
    }
    
    public virtual void MakeSound()
    {
        Console.WriteLine($"   {Name} membuat suara...");
    }
    
    public void DisplayInfo()
    {
        Console.WriteLine($"   Animal: {Name}");
    }
}

// Derived class - Dog
public class Dog : Animal
{
    public string Breed { get; set; }
    
    public Dog(string name, string breed) : base(name)
    {
        Breed = breed;
    }
    
    public override void MakeSound()
    {
        Console.WriteLine($"   {Name} menggonggong: Woof! Woof!");
    }
    
    public void Fetch()
    {
        Console.WriteLine($"   {Name} mengambil bola!");
    }
}

// Derived class - Cat
public class Cat : Animal
{
    public string Breed { get; set; }
    
    public Cat(string name, string breed) : base(name)
    {
        Breed = breed;
    }
    
    public override void MakeSound()
    {
        Console.WriteLine($"   {Name} mengeong: Meow! Meow!");
    }
    
    public void Climb()
    {
        Console.WriteLine($"   {Name} memanjat pohon!");
    }
}

// Abstract class untuk shape
public abstract class Shape
{
    public abstract double CalculateArea();
}

public class Circle : Shape
{
    public double Radius { get; set; }
    
    public Circle(double radius)
    {
        Radius = radius;
    }
    
    public override double CalculateArea()
    {
        return Math.PI * Radius * Radius;
    }
}

public class Rectangle : Shape
{
    public double Width { get; set; }
    public double Height { get; set; }
    
    public Rectangle(double width, double height)
    {
        Width = width;
        Height = height;
    }
    
    public override double CalculateArea()
    {
        return Width * Height;
    }
}

// Abstract class Vehicle
public abstract class Vehicle
{
    public string Name { get; set; }
    
    public Vehicle(string name)
    {
        Name = name;
    }
    
    public abstract void Start();
    
    public void Stop()
    {
        Console.WriteLine($"   {Name} berhenti");
    }
}

public class Car2 : Vehicle
{
    public Car2(string name) : base(name) { }
    
    public override void Start()
    {
        Console.WriteLine($"   {Name} mesin mobil dinyalakan");
    }
}

public class Motorcycle : Vehicle
{
    public Motorcycle(string name) : base(name) { }
    
    public override void Start()
    {
        Console.WriteLine($"   {Name} mesin motor dinyalakan");
    }
}
