using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Session08
{
    internal class TypeA
    {
        //public int X { get; init; }
        public int X { get; set; }
        public int Y { get; set; }

        public TypeA()
        {
            
        }
        public TypeA(int x, int y)
        {
            X = x;
            Y = y;
        }
        public void MyFun1()
        {
            Console.WriteLine("I am base (parent)");
        }

        public virtual void MyFun2()
        {
            Console.WriteLine($"TypeA: X = {X}, Y = {Y}");
        }

        public override string ToString()
        {
            return $"X = {X} :: Y = {Y}";
        }
    }
}
