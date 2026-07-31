using System;

// Interface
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

    // Virtual method
    public virtual void DisplayInfo()
    {
        Console.WriteLine($"Name: {Name}, Age: {Age}");
    }
}

// Derived Student class
class Student : Person, IDisplay
{
    public int StudentId { get; set; }

    public Student(int studentId, string name, int age)
        : base(name, age)
    {
        StudentId = studentId;
    }

    // Method overriding
    public override void DisplayInfo()
    {
        Console.WriteLine(
            $"Student ID: {StudentId}, Name: {Name}, Age: {Age}"
        );
    }

    // Interface implementation
    public void ShowDetails()
    {
        Console.WriteLine(
            $"Student Details: {StudentId}, {Name}, {Age}"
        );
    }
}

// Another derived class
class Teacher : Person
{
    public string Department { get; set; }

    public Teacher(string name, int age, string department)
        : base(name, age)
    {
        Department = department;
    }

    public override void DisplayInfo()
    {
        Console.WriteLine(
            $"Teacher Name: {Name}, Age: {Age}, Department: {Department}"
        );
    }
}

class Program
{
    static void Main(string[] args)
    {
        // Task 1: Arrays and strings
        string[] studentNames =
        {
            "Ram",
            "Sita",
            "Hari",
            "Nisha",
            "Kiran"
        };

        Console.WriteLine("----- Student Names -----");

        foreach (string studentName in studentNames)
        {
            Console.WriteLine(studentName);
        }

        string name = studentNames[0];
        string sentence = "Ram is a student.";

        Console.WriteLine("\n----- String Operations -----");
        Console.WriteLine("Uppercase: " + name.ToUpper());
        Console.WriteLine("Length: " + name.Length);
        Console.WriteLine(
            "Replace: " + sentence.Replace("student", "learner")
        );

        // Task 2 and 3: Inheritance and method overriding
        Student student = new Student(101, "Sita", 20);

        Console.WriteLine("\n----- Inheritance and Overriding -----");
        student.DisplayInfo();

        // Task 4: Runtime polymorphism
        Person[] people =
        {
            new Student(102, "Hari", 21),
            new Teacher("Mr. Sharma", 40, "Computer Science")
        };

        Console.WriteLine("\n----- Runtime Polymorphism -----");

        foreach (Person person in people)
        {
            person.DisplayInfo();
        }

        // Task 5: Interface
        IDisplay display = student;

        Console.WriteLine("\n----- Interface Implementation -----");
        display.ShowDetails();

        Console.ReadKey();
    }
}