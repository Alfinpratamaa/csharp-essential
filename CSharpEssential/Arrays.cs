namespace CSharpEssential;

public class Arrays
{
    public static void Demonstrate()
    {
        Console.WriteLine("\n=== ARRAYS DEMONSTRATION ===");
        
        // Array declaration and initialization
        Console.WriteLine("\n-- Array Declaration and Initialization --");
        int[] numbers = { 1, 2, 3, 4, 5 };
        Console.WriteLine("Numbers array:");
        for (int i = 0; i < numbers.Length; i++)
        {
            Console.WriteLine($"numbers[{i}] = {numbers[i]}");
        }
        
        // Array with new keyword
        Console.WriteLine("\n-- Array with New Keyword --");
        string[] names = new string[3];
        names[0] = "Alice";
        names[1] = "Bob";
        names[2] = "Charlie";
        Console.WriteLine("Names array:");
        foreach (string name in names)
        {
            Console.WriteLine($"- {name}");
        }
        
        // Array properties
        Console.WriteLine("\n-- Array Properties --");
        int[] values = { 10, 20, 30, 40, 50 };
        Console.WriteLine($"Array length: {values.Length}");
        Console.WriteLine($"First element: {values[0]}");
        Console.WriteLine($"Last element: {values[values.Length - 1]}");
        
        // Multidimensional array (2D)
        Console.WriteLine("\n-- Multidimensional Array (2D) --");
        int[,] matrix = {
            { 1, 2, 3 },
            { 4, 5, 6 },
            { 7, 8, 9 }
        };
        Console.WriteLine("Matrix (3x3):");
        for (int i = 0; i < 3; i++)
        {
            for (int j = 0; j < 3; j++)
            {
                Console.Write($"{matrix[i, j]}\t");
            }
            Console.WriteLine();
        }
        
        // Jagged array (array of arrays)
        Console.WriteLine("\n-- Jagged Array --");
        int[][] jaggedArray = new int[3][];
        jaggedArray[0] = new int[] { 1, 2 };
        jaggedArray[1] = new int[] { 3, 4, 5 };
        jaggedArray[2] = new int[] { 6, 7, 8, 9 };
        Console.WriteLine("Jagged array:");
        for (int i = 0; i < jaggedArray.Length; i++)
        {
            Console.Write($"Row {i}: ");
            for (int j = 0; j < jaggedArray[i].Length; j++)
            {
                Console.Write($"{jaggedArray[i][j]} ");
            }
            Console.WriteLine();
        }
        
        // Array methods
        Console.WriteLine("\n-- Array Methods --");
        int[] unsorted = { 5, 2, 8, 1, 9, 3 };
        Console.WriteLine($"Original: {string.Join(", ", unsorted)}");
        
        Array.Sort(unsorted);
        Console.WriteLine($"Sorted: {string.Join(", ", unsorted)}");
        
        Array.Reverse(unsorted);
        Console.WriteLine($"Reversed: {string.Join(", ", unsorted)}");
        
        int index = Array.IndexOf(unsorted, 5);
        Console.WriteLine($"Index of 5: {index}");
        
        // Array with LINQ
        Console.WriteLine("\n-- Array with LINQ --");
        int[] data = { 1, 2, 3, 4, 5, 6, 7, 8, 9, 10 };
        var evenNumbers = data.Where(x => x % 2 == 0).ToArray();
        Console.WriteLine($"Even numbers: {string.Join(", ", evenNumbers)}");
        
        var sum = data.Sum();
        Console.WriteLine($"Sum of all numbers: {sum}");
        
        var average = data.Average();
        Console.WriteLine($"Average: {average}");
    }
}
