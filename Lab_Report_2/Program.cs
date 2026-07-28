using System;

// Interface
interface IDisplay
{
    void ShowDetails();
}

// Base Class
class Person
{
    public string Name { get; set; } = "";
    public int Age { get; set; }

    public virtual void DisplayInfo()
    {
        Console.WriteLine("Person Information");
        Console.WriteLine($"Name: {Name}");
        Console.WriteLine($"Age: {Age}");
    }
}

// Derived Class Student
class Student : Person, IDisplay
{
    public int RollNo { get; set; }

    public override void DisplayInfo()
    {
        Console.WriteLine("Student Information");
        Console.WriteLine($"Name: {Name}");
        Console.WriteLine($"Age: {Age}");
        Console.WriteLine($"Roll No: {RollNo}");
    }

    public void ShowDetails()
    {
        Console.WriteLine("\nDisplaying Details through Interface:");
        Console.WriteLine($"Name: {Name}");
        Console.WriteLine($"Age: {Age}");
        Console.WriteLine($"Roll No: {RollNo}");
    }
}

// Derived Class Teacher
class Teacher : Person
{
    public string Subject { get; set; } = "";

    public override void DisplayInfo()
    {
        Console.WriteLine("Teacher Information");
        Console.WriteLine($"Name: {Name}");
        Console.WriteLine($"Age: {Age}");
        Console.WriteLine($"Subject: {Subject}");
    }
}

class Program
{
    static void Main(string[] args)
    {
        // ------------------------------
        // Task 1: Arrays and Strings
        // ------------------------------

        string[] students =
        {
            "Babita",
            "Ram",
            "Sita",
            "Hari",
            "Gita"
        };

        Console.WriteLine("Student Names:");

        foreach (string student in students)
        {
            Console.WriteLine(student);
        }

        Console.WriteLine("\nString Operations");

        string text = "Student Management System";

        Console.WriteLine("Original String: " + text);
        Console.WriteLine("Uppercase: " + text.ToUpper());
        Console.WriteLine("Length: " + text.Length);
        Console.WriteLine("Replace: " + text.Replace("Student", "College"));

        // ------------------------------
        // Task 2 & 3: Inheritance and Method Overriding
        // ------------------------------

        Student s1 = new Student
        {
            Name = "Babita",
            Age = 22,
            RollNo = 6
        };

        Console.WriteLine("\nInheritance and Method Overriding");
        s1.DisplayInfo();

        // ------------------------------
        // Task 4: Runtime Polymorphism
        // ------------------------------

        Console.WriteLine("\nRuntime Polymorphism");

        Person[] people =
        {
            new Student
            {
                Name = "Anita",
                Age = 19,
                RollNo = 10
            },

            new Teacher
            {
                Name = "Mr. Sharma",
                Age = 40,
                Subject = "Computer Science"
            }
        };

        foreach (Person person in people)
        {
            person.DisplayInfo();
            Console.WriteLine();
        }

        // ------------------------------
        // Task 5: Interface
        // ------------------------------

        Console.WriteLine("Interface Demonstration");

        IDisplay display = s1;
        display.ShowDetails();

        Console.ReadLine();
    }
}