using System;

// Interface
interface IDisplay
{
    void ShowDetails();
}

// Base Class
class Person
{
    public string Name { get; set; }
    public int Age { get; set; }

    public virtual void DisplayInfo()
    {
        Console.WriteLine($"Name: {Name}, Age: {Age}");
    }
}

// Student Class
class Student : Person, IDisplay
{
    public string Faculty { get; set; }

    public override void DisplayInfo()
    {
        Console.WriteLine($"Student Name: {Name}");
        Console.WriteLine($"Age: {Age}");
        Console.WriteLine($"Faculty: {Faculty}");
    }

    public void ShowDetails()
    {
        Console.WriteLine($"[Interface] {Name} studies in {Faculty}");
    }
}

// Teacher Class
class Teacher : Person
{
    public string Subject { get; set; }

    public override void DisplayInfo()
    {
        Console.WriteLine($"Teacher Name: {Name}");
        Console.WriteLine($"Age: {Age}");
        Console.WriteLine($"Subject: {Subject}");
    }
}

class Program
{
    static void Main()
    {
        Console.WriteLine("===== Task 1: Arrays and Strings =====");

        string[] students =
        {
            "Samikshya",
            "Ram",
            "Sita",
            "Hari",
            "Gita"
        };

        Console.WriteLine("\nStudent Names:");

        foreach (string s in students)
        {
            Console.WriteLine(s);
        }

        Console.WriteLine("\nString Operations");

        string text = "Student Management System";

        Console.WriteLine("Original: " + text);
        Console.WriteLine("Uppercase: " + text.ToUpper());
        Console.WriteLine("Length: " + text.Length);
        Console.WriteLine("Replace: " + text.Replace("Student", "College"));

        Console.WriteLine("\n===== Task 2 & 3: Inheritance and Overriding =====");

        Student student = new Student()
        {
            Name = "Samikshya",
            Age = 21,
            Faculty = "BSc CSIT"
        };

        student.DisplayInfo();

        Console.WriteLine("\n===== Task 4: Runtime Polymorphism =====");

        Person[] persons =
        {
            new Student()
            {
                Name="Aayush",
                Age=20,
                Faculty="BCA"
            },

            new Teacher()
            {
                Name="Mr. Sharma",
                Age=40,
                Subject="Computer Science"
            }
        };

        foreach(Person p in persons)
        {
            p.DisplayInfo();
            Console.WriteLine();
        }

        Console.WriteLine("===== Task 5: Interface =====");

        IDisplay display = student;
        display.ShowDetails();
    }
}