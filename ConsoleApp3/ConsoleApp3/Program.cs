using System;

class ComplexNumber
{
    public double Real;
    public double Imag;

    public ComplexNumber(double r, double i)
    {
        Real = r; Imag = i;
    }

    public static ComplexNumber operator +(ComplexNumber a, ComplexNumber b)
    {
        return new ComplexNumber(a.Real + b.Real, a.Imag + b.Imag);
    }

    public static ComplexNumber operator -(ComplexNumber a, ComplexNumber b)
    {
        return new ComplexNumber(a.Real - b.Real, a.Imag - b.Imag);
    }

    public override string ToString()
    {
        return $"{Real} + {Imag}i";
    }
}

class Program
{
    static void Main()
    {
        ComplexNumber c1 = new ComplexNumber(2, 3);
        ComplexNumber c2 = new ComplexNumber(1, 4);
        ComplexNumber c3 = c1 + c2;
        ComplexNumber c4 = c1 - c2;
        Console.WriteLine(c3);
        Console.WriteLine(c4);
    }
}
