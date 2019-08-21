using System;
using System.Collections.Generic;

namespace MODS.Utils.TestEngDb
{
    public partial class PidSwitch
    {
        public PidSwitch()
        {
            PidPidDswitch = new HashSet<Pid>();
            PidPidPswitch = new HashSet<Pid>();
        }

        public int PidSwitchId { get; set; }
        public string PidSwitch1 { get; set; }

        public virtual ICollection<Pid> PidPidDswitch { get; set; }
        public virtual ICollection<Pid> PidPidPswitch { get; set; }
    }
}
