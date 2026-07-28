
using System;

interface IDisplay
{
    void ShowDetails();
}

class Person
{
    public string Name { get; set; }
    public int Age { get; set; }

    public virtual void DisplayInfo()
    {
        Console.WriteLine($"Name: {Name}, Age: {Age}");
    }
}

class Student : Person, IDisplay
{
    public override void DisplayInfo()
    {
        Console.WriteLine($"Student Name: {Name}, Age: {Age}");
    }

    public void ShowDetails()
    {
        Console.WriteLine($"[Interface] Student Name: {Name}, Age: {Age}");
    }
}

class Teacher : Person
{
    public override void DisplayInfo()
    {
        Console.WriteLine($"Teacher Name: {Name}, Age: {Age}");
    }
}

class Program
{
    static void Main(string[] args)
    {
        // Task 1: Arrays and Strings
        string[] students =
        {
            "Alice",
            "Bob",
            "Charlie",
            "David",
            "Emma"
        };

        Console.WriteLine("Student Names:");
        foreach (string s in students)
        {
            Console.WriteLine(s);
        }

        string text = "Student Management System";

        Console.WriteLine("\nString Operations:");
        Console.WriteLine("Uppercase: " + text.ToUpper());
        Console.WriteLine("Length: " + text.Length);
        Console.WriteLine("Replace: " +
                          text.Replace("Student", "College"));

        // Task 2 & 3: Inheritance and Method Overriding
        Student student = new Student
        {
            Name = "John",
            Age = 20
        };

        Console.WriteLine("\nMethod Overriding:");
        student.DisplayInfo();

        // Task 4: Runtime Polymorphism
        Person[] persons =
        {
            new Student { Name = "Alice", Age = 21 },
            new Teacher { Name = "Mr. Smith", Age = 40 }
        };

        Console.WriteLine("\nRuntime Polymorphism:");
        foreach (Person person in persons)
        {
            person.DisplayInfo();
        }

        // Task 5: Interfaces
        Console.WriteLine("\nInterface Demonstration:");
        IDisplay display = student;
        display.ShowDetails();

        Console.ReadKey();
    }
}
