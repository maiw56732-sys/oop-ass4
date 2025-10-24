using System;

class Rectangle
{
    int width;
    int height;

    public Rectangle() { width = 0; height = 0; }
    public Rectangle(int w, int h) { width = w; height = h; }
    public Rectangle(int v) { width = v; height = v; }

    public void Display()
    {
        Console.WriteLine($"Width: {width}, Height: {height}");
    }
}

class Program
{
    static void Main()
    {
        Rectangle r1 = new Rectangle();
        Rectangle r2 = new Rectangle(5, 10);
        Rectangle r3 = new Rectangle(7);
        r1.Display();
        r2.Display();
        r3.Display();
    }
}
