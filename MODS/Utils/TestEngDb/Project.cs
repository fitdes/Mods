using System;
using System.Collections.Generic;

namespace MODS.Utils.TestEngDb
{
    public partial class Project
    {
        public Project()
        {
            Employees = new HashSet<Employees>();
            Eng = new HashSet<Eng>();
        }

        public int ProjectId { get; set; }
        public string ProjectCode { get; set; }
        public string Customer { get; set; }
        public DateTime ProjectStartDate { get; set; }
        public string EngineType { get; set; }

        public virtual ICollection<Employees> Employees { get; set; }
        public virtual ICollection<Eng> Eng { get; set; }
    }
}
