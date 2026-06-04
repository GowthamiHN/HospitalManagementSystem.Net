namespace HospitalManagementSystem.Net
{
    // Abstraction & Inheritance: Abstract Base Class
    public abstract class Person
    {
        // Encapsulation: Fields are private, exposed securely via properties
        private int id;
        private string name;

        public int Id
        {
            get { return id; }
        }

        public string Name
        {
            get { return name; }
        }

        // Constructor
        public Person(int id, string name)
        {
            this.id = id;
            this.name = name;
        }

        // Virtual method to get basic details common to all people
        public virtual string GetDetails()
        {
            return $"ID: {id}, Name: {name}";
        }

        // Polymorphism & Abstraction: Abstract method to be implemented by child classes
        public abstract void PerformDuty();
    }

    // Inheritance: Doctor inherits from Person
    public class Doctor : Person
    {
        public string Department { get; set; }

        public Doctor(int id, string name, string department) : base(id, name)
        {
            this.Department = department;
        }

        public override string GetDetails()
        {
            return $"{base.GetDetails()}, Department: {Department}";
        }

        // Polymorphism: Custom implementation of PerformDuty
        public override void PerformDuty()
        {
            Console.WriteLine($"Doctor {Name} is treating patients.");
        }
    }

    // Inheritance: Nurse inherits from Person
    public class Nurse : Person
    {
        public string Department { get; set; }

        public Nurse(int id, string name, string department) : base(id, name)
        {
            this.Department = department;
        }

        public override string GetDetails()
        {
            return $"{base.GetDetails()}, Department: {Department}";
        }

        // Polymorphism: Custom implementation of PerformDuty
        public override void PerformDuty()
        {
            Console.WriteLine($"Nurse {Name} is assisting doctors.");
        }
    }

    // Inheritance: Patient inherits from Person
    public class Patient : Person
    {
        // Encapsulation: Private patient records (Disease is kept restricted)
        private string disease;

        public Patient(int id, string name, string disease) : base(id, name)
        {
            this.disease = disease;
        }

        // Getter for disease if it ever needs to be viewed securely inside the system
        public string Disease
        {
            get { return disease; }
        }

        public override string GetDetails()
        {
            return $"{base.GetDetails()}, Diagnosed With: {disease}";
        }

        // Polymorphism: Custom implementation of PerformDuty
        public override void PerformDuty()
        {
            Console.WriteLine($"Patient {Name} is receiving treatment.");
        }
    }

    // Main execution workflow
    class Program
    {
        static void Main(string[] args)
        {
            // Activity Task 4: Store all objects in a List of type Person
            List<Person> hospitalStaffAndPatients = new List<Person>()
            {
                new Doctor(101, "Krishna", "Cardiology"),
                new Nurse(102, "Ravi", "Pediatrics"),
                new Patient(103, "Anu", "Viral Fever")
            };

            // Activity Task 5: Display details using a foreach loop (Demonstrating Polymorphism)
            foreach (Person person in hospitalStaffAndPatients)
            {
                person.PerformDuty();
            }
        }
    }
}