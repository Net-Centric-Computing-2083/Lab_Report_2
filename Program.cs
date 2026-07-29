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
        
        Console.WriteLine("Person Information");
        Console.WriteLine("Name: " + Name);
        Console.WriteLine("Age: " + Age);
    }
}

// Derived Class Student
//Derived Class Student
class Student : Person, IDisplay
{
    public string Faculty { get; set; }

    public override void DisplayInfo()
    {
        Console.WriteLine("\nStudent Information");
        Console.WriteLine("Name: " + Name);
        Console.WriteLine("Age: " + Age);
        Console.WriteLine("Faculty: " + Faculty);
    }

    public void ShowDetails()
    {
        Console.WriteLine("\nDisplaying through Interface");
        Console.WriteLine("Name: " + Name);
        Console.WriteLine("Age: " + Age);
        Console.WriteLine("Faculty: " + Faculty);
    }
}

// Another Derived Class
class Teacher : Person
{
    public string Subject { get; set; }

    public override void DisplayInfo()
    {
        Console.WriteLine("\nTeacher Information");
        Console.WriteLine("Name: " + Name);
        Console.WriteLine("Age: " + Age);
        Console.WriteLine("Subject: " + Subject);
    }
}

class Program
{
    static void Main()
    {
        // Task 1: Arrays and Strings
        string[] students =
        {
            "Jubin",
            "Sita",
            "Hari",
            "Gita",
            "Shyam"
        };

        Console.WriteLine("Student Names:");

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
        Student std = new Student
        {
            Name = "Jubin Basnet",
            Age = 21,
            Faculty = "BSc CSIT"
        };

        Console.WriteLine("\nInheritance and Method Overriding");
        std.DisplayInfo();

        // Task 4: Polymorphism
        Person[] persons = new Person[2];

        persons[0] = std;

        persons[1] = new Teacher
        {
            Name = "Mr. Sharma",
            Age = 40,
            Subject = "Computer Science"
        };

        Console.WriteLine("\nRuntime Polymorphism");

        foreach (Person p in persons)
        {
            p.DisplayInfo();
        }

        // Task 5: Interface
        Console.WriteLine("\nInterface Demonstration");

        IDisplay display = std;
        display.ShowDetails();
    }
}