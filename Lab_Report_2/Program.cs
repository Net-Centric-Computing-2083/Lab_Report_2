using lab2;

namespace lab2
{
    interface IDisplay
    {
        void ShowDetails();
    }
    class Person
    {
        public string? Name { get; set; } 
        public int Age { get; set; }

        public Person(string name, int age)
        {
            Name = name;
            Age = age;
        }

        public virtual void DisplayInfo()
        {
            Console.WriteLine($"Name: {Name}, Age: {Age}");
        }
    }

    class Student : Person, IDisplay
    {
        public int StudentId { get; set; }
        public double Marks { get; set; }

        public Student(int id, string name, int age, double marks) : base(name, age)
        {
            StudentId = id;
            Marks = marks;
        }
        public override void DisplayInfo()
        {
            Console.WriteLine($"[Student] ID: {StudentId}, Name: {Name}, Age: {Age}, Marks: {Marks}");
        }

        public void ShowDetails()
        {
            Console.WriteLine($"[IDisplay] Student: {Name}, Marks: {Marks}, Status: {(Marks >= 40 ? "Pass" : "Fail")}");
        }
    }
    class Teacher : Person
    {
        public string Subject { get; set; } = string.Empty;

        public Teacher(string name, int age, string subject) : base(name, age)
        {
            Subject = subject;
        }

        public override void DisplayInfo()
        {
            Console.WriteLine($"[Teacher] Name: {Name}, Age: {Age}, Subject: {Subject}");
        }
    }
    
}
class Program
{
    static void Main(string[] args)
    {
        Console.WriteLine("===== TASK 1: Arrays and Strings =====");

        string[] studentNames = { "Bigyan", "Ram", "Sita", "Hari", "Gita" };

        foreach (string name in studentNames)
            Console.WriteLine(name);

        string sample = studentNames[0];
        Console.WriteLine($"\nOriginal  : {sample}");
        Console.WriteLine($"Uppercase : {sample.ToUpper()}");
        Console.WriteLine($"Length    : {sample.Length}");
        Console.WriteLine($"Replaced  : {sample.Replace("Bigyan", "Arjun")}");


        // --------------------
        // TASK 2 — Inheritance
        // --------------------
        Console.WriteLine("\n===== TASK 2: Inheritance =====");

        Student s1 = new Student(1, "Bigyan", 20, 85);
        Console.WriteLine($"Name: {s1.Name}, Age: {s1.Age}, Marks: {s1.Marks}");

        // --------------------
        // TASK 3 — Method Overriding
        // --------------------
        Console.WriteLine("\n===== TASK 3: Method Overriding =====");

        Person p = new Person("Generic Person", 30);
        p.DisplayInfo();

        Student s2 = new Student(2, "Ram", 22, 35);
        s2.DisplayInfo();

        // --------------------
        // TASK 4 — Polymorphism
        // --------------------
        Console.WriteLine("\n===== TASK 4: Polymorphism =====");

        Person[] people = {
    new Student(1, "Bigyan",  20, 85),
    new Student(2, "Ram",     22, 35),
    new Teacher("Mr. Sharma", 45, "Mathematics"),
    new Teacher("Ms. Thapa",  38, "Science"),
};

        foreach (Person person in people)
            person.DisplayInfo();

        // --------------------
        // TASK 5 — Interface
        // --------------------
        Console.WriteLine("\n===== TASK 5: Interface =====");

        IDisplay d1 = new Student(1, "Bigyan", 20, 85);
        IDisplay d2 = new Student(2, "Sita", 19, 72);

        d1.ShowDetails();
        d2.ShowDetails();
    }
}