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

    // Virtual Method
    public virtual void DisplayInfo()
    {
        Console.WriteLine("Person Information");
        Console.WriteLine("Name: " + Name);
        Console.WriteLine("Age: " + Age);
    }
}

// Derived Class: Student
class Student : Person, IDisplay
{
    public int RollNo { get; set; }

    // Method Overriding
    public override void DisplayInfo()
    {
        Console.WriteLine("Student Information");
        Console.WriteLine("Name: " + Name);
        Console.WriteLine("Age: " + Age);
        Console.WriteLine("Roll No: " + RollNo);
    }

    // Interface Method
    public void ShowDetails()
    {
        Console.WriteLine("Student Details (Interface)");
        Console.WriteLine("Name: " + Name);
        Console.WriteLine("Age: " + Age);
        Console.WriteLine("Roll No: " + RollNo);
    }
}

// Another Derived Class
class Teacher : Person
{
    public string Subject { get; set; }

    public override void DisplayInfo()
    {
        Console.WriteLine("Teacher Information");
        Console.WriteLine("Name: " + Name);
        Console.WriteLine("Age: " + Age);
        Console.WriteLine("Subject: " + Subject);
    }
}

class Program
{
    static void Main(string[] args)
    {
        // ===========================
        // Task 1: Arrays and Strings
        // ===========================
        string[] studentNames = { "Preshu", "Aayush", "Sita", "Ram", "Hari" };

        Console.WriteLine("===== Student Names =====");
        foreach (string name in studentNames)
        {
            Console.WriteLine(name);
        }

        string text = "Student Management System";

        Console.WriteLine("\n===== String Operations =====");
        Console.WriteLine("Original String : " + text);
        Console.WriteLine("Uppercase       : " + text.ToUpper());
        Console.WriteLine("Length          : " + text.Length);
        Console.WriteLine("Replace         : " + text.Replace("Student", "College"));

        // ===========================
        // Task 2 & 3: Inheritance and Method Overriding
        // ===========================
        Student student = new Student
        {
            Name = "Preshu",
            Age = 20,
            RollNo = 25
        };

        Console.WriteLine("\n===== Inheritance & Method Overriding =====");
        student.DisplayInfo();

        // ===========================
        // Task 4: Runtime Polymorphism
        // ===========================
        Person[] people =
        {
            new Student
            {
                Name = "Anita",
                Age = 21,
                RollNo = 12
            },

            new Teacher
            {
                Name = "Mr. Sharma",
                Age = 40,
                Subject = "Computer Science"
            }
        };

        Console.WriteLine("\n===== Runtime Polymorphism =====");
        foreach (Person person in people)
        {
            person.DisplayInfo();
            Console.WriteLine();
        }

        // ===========================
        // Task 5: Interface
        // ===========================
        IDisplay display = student;

        Console.WriteLine("===== Interface Demonstration =====");
        display.ShowDetails();

        Console.ReadKey();
    }
}