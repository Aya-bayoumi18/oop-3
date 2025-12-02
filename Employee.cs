using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace OOP_3
{
    internal class Employee
    {
        public int Id { get; set; }
        public string? Name { get; set; }
        public Security_level SecurityLevel { get; set; }
        public double? Salary { get; set; }
        public DateTime? HiringDate { get; set; }
        private char _gender;
        public char Gender
        {
            get => _gender;
            set
            {
                if (value == 'M' || value == 'F')
                    _gender = value;
                else
                    Console.WriteLine("error");

            }
        }

        public Employee(int id, string? name, Security_level securityLevel, double? salary, DateTime? hiringDate, char gender)
        {
            Id = id;
            Name = name;
            SecurityLevel = securityLevel;
            Salary = salary;
            HiringDate = hiringDate;
            Gender = gender;
            
        }

        public override string ToString()
        {
            return $"id = {Id}\nName = {Name}\nsecuritylevel = {SecurityLevel}\nsalary = {Salary}\nhiring date = {HiringDate}\ngender = {Gender} ";
        }
    }
}
