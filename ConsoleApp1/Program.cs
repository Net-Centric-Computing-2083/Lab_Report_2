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
            Console.WriteLine("Person Information");
            Console.WriteLine("Name : " + Name);
            Console.WriteLine("Age  : " + Age);
        }
    }

    // Student Class

    class Student : Person, IDisplay
    {
        public string Faculty { get; set; }

        // Method Overriding
        public override void DisplayInfo()
        {
            Console.WriteLine("Student Information");
            Console.WriteLine("Name    : " + Name);
            Console.WriteLine("Age     : " + Age);
            Console.WriteLine("Faculty : " + Faculty);
        }

        // Interface Method

        public void ShowDetails()
        {
            Console.WriteLine("Student Details (Interface)");
            Console.WriteLine("Name    : " + Name);
            Console.WriteLine("Age     : " + Age);
            Console.WriteLine("Faculty : " + Faculty);
        }
    }

    // Teacher Class

    class Teacher : Person
    {
        public string Subject { get; set; }

        public override void DisplayInfo()
        {
            Console.WriteLine("Teacher Information");
            Console.WriteLine("Name    : " + Name);
            Console.WriteLine("Age     : " + Age);
            Console.WriteLine("Subject : " + Subject);
        }
    }

    class Program
    {
        static void Main(string[] args)
        {
            Console.WriteLine("========================================");
            Console.WriteLine(" STUDENT MANAGEMENT SYSTEM");
            Console.WriteLine("========================================");

            // Task 1 : Arrays and Strings

            Console.WriteLine("\nTASK 1 : Arrays and Strings");

            string[] studentNames =
            {
                "Binit",
                "Alkesh",
                "Prine",
                "Suman",
                "Aayush"
            };

            Console.WriteLine("\nStudent Names:");

            foreach (string name in studentNames)
            {
                Console.WriteLine(name);
            }

            string message = "Welcome to Student Management System";

            Console.WriteLine("\nOriginal String : " + message);

            Console.WriteLine("Uppercase       : " + message.ToUpper());

            Console.WriteLine("Length          : " + message.Length);

            Console.WriteLine("Replace Word    : "
                + message.Replace("Student", "College"));

            // Task 2 : Inheritance

            Console.WriteLine("\n========================================");
            Console.WriteLine("TASK 2 : Inheritance");
            Console.WriteLine("========================================");

            Student student = new Student();

            student.Name = "Binit Kumar Singh";
            student.Age = 21;
            student.Faculty = "BSc CSIT";

            student.DisplayInfo();

            
            // Task 3 : Method Overriding

            Console.WriteLine("\n========================================");
            Console.WriteLine("TASK 3 : Method Overriding");
            Console.WriteLine("========================================");

            Person p = new Student
            {
                Name = "Alkesh Chaudhary",
                Age = 22,
                Faculty = "BSc CSIT"
            };

            p.DisplayInfo();

            // Task 4 : Runtime Polymorphism

            Console.WriteLine("\n========================================");
            Console.WriteLine("TASK 4 : Runtime Polymorphism");
            Console.WriteLine("========================================");

            Person[] people = new Person[2];

            people[0] = new Student
            {
                Name = "Prine Upadhaya",
                Age = 21,
                Faculty = "BSc CSIT"
            };

            people[1] = new Teacher
            {
                Name = "Mr. Sharma",
                Age = 40,
                Subject = "Object-Oriented Programming"
            };

            foreach (Person person in people)
            {
                Console.WriteLine();
                person.DisplayInfo();
            }

            // Task 5 : Interface

            Console.WriteLine("\n========================================");
            Console.WriteLine("TASK 5 : Interface");
            Console.WriteLine("========================================");

            IDisplay display = new Student
            {
                Name = "Aayush",
                Age = 20,
                Faculty = "BSc CSIT"
            };

            display.ShowDetails();

            Console.WriteLine("\n========================================");
            Console.WriteLine("All Tasks Completed Successfully.");
            Console.WriteLine("========================================");

            Console.ReadKey();
        }
    }
}