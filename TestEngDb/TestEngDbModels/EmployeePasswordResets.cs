using System;
using System.Collections.Generic;

namespace MODS.TestEngDbModels
{
    public partial class EmployeePasswordResets
    {
        public int ResetId { get; set; }
        public int EmployeeId { get; set; }
        public string Hash { get; set; }
        public DateTime Expiry { get; set; }

        public virtual Employees Employee { get; set; }
    }
}
