using System;
namespace bt;

class pt_Bac1
{
    public double a, b;
    public pt_Bac1(double a, double b)
    {
        this.a = a;
        this.b = b;
    }

    public virtual void giai()
    {
        if(a == 0)
        {
            if(b == 0)
            {
                Console.WriteLine("Phuong trinh vo so nghiem");
            }
            else
            {
                Console.WriteLine("Phuong trinh vo nghiem");
            }
        }
        else
        {
            double x = -b / a;
            Console.WriteLine($"x = {x}");
        }
    }
}


class pt_Bac2 : pt_Bac1
{
    public double c;
    public pt_Bac2(double a, double b, double c) : base(a, b)
    {
        this.c = c; 
    }
    public override void giai()
    {
        if(a == 0)
        {
            base.giai();
            return;
        }
        double d = b * b - 4 * a * c;
        if(d < 0)
        {
            Console.Write("Phuong trinh vo nghiem");
        }
        else if(d == 0)
        {
            double x = -b / 2 * a;
            Console.WriteLine($"Phuong trinh co 1 nghiem duy nhat: x = {x}");
        }
        else
        {
            double x1 = (-b + Math.Sqrt(d)) / (2 * a);
            double x2 = (-b - Math.Sqrt(d)) / (2 * a);
            Console.WriteLine($"Phuong trinh co 2 nghiem rieng biet: x1 = {x1}, x2 = {x2}");
        }
    }
}

class Program
{
    public static void Main()
    {
        Console.Write("Nhap a: ");
        double a = double.Parse(Console.ReadLine());
        Console.Write("Nhap b: ");
        double b = double.Parse(Console.ReadLine());
        Console.Write("Nhap c: ");
        double c = double.Parse(Console.ReadLine());
        pt_Bac2 pt = new pt_Bac2(a, b, c);
        pt.giai();
    }
}