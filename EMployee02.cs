using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace OOP_3
{
    internal class Employee02
    {
        // Enum to represent roles
        public enum RoleType { Guest, DBA, SecurityOfficer }

        // Properties
        public string Name { get; set; }
        public RoleType Role { get; set; }
        public bool CanRead { get; set; }
        public bool CanWrite { get; set; }
        public bool CanDelete { get; set; }

        // Constructor
        public Employee02(string name, RoleType role)
        {
            Name = string.IsNullOrWhiteSpace(name) ? "Unknown" : name;
            Role = role;


            // Assign permissions based on role
            switch (role)
            {
                case RoleType.Guest:
                    CanRead = true;
                    CanWrite = false;
                    CanDelete = false;
                    break;
                case RoleType.DBA:
                    CanRead = true;
                    CanWrite = true;
                    CanDelete = false;
                    break;
                case RoleType.SecurityOfficer:
                    CanRead = true;
                    CanWrite = true;
                    CanDelete = true;
                    break;
                default:
                    CanRead = false;
                    CanWrite = false;
                    CanDelete = false;
                    break;
            }
        }

        // ToString override for display
        public override string ToString()
        {
            return $"Name: {Name}, Role: {Role}, Read: {CanRead}, Write: {CanWrite}, Delete: {CanDelete}";
        }

    }

}    
    

