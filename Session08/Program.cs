namespace Session08
{
    internal class Program
    {
        static void Main(string[] args)
        {
            #region Binding
            //TypeA refBase = new TypeB()
            //{
            //    X = 1,
            //    Y = 2,
            //    Z = 3
            //};

            //refBase.MyFun1();
            //refBase.MyFun2();

            #endregion
            #region Init
            //TypeA typeA = new TypeA()
            //{
            //    X = 1,
            //    Y = 2
            //};

            //Console.WriteLine(typeA); 
            #endregion

            #region Shallow Copy and Deep Copy
            //int[] arr01 = new int[] { 1, 2, 3 };
            //int[] arr02 = new int[] { 4, 5, 6 };
            //Console.WriteLine("Before");
            //Console.WriteLine($"Arr01 = {arr01.GetHashCode()}");
            //Console.WriteLine($"Arr02 = {arr02.GetHashCode()}");

            //arr02 = arr01;
            //Console.WriteLine("After");
            //Console.WriteLine($"Arr01 = {arr01.GetHashCode()}");
            //Console.WriteLine($"Arr01 = {arr02.GetHashCode()}");

            //arr02 = (int[])arr01.Clone();
            //Console.WriteLine("After Cloning");
            //Console.WriteLine($"Arr01 = {arr01.GetHashCode()}");
            //Console.WriteLine($"Arr02 = {arr02.GetHashCode()}");
            //foreach (var num in arr02)
            //{
            //    Console.WriteLine(num);
            //}
            #endregion

            #region Cloning
            //Employee emp01 = new Employee()
            //{
            //    ID = 1,
            //    Name = "Ahmed",
            //    Salary = 10_000
            //};

            //Employee emp02 = new Employee()
            //{
            //    ID = 2,
            //    Name = "Ali",
            //    Salary = 20_000
            //};

            //emp02 = new Employee(emp01);

            //emp02 = (Employee) emp01.Clone();

            //Console.WriteLine(emp01);
            //Console.WriteLine(emp01.GetHashCode());
            //Console.WriteLine(emp02);
            //Console.WriteLine(emp02.GetHashCode());
            #endregion

            #region Comparsion
            //Employee emp01 = new Employee()
            //{
            //    ID = 1,
            //    Name = "Ahmed",
            //    Salary = 10_000
            //};

            //Employee emp02 = new Employee()
            //{
            //    ID = 2,
            //    Name = "Ali",
            //    Salary = 20_000
            //};

            //Console.WriteLine(emp01);
            //Console.WriteLine(emp01.GetHashCode());
            //Console.WriteLine(emp02);
            //Console.WriteLine(emp02.GetHashCode());

            //Console.WriteLine(emp02.CompareTo(emp01));

            //Employee[] employees =
            //{
            //    new Employee {ID = 10, Name = "Ahmed", Salary = 4_000},
            //    new Employee {ID = 20, Name = "Aya", Salary = 10_000},
            //    new Employee {ID = 30, Name = "Omar", Salary = 2_000},
            //    new Employee {ID = 40, Name = "Mona", Salary = 8_000}
            //};

            //Array.Sort(employees);

            //for (int i = 0; i < employees.Length; i++)
            //{
            //    for (int j = 0; j < employees.Length - i - 1; j++)
            //    {
            //        if (employees[j].CompareTo(employees[j + 1]) == 1)
            //            Swap(employees[j], employees[j + 1]);
            //    }
            //}
            //foreach (Employee emp in employees)
            //{
            //    Console.WriteLine(emp);
            //}
            #endregion

            #region Abstract class
            //Shape shape = new Shape();

            Shape react = new React()
            {
                Dim01 = 2,
                Dim02 = 3
            };
            //Console.WriteLine(react.Perimeter);
            //Console.WriteLine(react.CalcArea());

            Shape squre = new Square()
            {
                Dim01 = 2,
                Dim02 = 2
            };

            //Console.WriteLine(squre.Perimeter);
            //Console.WriteLine(squre.CalcArea());

            Shape circle = new Circle(3);

            Console.WriteLine(circle.Perimeter);
            Console.WriteLine(circle.CalcArea());
            #endregion
        }
    }
}
