using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using MyProject2;
class Program 
{
    static void Main()
    {
        HMath _clsmath = new HMath();
        Console.WriteLine(_clsmath.Max(new double[] { 2, 3, 4, 5 }));
        Console.WriteLine(_clsmath.Min(new double[] { 2, 3, 4, 5 }));
        Console.WriteLine(_clsmath.Sum(new double[] { 2, 3, 4, 5 }));
        Console.WriteLine(_clsmath.Factorial(5));
    }
}