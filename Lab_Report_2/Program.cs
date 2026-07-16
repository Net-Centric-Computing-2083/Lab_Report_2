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
        Console.WriteLine($"Name: {Name}");
        Console.WriteLine($"Age: {Age}");
    }
}

// Derived Class: Student
class Student : Person, IDisplay
{
    public string StudentID { get; set; }

    public override void DisplayInfo()
    {
        Console.WriteLine("Student Information");
        Console.WriteLine($"Name       : {Name}");
        Console.WriteLine($"Age        : {Age}");
        Console.WriteLine($"Student ID : {StudentID}");
    }

    public void ShowDetails()
    {
        Console.WriteLine("Displaying Details Using Interface");
        Console.WriteLine($"Name       : {Name}");
        Console.WriteLine($"Age        : {Age}");
        Console.WriteLine($"Student ID : {StudentID}");
    }
}

// Derived Class: Teacher
class Teacher : Person
{
    public string Subject { get; set; }

    public override void DisplayInfo()
    {
        Console.WriteLine("Teacher Information");
        Console.WriteLine($"Name    : {Name}");
        Console.WriteLine($"Age     : {Age}");
        Console.WriteLine($"Subject : {Subject}");
    }
}

class Program
{
    static void Main(string[] args)
    {
        // Task 1: Arrays and Strings


        Console.WriteLine("===== Task 1: Arrays and Strings =====\n");

        string[] studentNames =
        {
            "Samikshya",
            "Shibu",
            "Riya",
            "Meghna",
            "Shakshi"
        };

        Console.WriteLine("Student Names:");

        foreach (string name in studentNames)
        {
            Console.WriteLine(name);
        }

        Console.WriteLine("\nString Operations:");

        string text = "Student Management System";

        Console.WriteLine("Original String : " + text);
        Console.WriteLine("Uppercase       : " + text.ToUpper());
        Console.WriteLine("Length          : " + text.Length);
        Console.WriteLine("Replace Word    : " + text.Replace("Student", "College"));

        // Task 2 & 3: Inheritance and Overriding
        Console.WriteLine("\n===== Task 2 & 3 =====\n");

        Student student = new Student
        {
            Name = "Samikshya Saud",
            Age = 21,
            StudentID = "CSIT001"
        };

        student.DisplayInfo();

        // Task 4: Runtime Polymorphism
        Console.WriteLine("\n===== Task 4: Runtime Polymorphism =====\n");

        Person[] people =
        {
            new Student
            {
                Name = "Samikshya Saud",
                Age = 21,
                StudentID = "CSIT001"
            },

            new Teacher
            {
                Name = "Mr. Sharma",
                Age = 40,
                Subject = "Object-Oriented Programming"
            }
        };

        foreach (Person person in people)
        {
            person.DisplayInfo();
            Console.WriteLine();
        }

        // Task 5: Interface

        Console.WriteLine("===== Task 5: Interface =====\n");
        IDisplay display = student;
        display.ShowDetails();
    }
}