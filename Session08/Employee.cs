using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Session08
{
    internal class Employee : ICloneable, IComparable
    {
        public int ID { get; set; }
        public string Name { get; set; }
        public decimal Salary { get; set; }

        public Employee()
        {
            
        }

        // Copy Constructor: is a speical type of constructor used to do a deep copy
        public Employee(Employee empCopy)
        {
            ID = empCopy.ID;
            Name = empCopy.Name;
            Salary = empCopy.Salary;
        }

        public override string ToString()
        {
            return $"ID = {ID} :: Name = {Name} :: Salary = {Salary} ";
        }

        public object Clone()
        {
            return new Employee(this);

            //return new Employee()
            //{
            //    ID = this.ID,
            //    Name = this.Name,
            //    Salary = this.Salary
            //};
        }

        // +ve : this.Salary > passedEmp.Salary
        // -ve : this.Salary < passedEmp.Salary
        // 0 : this.Salary == passedEmp.Salary
        public int CompareTo(object? obj)
        {
            Employee passedEmp = (Employee)obj;

            if (this.Salary > passedEmp.Salary)
                return 1;
            else if (this.Salary < passedEmp.Salary)
                return -1;
            else
                return 0;
        }
    }
}
