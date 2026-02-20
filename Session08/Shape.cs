using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Session08
{
    internal abstract class Shape
    {
        public double Dim01 { get; set; }
        public double Dim02 { get; set; }

        // abstract property
        public abstract double Perimeter
        {
            get;
        }

        // abstract method
        public abstract double CalcArea();
    }

    internal abstract class ReactBase : Shape
    {
        public override double CalcArea()
        {
            return Dim01 * Dim02;
        }
    }

    internal class React : ReactBase
    {
        public override double Perimeter
        {
            get
            {
                return (Dim01 + Dim02) * 2;
            }
        }
    }

    internal class Square : ReactBase
    {
        public override double Perimeter
        {
            get
            {
                return Dim01 * 4;
            }
        }
    }

    internal class Circle : Shape
    {
        public Circle(double Radius)
        {
            Dim01 = Dim02 = Radius;
        }
        public override double Perimeter
        {
            get
            {
                return 2 * Math.PI * Dim01;
            }
        }

        public override double CalcArea()
        {
            return Math.PI * Math.Pow(Dim01, 2);
        }
    }
}
