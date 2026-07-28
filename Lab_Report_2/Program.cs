// Interface
interface IDisplay
{
    void ShowDetails();
}

// Base class
class Person
{
    public string Name;
    public int Age;

    public virtual void DisplayInfo()
    {
        Console.WriteLine("Name: " + Name);
        Console.WriteLine("Age: " + Age);
    }
}

// Derived class Student
class Student : Person, IDisplay
{
    public string Course;

    public override void DisplayInfo()
    {
        Console.WriteLine("Student Name: " + Name);
        Console.WriteLine("Age: " + Age);
        Console.WriteLine("Course: " + Course);
    }

    public void ShowDetails()
    {
        Console.WriteLine("Displaying Student Details via Interface:");
        DisplayInfo();
    }
}

// Another derived class Teacher
class Teacher : Person
{
    public string Subject;

    public override void DisplayInfo()
    {
        Console.WriteLine("Teacher Name: " + Name);
        Console.WriteLine("Age: " + Age);
        Console.WriteLine("Subject: " + Subject);
    }
}

class Program
{
    static void Main()
    {
        // Task 1: Arrays and Strings
        string[] students = { "Ram", "Sita", "Hari", "Gita", "Krishna" };

        Console.WriteLine("Student Names:");
        foreach (string s in students)
        {
            Console.WriteLine(s);
        }

        // String operations
        string name = "Ram";
        Console.WriteLine("\nUppercase: " + name.ToUpper());
        Console.WriteLine("Length: " + name.Length);
        Console.WriteLine("Replace: " + name.Replace("Ram", "Shyam"));

        // Task 2 & 3: Inheritance and Method Overriding
        Student s1 = new Student();
        s1.Name = "Nirmit";
        s1.Age = 22;
        s1.Course = "BSC.CSIT";

        Console.WriteLine("\nStudent Information:");
        s1.DisplayInfo();

        // Task 4: Polymorphism
        Person[] people = new Person[2];

        people[0] = new Student { Name = "hari", Age = 19, Course = "BIT" };
        people[1] = new Teacher { Name = "Mr. Sharma", Age = 40, Subject = "Math" };

        Console.WriteLine("\nPolymorphism Demonstration:");
        foreach (Person p in people)
        {
            p.DisplayInfo();
            Console.WriteLine();
        }

        // Task 5: Interface
        IDisplay display = s1;
        Console.WriteLine("\nInterface Demonstration:");
        display.ShowDetails();
    }
}