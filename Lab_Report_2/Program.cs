using System;


interface IDisplay
{
    void ShowDetails();
}


class Person
{
    // Properties inherited by derived classes
    public string? Name { get; set; }
    public int Age { get; set; }

    // Virtual method to be overridden
    public virtual void DisplayInfo()
    {
        Console.WriteLine("Person Information");
        Console.WriteLine("Name : " + Name);
        Console.WriteLine("Age  : " + Age);
    }
}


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


class Teacher : Person
{
    public override void DisplayInfo()
    {
        Console.WriteLine("Teacher Information");
        Console.WriteLine("Name : " + Name);
        Console.WriteLine("Age  : " + Age);
    }
}


class Program
{
    static void Main(string[] args)
    {
        

        Console.WriteLine("===== STUDENT MANAGEMENT SYSTEM =====\n");


        Console.WriteLine("----- Task 1: Arrays and Strings -----\n");

        // Array of student names
        string[] students =
        {
            "Ram",
            "Sita",
            "Hari",
            "Gita",
            "Gayatri"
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



        

        Console.WriteLine("\n----- Task 2: Inheritance -----\n");

        Student student1 = new Student();

        student1.Name = "Gayatri";
        student1.Age = 20;

        student1.DisplayInfo();



        

        Console.WriteLine("\n----- Task 3: Method Overriding -----\n");

        student1.DisplayInfo();



        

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



        

        Console.WriteLine("\n----- Task 5: Interfaces -----\n");

        IDisplay display = new Student()
        {
            Name = "Sita",
            Age = 19
        };

        display.ShowDetails();




        Console.WriteLine("\nProgram Executed Successfully.");

        Console.ReadKey();
    }
}