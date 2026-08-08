using System;

// Interface for displaying information
interface IDisplay
{
    void ShowDetails();
}

// Base class
class Person
{
    public string Name { get; set; }
    public int Age { get; set; }

    public Person(string name, int age)
    {
        Name = name;
        Age = age;
    }

    // Virtual method for method overriding
    public virtual void DisplayInfo()
    {
        Console.WriteLine("Person Information");
        Console.WriteLine($"Name: {Name}");
        Console.WriteLine($"Age: {Age}");
    }
}

// Derived class Student
class Student : Person, IDisplay
{
    public int StudentId { get; set; }
    public string Faculty { get; set; }

    public Student(
        string name,
        int age,
        int studentId,
        string faculty
    ) : base(name, age)
    {
        StudentId = studentId;
        Faculty = faculty;
    }

    // Overriding the base class method
    public override void DisplayInfo()
    {
        Console.WriteLine("Student Information");
        Console.WriteLine($"Name: {Name}");
        Console.WriteLine($"Age: {Age}");
        Console.WriteLine($"Student ID: {StudentId}");
        Console.WriteLine($"Faculty: {Faculty}");
    }

    // Interface method implementation
    public void ShowDetails()
    {
        Console.WriteLine("Student Details Through Interface");
        Console.WriteLine($"Name: {Name}");
        Console.WriteLine($"Age: {Age}");
        Console.WriteLine($"Student ID: {StudentId}");
        Console.WriteLine($"Faculty: {Faculty}");
    }
}

// Derived class Teacher
class Teacher : Person
{
    public int TeacherId { get; set; }
    public string Subject { get; set; }

    public Teacher(
        string name,
        int age,
        int teacherId,
        string subject
    ) : base(name, age)
    {
        TeacherId = teacherId;
        Subject = subject;
    }

    // Overriding the base class method
    public override void DisplayInfo()
    {
        Console.WriteLine("Teacher Information");
        Console.WriteLine($"Name: {Name}");
        Console.WriteLine($"Age: {Age}");
        Console.WriteLine($"Teacher ID: {TeacherId}");
        Console.WriteLine($"Subject: {Subject}");
    }
}

class Program
{
    static void Main(string[] args)
    {
        // Task 1: Arrays and Strings
        Console.WriteLine("TASK 1: ARRAYS AND STRINGS");
        Console.WriteLine("==========================");

        string[] studentNames =
        {
            "Shreebisha Shrestha",
            "Dinesh Karki",
            "Aayush Sharma",
            "Priya Thapa",
            "Suman Rai"
        };

        Console.WriteLine("\nStudent Names:");

        foreach (string name in studentNames)
        {
            Console.WriteLine(name);
        }

        string selectedName = studentNames[0];

        Console.WriteLine("\nString Operations:");
        Console.WriteLine($"Original String: {selectedName}");
        Console.WriteLine($"Uppercase: {selectedName.ToUpper()}");
        Console.WriteLine($"String Length: {selectedName.Length}");
        Console.WriteLine(
            $"After Replacement: {selectedName.Replace("Shreebisha", "Bisha")}"
        );

        // Creating a Student object
        Student student = new Student(
            "Shreebisha Shrestha",
            21,
            80010951,
            "BSc. CSIT"
        );

        // Task 2: Inheritance
        Console.WriteLine("\n\nTASK 2: INHERITANCE");
        Console.WriteLine("===================");

        Console.WriteLine($"Name: {student.Name}");
        Console.WriteLine($"Age: {student.Age}");
        Console.WriteLine($"Student ID: {student.StudentId}");
        Console.WriteLine($"Faculty: {student.Faculty}");

        // Task 3: Method Overriding
        Console.WriteLine("\n\nTASK 3: METHOD OVERRIDING");
        Console.WriteLine("=========================");

        student.DisplayInfo();

        // Task 4: Runtime Polymorphism
        Console.WriteLine("\n\nTASK 4: RUNTIME POLYMORPHISM");
        Console.WriteLine("============================");

        Person[] people =
        {
            new Student(
                "Shreebisha Shrestha",
                21,
                80010951,
                "BSc. CSIT"
            ),

            new Teacher(
                "Dinesh Karki",
                35,
                101,
                "Net-Centric Computing"
            )
        };

        foreach (Person person in people)
        {
            Console.WriteLine();
            person.DisplayInfo();
        }

        // Task 5: Interface
        Console.WriteLine("\n\nTASK 5: INTERFACE");
        Console.WriteLine("=================");

        IDisplay display = student;
        display.ShowDetails();

        Console.WriteLine("\n\nAll Lab 2 tasks completed successfully.");
    }
}