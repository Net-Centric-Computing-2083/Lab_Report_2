using System;

//=====================================================
// Interface: Defines a common operation for displaying
// information.
//=====================================================
interface IDisplay
{
    void ShowDetails();
}

//=====================================================
// Base Class: Person
//=====================================================
class Person
{
    // Properties inherited by derived classes
    public string Name { get; set; }
    public int Age { get; set; }

    // Virtual method to be overridden
    public virtual void DisplayInfo()
    {
        Console.WriteLine("Person Information");
        Console.WriteLine("Name : " + Name);
        Console.WriteLine("Age  : " + Age);
    }
}

//=====================================================
// Derived Class: Student
// Inherits Person and implements IDisplay
//=====================================================
class Student : Person, IDisplay
{
    // Method Overriding
    public override void DisplayInfo()
    {
        Console.WriteLine("Student Information");
        Console.WriteLine("Name : " + Name);
        Console.WriteLine("Age  : " + Age);
    }

    // Interface Method
    public void ShowDetails()
    {
        Console.WriteLine("\nDisplaying Student Details using Interface:");
        DisplayInfo();
    }
}

//=====================================================
// Another Derived Class: Teacher
// Used to demonstrate Runtime Polymorphism
//=====================================================
class Teacher : Person
{
    public override void DisplayInfo()
    {
        Console.WriteLine("Teacher Information");
        Console.WriteLine("Name : " + Name);
        Console.WriteLine("Age  : " + Age);
    }
}

//=====================================================
// Main Program
//=====================================================
class Program
{
    static void Main(string[] args)
    {
        //=================================================
        // SCENARIO:
        // Student Management System
        //=================================================

        Console.WriteLine("===== STUDENT MANAGEMENT SYSTEM =====\n");

        //=================================================
        // Task 1: Arrays and Strings
        // Store multiple student names using an array.
        // Display all student names.
        // Perform string operations.
        //=================================================

        Console.WriteLine("----- Task 1: Arrays and Strings -----\n");

        // Array of student names
        string[] students =
        {
            "Ram",
            "Sita",
            "Hari",
            "Gita",
            "Aadarsha"
        };

        Console.WriteLine("Student Names:");

        // Display names using loop
        foreach (string student in students)
        {
            Console.WriteLine(student);
        }

        Console.WriteLine();

        // String operations
        string message = "Student Management System";

        Console.WriteLine("Original String : " + message);
        Console.WriteLine("Uppercase       : " + message.ToUpper());
        Console.WriteLine("Length          : " + message.Length);
        Console.WriteLine("Replace         : " +
                          message.Replace("Student", "College"));



        //=================================================
        // Task 2: Inheritance
        // Create Student object from Person class.
        //=================================================

        Console.WriteLine("\n----- Task 2: Inheritance -----\n");

        Student student1 = new Student();

        student1.Name = "Aadarsha";
        student1.Age = 21;

        student1.DisplayInfo();



        //=================================================
        // Task 3: Method Overriding
        // DisplayInfo() of Student overrides Person.
        //=================================================

        Console.WriteLine("\n----- Task 3: Method Overriding -----\n");

        student1.DisplayInfo();



        //=================================================
        // Task 4: Runtime Polymorphism
        // Base class reference referring to derived objects.
        //=================================================

        Console.WriteLine("\n----- Task 4: Runtime Polymorphism -----\n");

        Person p1 = new Student()
        {
            Name = "Ramesh",
            Age = 21
        };

        Person p2 = new Teacher()
        {
            Name = "Mr. Sharma",
            Age = 40
        };

        // Calls Student's overridden method
        p1.DisplayInfo();

        Console.WriteLine();

        // Calls Teacher's overridden method
        p2.DisplayInfo();



        //=================================================
        // Task 5: Interfaces
        // Display information using interface.
        //=================================================

        Console.WriteLine("\n----- Task 5: Interfaces -----\n");

        IDisplay display = new Student()
        {
            Name = "Sita",
            Age = 19
        };

        display.ShowDetails();

         

        //=================================================
        // End of Program
        //=================================================

        Console.WriteLine("\nProgram Executed Successfully.");

        Console.ReadKey();
    }
}