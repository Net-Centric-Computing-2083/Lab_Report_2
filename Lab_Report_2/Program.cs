using System;

namespace StudentManagementSystem
{
    // Task 5: Interface
    interface IDisplay
    {
        void ShowDetails();
    }

    // Task 2: Base Class
    class Person
    {
        public string Name { get; set; }
        public int Age { get; set; }

        // Task 3: Virtual Method
        public virtual void DisplayInfo()
        {
            Console.WriteLine("Person Name: " + Name);
            Console.WriteLine("Age: " + Age);
        }
    }

    // Derived Class Student
    class Student : Person, IDisplay
    {
        public string Faculty { get; set; }

        // Method Overriding
        public override void DisplayInfo()
        {
            Console.WriteLine("Student Name: " + Name);
            Console.WriteLine("Age: " + Age);
            Console.WriteLine("Roll no: " + Roll no);
        }

        // Interface Method
        public void ShowDetails()
        {
            Console.WriteLine("Student Details (Interface)");
            Console.WriteLine("Name: " + Name);
            Console.WriteLine("Age: " + Age);
            Console.WriteLine("Roll no: " + Roll no);
        }
    }

    // Another Derived Class
    class Teacher : Person
    {
        public string Subject { get; set; }

        public override void DisplayInfo()
        {
            Console.WriteLine("Teacher Name: " + Name);
            Console.WriteLine("Age: " + Age);
            Console.WriteLine("Subject: " + Subject);
        }
    }

    class Program
    {
        static void Main(string[] args)
        {
            
            // Task 1: Arrays and Strings
            
            Console.WriteLine("=== Student Names ===");

            string[] students = { "Ashna 80010917", "Jennie", "Rose", "Jisoo", "Lisa" };

            foreach (string name in students)
            {
                Console.WriteLine(name);
            }

            Console.WriteLine("\n=== String Operations ===");

            string text = "Student Management System";

            Console.WriteLine("Original: " + text);
            Console.WriteLine("Uppercase: " + text.ToUpper());
            Console.WriteLine("Length: " + text.Length);
            Console.WriteLine("Replace: " + text.Replace("Student", "College"));

            
            // Task 2 & 3: Inheritance and Overriding
            
            Console.WriteLine("\n=== Inheritance & Method Overriding ===");

            Student s = new Student
            {
                Name = "Ashna 80010917",
                Age = 21,
                Roll no = 5
            };

            s.DisplayInfo();

            
            // Task 4: Runtime Polymorphism
            
            Console.WriteLine("\n=== Runtime Polymorphism ===");

            Person[] people = new Person[2];

            people[0] = new Student
            {
                Name = "Kimmy",
                Age = 19,
                Roll no = 2
            };

            people[1] = new Teacher
            {
                Name = "Mr. Shrestha",
                Age = 40,
                Subject = "Computer Science"
            };

            foreach (Person p in people)
            {
                p.DisplayInfo();
                Console.WriteLine();
            }

            
            // Task 5: Interface
            
            Console.WriteLine("=== Interface Demonstration ===");

            IDisplay display = s;
            display.ShowDetails();

            Console.ReadKey();
        }
    }
}
