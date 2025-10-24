using System;

class BaseClass
{
    public virtual void DisplayMessage()
    {
        Console.WriteLine("Message from BaseClass");
    }
}

class DerivedClass1 : BaseClass
{
    public override void DisplayMessage()
    {
        Console.WriteLine("Message from DerivedClass1 (override)");
    }
}

class DerivedClass2 : BaseClass
{
    public new void DisplayMessage()
    {
        Console.WriteLine("Message from DerivedClass2 (new)");
    }
}

class Program
{
    static void Main()
    {
        BaseClass b1 = new DerivedClass1();
        b1.DisplayMessage();
        BaseClass b2 = new DerivedClass2();
        b2.DisplayMessage();
        DerivedClass2 d2 = new DerivedClass2();
        d2.DisplayMessage();
    }
}
