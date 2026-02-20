using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Session08
{
    internal class TypeB : TypeA
    {
        public int Z { get; set; }
        public new void MyFun1()
        {
            Console.WriteLine("I am a (child)");
        }

        public override void MyFun2()
        {
            Console.WriteLine($"TypeB: X = {base.X}, Y = {base.Y} :: Z = {Z}");
        }
    }
}
