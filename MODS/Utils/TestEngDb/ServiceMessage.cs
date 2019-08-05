using System;
using System.Collections.Generic;

namespace MODS.Utils.TestEngDb
{
    public partial class ServiceMessage
    {
        public int ServiceMessageId { get; set; }
        public string ServiceMessageTitle { get; set; }
        public string ServiceMessage1 { get; set; }
        public DateTime ServiceMessageUpdated { get; set; }
        public int EmployeeId { get; set; }

        public virtual Employees Employee { get; set; }
    }
}
