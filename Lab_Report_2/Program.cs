using System;

interface IDisplay
{
    void ShowDetails();
}

class Person
{
    public string Name;
    public int Age;

    public Person(string name, int age)
    {
        Name = name;
        Age = age;
    }

    public virtual void DisplayInfo()
    {
        Console.WriteLine("Name : " + Name);
        Console.WriteLine("Age  : " + Age);
    }
}

class Student : Person, IDisplay
{
    public int RollNo;

    public Student(string name, int age, int rollNo)
        : base(name, age)
    {
        RollNo = rollNo;
    }

    public override void DisplayInfo()
    {
        Console.WriteLine("Student Details");
        Console.WriteLine("Name    : " + Name);
        Console.WriteLine("Age     : " + Age);
        Console.WriteLine("Roll No : " + RollNo);
    }

    public void ShowDetails()
    {
        Console.WriteLine("Showing Details Using Interface");
        Console.WriteLine(Name + " (" + RollNo + ")");
    }
}

class Teacher : Person
{
    public string Subject;

    public Teacher(string name, int age, string subject)
        : base(name, age)
    {
        Subject = subject;
    }

    public override void DisplayInfo()
    {
        Console.WriteLine("Teacher Details");
        Console.WriteLine("Name    : " + Name);
        Console.WriteLine("Age     : " + Age);
        Console.WriteLine("Subject : " + Subject);
    }
}

class Program
{
    static void Main(string[] args)
    {
        // Task 1 - Array
        string[] names = { "Saurav", "Anish", "Sita", "Hari", "Ramesh" };

        Console.WriteLine("Student Names");
        foreach (string n in names)
        {
            Console.WriteLine(n);
        }

        // String Operations
        Console.WriteLine();

        string str = "Student Management System";

        Console.WriteLine("Original : " + str);
        Console.WriteLine("Upper    : " + str.ToUpper());
        Console.WriteLine("Length   : " + str.Length);
        Console.WriteLine("Replace  : " + str.Replace("Student", "College"));

        // Inheritance and Overriding
        Console.WriteLine();

        Student s = new Student("Saurav", 21, 101);
        s.DisplayInfo();

        // Runtime Polymorphism
        Console.WriteLine();

        Person[] people = new Person[2];
        people[0] = new Student("Anish", 20, 102);
        people[1] = new Teacher("Ram Sharma", 42, "Computer");

        foreach (Person p in people)
        {
            Console.WriteLine();
            p.DisplayInfo();
        }

        // Interface
        Console.WriteLine();

        IDisplay d = new Student("Sita", 19, 103);
        d.ShowDetails();
    }
}