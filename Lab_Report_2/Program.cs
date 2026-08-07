using System;

interface IDisplay
{
    void ShowDetails();
}

class Person
{
    public string Name;
    public int Age;

    public virtual void DisplayInfo()
    {
        Console.WriteLine("Person");
        Console.WriteLine("Name: " + Name);
        Console.WriteLine("Age: " + Age);
    }
}

class Student : Person, IDisplay
{
    public int RollNo;

    public override void DisplayInfo()
    {
        Console.WriteLine("Student");
        Console.WriteLine("Name: " + Name);
        Console.WriteLine("Age: " + Age);
        Console.WriteLine("Roll No: " + RollNo);
    }

    public void ShowDetails()
    {
        Console.WriteLine("Interface Method");
        Console.WriteLine("Name: " + Name);
        Console.WriteLine("Age: " + Age);
        Console.WriteLine("Roll No: " + RollNo);
    }
}

class Teacher : Person
{
    public string Subject;

    public override void DisplayInfo()
    {
        Console.WriteLine("Teacher");
        Console.WriteLine("Name: " + Name);
        Console.WriteLine("Age: " + Age);
        Console.WriteLine("Subject: " + Subject);
    }
}

class Program
{
    static void Main(string[] args)
    {
        // Task 1
        string[] students = { "Ram", "Shyam", "Hari", "Sita", "Gita" };

        Console.WriteLine("Student Names:");
        foreach (string name in students)
        {
            Console.WriteLine(name);
        }

        string text = "Tribhuvan University";
        Console.WriteLine("\nString Operations");
        Console.WriteLine(text.ToUpper());
        Console.WriteLine("Length: " + text.Length);
        Console.WriteLine(text.Replace("University", "Uni"));

        Console.WriteLine("\nInheritance and Method Overriding");

        Student s = new Student();
        s.Name = "Ram";
        s.Age = 20;
        s.RollNo = 1;
        s.DisplayInfo();

        Console.WriteLine("\nRuntime Polymorphism");

        Person[] persons = new Person[2];
        persons[0] = s;
        persons[1] = new Teacher()
        {
            Name = "Hari Sir",
            Age = 40,
            Subject = "Computer Science"
        };

        foreach (Person p in persons)
        {
            p.DisplayInfo();
            Console.WriteLine();
        }

        Console.WriteLine("Interface");

        s.ShowDetails();

        Console.ReadKey();
    }
}