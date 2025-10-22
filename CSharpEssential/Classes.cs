namespace CSharpEssential;

// Simple class definition
public class Person
{
    // Properties
    public string Name { get; set; }
    public int Age { get; set; }
    
    // Constructor
    public Person(string name, int age)
    {
        Name = name;
        Age = age;
    }
    
    // Method
    public void Introduce()
    {
        Console.WriteLine($"Hi, I'm {Name} and I'm {Age} years old.");
    }
}

// Class with fields and methods
public class Calculator
{
    // Field
    private double result;
    
    // Constructor
    public Calculator()
    {
        result = 0;
    }
    
    // Methods
    public void Add(double value)
    {
        result += value;
    }
    
    public void Subtract(double value)
    {
        result -= value;
    }
    
    public void Multiply(double value)
    {
        result *= value;
    }
    
    public void Divide(double value)
    {
        if (value != 0)
            result /= value;
        else
            Console.WriteLine("Cannot divide by zero!");
    }
    
    public double GetResult()
    {
        return result;
    }
    
    public void Clear()
    {
        result = 0;
    }
}

// Class with inheritance
public class Animal
{
    public string Name { get; set; }
    
    public Animal(string name)
    {
        Name = name;
    }
    
    public virtual void MakeSound()
    {
        Console.WriteLine($"{Name} makes a sound.");
    }
}

public class Dog : Animal
{
    public Dog(string name) : base(name)
    {
    }
    
    public override void MakeSound()
    {
        Console.WriteLine($"{Name} barks: Woof! Woof!");
    }
}

public class Cat : Animal
{
    public Cat(string name) : base(name)
    {
    }
    
    public override void MakeSound()
    {
        Console.WriteLine($"{Name} meows: Meow! Meow!");
    }
}

// Static class
public static class MathHelper
{
    public static int Square(int x)
    {
        return x * x;
    }
    
    public static double CircleArea(double radius)
    {
        return Math.PI * radius * radius;
    }
}

public class Classes
{
    public static void Demonstrate()
    {
        Console.WriteLine("\n=== CLASSES DEMONSTRATION ===");
        
        // Creating objects
        Console.WriteLine("\n-- Creating Objects --");
        Person person1 = new Person("Alice", 25);
        Person person2 = new Person("Bob", 30);
        person1.Introduce();
        person2.Introduce();
        
        // Using class with methods
        Console.WriteLine("\n-- Calculator Class --");
        Calculator calc = new Calculator();
        calc.Add(10);
        Console.WriteLine($"After adding 10: {calc.GetResult()}");
        calc.Multiply(5);
        Console.WriteLine($"After multiplying by 5: {calc.GetResult()}");
        calc.Subtract(20);
        Console.WriteLine($"After subtracting 20: {calc.GetResult()}");
        calc.Divide(3);
        Console.WriteLine($"After dividing by 3: {calc.GetResult()}");
        calc.Clear();
        Console.WriteLine($"After clear: {calc.GetResult()}");
        
        // Inheritance and polymorphism
        Console.WriteLine("\n-- Inheritance and Polymorphism --");
        Animal animal = new Animal("Generic Animal");
        Dog dog = new Dog("Buddy");
        Cat cat = new Cat("Whiskers");
        
        animal.MakeSound();
        dog.MakeSound();
        cat.MakeSound();
        
        // Polymorphism with base class reference
        Console.WriteLine("\n-- Polymorphism with Base Class --");
        Animal[] animals = { new Dog("Max"), new Cat("Luna"), new Dog("Charlie") };
        foreach (Animal a in animals)
        {
            a.MakeSound();
        }
        
        // Static class
        Console.WriteLine("\n-- Static Class --");
        Console.WriteLine($"Square of 5: {MathHelper.Square(5)}");
        Console.WriteLine($"Area of circle with radius 3: {MathHelper.CircleArea(3):F2}");
        
        // Object properties
        Console.WriteLine("\n-- Object Properties --");
        Person person = new Person("Diana", 28);
        Console.WriteLine($"Name: {person.Name}");
        Console.WriteLine($"Age: {person.Age}");
        person.Age = 29; // Modify property
        Console.WriteLine($"Updated Age: {person.Age}");
    }
}
