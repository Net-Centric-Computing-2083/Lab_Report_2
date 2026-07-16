using System;
namespace StudentManagementSystem
{
    interface IDisplay
    {
        void ShowDetails();
    }
    class Person
    {
        public string Name { get; set; }
        public int Age { get; set; }
        public virtual void DisplayInfo()
        {
            Console.WriteLine("Person Name: " + Name);
            Console.WriteLine("Age: " + Age);
        }
    }
    class Student : Person, IDisplay
    {
        public string Faculty { get; set; }
        public override void DisplayInfo()
        {
            Console.WriteLine("Student Name: " + Name);
            Console.WriteLine("Age: " + Age);
            Console.WriteLine("Faculty: " + Faculty);
        }
        public void ShowDetails()
        {
            Console.WriteLine("Student Details (Interface)");
            Console.WriteLine("Name: " + Name);
            Console.WriteLine("Age: " + Age);
            Console.WriteLine("Faculty: " + Faculty);
        }
    }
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
            Console.WriteLine("Student Names");
            string[] students = {
                "Ram Sharma",
                "Sita Karki",
                "Hari Thapa",
                "Gita Rai",
                "Krishna Joshi"
            };
            foreach (string s in students)
            {
                Console.WriteLine(s);
            }
            Console.WriteLine("\n String Operations");
            string text = "Welcome to Student Management System";
            Console.WriteLine("Original : " + text);
            Console.WriteLine("Uppercase: " + text.ToUpper());
            Console.WriteLine("Length   : " + text.Length);
            Console.WriteLine("Replace  : " + text.Replace("Student", "College"));
            Console.WriteLine("\nInheritance & Overriding");
            Student student = new Student()
            {
                Name = "Anil",
                Age = 20,
                Faculty = "BSc CSIT"
            };
            student.DisplayInfo();
            Console.WriteLine("\nRuntime Polymorphism");
            Person[] persons = new Person[2];
            persons[0] = new Student()
            {
                Name = "Ramesh",
                Age = 21,
                Faculty = "BCA"
            };
            persons[1] = new Teacher()
            {
                Name = "Harihar Sharma",
                Age = 40,
                Subject = "Computer Science"
            };
            foreach (Person p in persons)
            {
                p.DisplayInfo();
                Console.WriteLine();
            }
            Console.WriteLine("Interface");
            IDisplay display = new Student()
            {
                Name = "Suman",
                Age = 22,
                Faculty = "BIT"
            };
            display.ShowDetails();
            Console.ReadKey();
        }
    }
}