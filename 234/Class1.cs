using System;

class Program
{
    static void Main(string[] args)
    {
        try
        {
            Student s1 = new Student("Anna", 20, 88.5);
            Console.WriteLine(s1.ToString());

            Teacher t1 = new Teacher("Mr. Brown", "Math", 10);
            Console.WriteLine(t1.ToString());

            // Тест виключення: неправильна оцінка
            Student s2 = new Student("Bob", 19, 150); // Вийде помилка
        }
        catch (ArgumentException ex)
        {
            Console.WriteLine($"Argument error: {ex.Message}");
        }
        catch (Exception ex)
        {
            Console.WriteLine($"Unexpected error: {ex.Message}");
        }

        Console.WriteLine("Program finished.");
    }
}