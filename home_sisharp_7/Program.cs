using System;

class Program
{
    static void Main()
    {
        Worker[] workers = new Worker[5];

        try
        {
            for (int i = 0; i < 5; i++)
            {
                Console.WriteLine($"\nWorker {i + 1}");

                workers[i] = new Worker();

                Console.Write("Surname and initials: ");
                workers[i].Name = Console.ReadLine();

                Console.Write("Age: ");
                workers[i].Age = int.Parse(Console.ReadLine());

                Console.Write("Salary: ");
                workers[i].Salary = double.Parse(Console.ReadLine());

                Console.Write("Hire date (yyyy-mm-dd): ");
                workers[i].HireDate = DateTime.Parse(Console.ReadLine());
            }

            // sort by name
            Array.Sort(workers, (a, b) => a.Name.CompareTo(b.Name));

            Console.Write("\nEnter minimum experience (years): ");
            int years = int.Parse(Console.ReadLine());

            Console.WriteLine("\nWorkers with experience more than " + years + " years:");
            foreach (Worker w in workers)
            {
                if ((DateTime.Now.Year - w.HireDate.Year) > years)
                    Console.WriteLine(w.Name);
            }
        }
        catch (Exception ex)
        {
            Console.WriteLine("Error: " + ex.Message);
        }
    }
}

class Worker
{
    private string name;
    private int age;
    private double salary;
    private DateTime hireDate;

    public string Name
    {
        get => name;
        set
        {
            if (string.IsNullOrEmpty(value))
                throw new Exception("Name is incorrect");
            name = value;
        }
    }

    public int Age
    {
        get => age;
        set
        {
            if (value < 18)
                throw new Exception("Age must be 18+");
            age = value;
        }
    }

    public double Salary
    {
        get => salary;
        set
        {
            if (value < 0)
                throw new Exception("Salary cannot be negative");
            salary = value;
        }
    }

    public DateTime HireDate
    {
        get => hireDate;
        set
        {
            if (value > DateTime.Now)
                throw new Exception("Hire date is incorrect");
            hireDate = value;
        }
    }
}
