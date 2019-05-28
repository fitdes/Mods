using System;
using System.Collections.Generic;

namespace MODS.Utils.TestEngDb
{
    public partial class Eng
    {
        public Eng()
        {
            CamConfig = new HashSet<CamConfig>();
            Coolant = new HashSet<Coolant>();
            HeadConfig = new HashSet<HeadConfig>();
            InjConfig = new HashSet<InjConfig>();
            Oil = new HashSet<Oil>();
            PistonConfig = new HashSet<PistonConfig>();
            TestRecord = new HashSet<TestRecord>();
            TurbConfig = new HashSet<TurbConfig>();
        }

        public int EngId { get; set; }
        public int LocationTypeId { get; set; }
        public string EngNumb { get; set; }
        public int ProjectId { get; set; }
        public int EngTypeId { get; set; }
        public decimal Capacity { get; set; }
        public int CylNo { get; set; }
        public int EmployeeId { get; set; }
        public DateTime EngUpdated { get; set; }
        public string EngEdited { get; set; }
        public decimal Bore { get; set; }
        public decimal Stroke { get; set; }
        public decimal CrankOffset { get; set; }
        public decimal RodLength { get; set; }
        public decimal? Cr { get; set; }
        public decimal? CrankThrow { get; set; }
        public decimal? PinOffset { get; set; }
        public string EngDesc { get; set; }

        public virtual Employees Employee { get; set; }
        public virtual EngType EngType { get; set; }
        public virtual LocationType LocationType { get; set; }
        public virtual Project Project { get; set; }
        public virtual ICollection<CamConfig> CamConfig { get; set; }
        public virtual ICollection<Coolant> Coolant { get; set; }
        public virtual ICollection<HeadConfig> HeadConfig { get; set; }
        public virtual ICollection<InjConfig> InjConfig { get; set; }
        public virtual ICollection<Oil> Oil { get; set; }
        public virtual ICollection<PistonConfig> PistonConfig { get; set; }
        public virtual ICollection<TestRecord> TestRecord { get; set; }
        public virtual ICollection<TurbConfig> TurbConfig { get; set; }
    }
}
