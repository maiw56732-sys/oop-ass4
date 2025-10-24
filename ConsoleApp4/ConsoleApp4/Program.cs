using System;

class Employee
{
    public virtual void Work()
    {
        Console.WriteLine("Employee is working");
    }
}

class Manager : Employee
{
    public override void Work()
    {
        base.Work();
        Console.WriteLine("Manager is managing");
    }
}

class Program
{
    static void Main()
    {
        Manager m = new Manager();
        m.Work();
    }
}
