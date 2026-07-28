
using System;

interface IDisplay
{
    void ShowDetails();
}

class Person
{
    public string Name { get; set; } = "" ;
    public int Age { get; set; }

    public virtual void DisplayInfo()
    {
        Console.WriteLine("Person Information");
        Console.WriteLine("Name: " + Name);
        Console.WriteLine("Age: " + Age);
    }
}

class Student : Person, IDisplay
{
    public int RollNo { get; set; }

    public override void DisplayInfo()
    {
        Console.WriteLine("Student Information");
        Console.WriteLine("Name: " + Name);
        Console.WriteLine("Age: " + Age);
        Console.WriteLine("Roll No: " + RollNo);
    }

    public void ShowDetails()
    {
        Console.WriteLine("Student Details (Interface)");
        Console.WriteLine("Name: " + Name);
        Console.WriteLine("Age: " + Age);
        Console.WriteLine("Roll No: " + RollNo);
    }
}

class Teacher : Person
{
    public string Subject { get; set; } = "" ;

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
        // Task 1: Arrays and Strings
        Console.WriteLine("Student Names:");

        string[] students = {
            "Ram",
            "Sita",
            "Hari",
            "Gita",
            "Shyam"
        };

        foreach (string s in students)
        {
            Console.WriteLine(s);
        }

        string text = "Student Management System";

        Console.WriteLine("\nString Operations");
        Console.WriteLine("Original: " + text);
        Console.WriteLine("Uppercase: " + text.ToUpper());
        Console.WriteLine("Length: " + text.Length);
        Console.WriteLine("Replace: " + text.Replace("Student", "College"));

        // Task 2 & 3
        Console.WriteLine("\nInheritance and Method Overriding");

        Student stu = new Student
        {
            Name = "Jhon",
            Age = 22,
            RollNo = 101
        };

        stu.DisplayInfo();

        // Task 4: Runtime Polymorphism
        Console.WriteLine("\nRuntime Polymorphism");

        Person[] people = new Person[2];

        people[0] = new Student
        {
            Name = "Aayush",
            Age = 21,
            RollNo = 102
        };

        people[1] = new Teacher
        {
            Name = "Mr. Sharma",
            Age = 40,
            Subject = "Computer Science"
        };

        foreach (Person p in people)
        {
            p.DisplayInfo();
            Console.WriteLine();
        }

        // Task 5: Interface
        Console.WriteLine("Interface Demonstration");

        IDisplay display = stu;
        display.ShowDetails();
    }
}
