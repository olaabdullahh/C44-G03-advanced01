using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Demo.exmple02
{
    class Emplyee : IEquatable<Emplyee> , IComparable<Emplyee>
    {
       




        public override int GetHashCode()
        {
            return HashCode.Combine(Id, Name, Salary);
        }

        public Emplyee(int id, string? name, decimal salary)
        {
            Name = name;
            Salary = salary;
            Id = id;
        }
        public int Id { get; set; }
        public string? Name { get; set; }
        public decimal Salary { get; set; }
        public override string ToString()
        {
            return $"Id = {Id} , Name = {Name}, Salary = {Salary}";
        }

        public bool Equals(Emplyee? other)
        {
            throw new NotImplementedException();
        }

        public int CompareTo(Emplyee? emp)
        {
           if(emp == null) return 1;
           else 
             return this.Salary.CompareTo(emp.Salary);
        }






        #region operator Overloading
        //public static bool operator ==( Emplyee left, Emplyee right ) 
        //{ 
        //    return (left.Id == right.Id) && (left.Name == right.Name) && (left.Salary == right.Salary);

        //}
        //public static bool operator !=(Emplyee left, Emplyee right)
        //{
        //    return (left.Id != right.Id) || (left.Name != right.Name) && (left.Salary != right.Salary);

        //}



        #endregion
    }
}
