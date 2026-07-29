using System;

namespace StudentManagementSystem
{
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

        public Person(string name, int age)
        {
            Name = name;
            Age = age;
        }

        public virtual void DisplayInfo()
        {
            Console.WriteLine($"Name: {Name}");
            Console.WriteLine($"Age : {Age}");
        }
    }

    // Derived Class - Student
    class Student : Person, IDisplay
    {
        public string StudentId { get; set; }

        public Student(string id, string name, int age)
            : base(name, age)
        {
            StudentId = id;
        }

        public override void DisplayInfo()
        {
            Console.WriteLine("Student Information");
            Console.WriteLine($"Student ID : {StudentId}");
            Console.WriteLine($"Name       : {Name}");
            Console.WriteLine($"Age        : {Age}");
        }

        public void ShowDetails()
        {
            Console.WriteLine("Interface Output");
            Console.WriteLine($"Student ID : {StudentId}");
            Console.WriteLine($"Name       : {Name}");
            Console.WriteLine($"Age        : {Age}");
        }
    }

    // Derived Class - Teacher
    class Teacher : Person
    {
        public string Subject { get; set; }

        public Teacher(string name, int age, string subject)
            : base(name, age)
        {
            Subject = subject;
        }

        public override void DisplayInfo()
        {
            Console.WriteLine("Teacher Information");
            Console.WriteLine($"Name    : {Name}");
            Console.WriteLine($"Age     : {Age}");
            Console.WriteLine($"Subject : {Subject}");
        }
    }

    class Program
    {
        static void Main(string[] args)
        {
            // Task 1: Arrays and Strings
            Console.WriteLine("===== Task 1: Arrays and Strings =====");

            string[] students =
            {
                "Alice",
                "Bob",
                "Charlie",
                "David",
                "Emma"
            };

            Console.WriteLine("Student Names:");

            foreach (string student in students)
            {
                Console.WriteLine(student);
            }

            Console.WriteLine("\nString Operations:");

            string text = "Student Management System";

            Console.WriteLine("Original  : " + text);
            Console.WriteLine("Uppercase : " + text.ToUpper());
            Console.WriteLine("Length    : " + text.Length);
            Console.WriteLine("Replace   : " + text.Replace("Student", "College"));

            // Task 2 & 3: Inheritance and Overriding
            Console.WriteLine("\n===== Task 2 & 3 =====");

            Student student1 = new Student("S101", "Alice", 20);
            student1.DisplayInfo();

            // Task 4: Runtime Polymorphism
            Console.WriteLine("\n===== Task 4: Polymorphism =====");

            Person[] people =
            {
                new Student("S102", "Bob", 21),
                new Teacher("Mr. John", 40, "Programming")
            };

            foreach (Person person in people)
            {
                person.DisplayInfo();
                Console.WriteLine();
            }

            // Task 5: Interface
            Console.WriteLine("===== Task 5: Interface =====");

            IDisplay display = student1;
            display.ShowDetails();

            Console.WriteLine("\nPress any key to exit...");
            Console.ReadKey();
        }
    }
}
