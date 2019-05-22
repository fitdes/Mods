using System;
using System.Collections.Generic;

namespace MODS.Utils.TestEngDb
{
    public partial class Employees
    {
        public Employees()
        {
            EmployeePasswordResets = new HashSet<EmployeePasswordResets>();
            Eng = new HashSet<Eng>();
        }

        public int EmployeeId { get; set; }
        public string LastName { get; set; }
        public string FirstName { get; set; }
        public string UserName { get; set; }
        public string Title { get; set; }
        public string InternalEmail { get; set; }
        public int? InternalNumber { get; set; }
        public int? AccessLevelId { get; set; }
        public string PasswordEncrypted { get; set; }
        public int? ProjectId { get; set; }

        public virtual Project Project { get; set; }
        public virtual ICollection<EmployeePasswordResets> EmployeePasswordResets { get; set; }
        public virtual ICollection<Eng> Eng { get; set; }
    }
}
