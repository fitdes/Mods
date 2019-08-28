using System;
using System.Collections.Generic;

namespace MODS.Utils.TestEngDb
{
    public partial class Employees
    {
        public Employees()
        {
            CellChangelog = new HashSet<CellChangelog>();
            CellChangelogV3 = new HashSet<CellChangelogV3>();
            EmployeePasswordResets = new HashSet<EmployeePasswordResets>();
            Eng = new HashSet<Eng>();
            Oil = new HashSet<Oil>();
            OilMeas = new HashSet<OilMeas>();
            ServiceMessage = new HashSet<ServiceMessage>();
            TestRecord = new HashSet<TestRecord>();
        }

        public int EmployeeId { get; set; }
        public string LastName { get; set; }
        public string FirstName { get; set; }
        public string UserName { get; set; }
        public string Title { get; set; }
        public string InternalEmail { get; set; }
        public int? InternalNumber { get; set; }
        public int? AccessLevelId { get; set; }
        public byte[] PasswordEncrypted { get; set; }
        public int? ProjectId { get; set; }

        public virtual Project Project { get; set; }
        public virtual ICollection<CellChangelog> CellChangelog { get; set; }
        public virtual ICollection<CellChangelogV3> CellChangelogV3 { get; set; }
        public virtual ICollection<EmployeePasswordResets> EmployeePasswordResets { get; set; }
        public virtual ICollection<Eng> Eng { get; set; }
        public virtual ICollection<Oil> Oil { get; set; }
        public virtual ICollection<OilMeas> OilMeas { get; set; }
        public virtual ICollection<ServiceMessage> ServiceMessage { get; set; }
        public virtual ICollection<TestRecord> TestRecord { get; set; }
    }
}
