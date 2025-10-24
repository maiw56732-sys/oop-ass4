using System;

class Duration
{
    public int Hours { get; set; }
    public int Minutes { get; set; }
    public int Seconds { get; set; }

    public Duration(int h, int m, int s)
    {
        Hours = h; Minutes = m; Seconds = s;
    }

    public Duration(int totalSeconds)
    {
        Hours = totalSeconds / 3600;
        totalSeconds %= 3600;
        Minutes = totalSeconds / 60;
        Seconds = totalSeconds % 60;
    }

    public override string ToString()
    {
        string output = "";
        if (Hours > 0) output += $"Hours: {Hours}, ";
        if (Minutes > 0 || Hours > 0) output += $"Minutes :{Minutes}, ";
        output += $"Seconds :{Seconds}";
        return output;
    }

    public override bool Equals(object obj)
    {
        if (obj is Duration d)
            return Hours == d.Hours && Minutes == d.Minutes && Seconds == d.Seconds;
        return false;
    }

    public override int GetHashCode()
    {
        return (Hours, Minutes, Seconds).GetHashCode();
    }

    public static Duration operator +(Duration d1, Duration d2)
    {
        int total = d1.ToSeconds() + d2.ToSeconds();
        return new Duration(total);
    }

    public static Duration operator +(Duration d1, int seconds)
    {
        return new Duration(d1.ToSeconds() + seconds);
    }

    public static Duration operator +(int seconds, Duration d1)
    {
        return new Duration(d1.ToSeconds() + seconds);
    }

    public static Duration operator ++(Duration d)
    {
        return new Duration(d.ToSeconds() + 60);
    }

    public static Duration operator --(Duration d)
    {
        return new Duration(d.ToSeconds() - 60);
    }

    public static Duration operator -(Duration d1, Duration d2)
    {
        return new Duration(d1.ToSeconds() - d2.ToSeconds());
    }

    public static bool operator >(Duration d1, Duration d2)
    {
        return d1.ToSeconds() > d2.ToSeconds();
    }

    public static bool operator <(Duration d1, Duration d2)
    {
        return d1.ToSeconds() < d2.ToSeconds();
    }

    public static bool operator >=(Duration d1, Duration d2)
    {
        return d1.ToSeconds() >= d2.ToSeconds();
    }

    public static bool operator <=(Duration d1, Duration d2)
    {
        return d1.ToSeconds() <= d2.ToSeconds();
    }

    public static implicit operator bool(Duration d)
    {
        return d.ToSeconds() > 0;
    }

    public static explicit operator DateTime(Duration d)
    {
        return new DateTime(1, 1, 1, d.Hours, d.Minutes, d.Seconds);
    }

    private int ToSeconds()
    {
        return Hours * 3600 + Minutes * 60 + Seconds;
    }
}

class Program
{
    static void Main()
    {
        Duration D1 = new Duration(1, 10, 15);
        Console.WriteLine(D1);
        Duration D2 = new Duration(7800);
        Console.WriteLine(D2);
        Duration D3 = new Duration(666);
        Console.WriteLine(D3);
        D3 = D1 + D2;
        Console.WriteLine(D3);
        D3 = D1 + 7800;
        Console.WriteLine(D3);
        D3 = 666 + D3;
        Console.WriteLine(D3);
        D3 = ++D1;
        Console.WriteLine(D3);
        D3 = --D2;
        Console.WriteLine(D3);
        D1 = D1 - D2;
        Console.WriteLine(D1);
        Console.WriteLine(D1 > D2);
        Console.WriteLine(D1 <= D2);
        if (D1) Console.WriteLine("True");
        DateTime obj = (DateTime)D1;
        Console.WriteLine(obj);
    }
}
