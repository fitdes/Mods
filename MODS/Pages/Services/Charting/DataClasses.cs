using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;

namespace MODS.Pages.Services.Charting
{
    public class DataClasses
    {
    }
    #region updated for taking into account residency data with more than one time period
    public class CompIdEngIdDates
    {
        public int CompConfId { get; set; }
        public int EngId { get; set; }
        public DateTime Start { get; set; }
        public DateTime? End { get; set; }
    }

    public class EngLinkedResidencySqlResult
    {
        public IEnumerable<ResidencySqlResult> ResidencySqlResult { get; set; }
        public int EngineId { get; set; }
    }

    public class ResidencySqlResult
    {
        public string Torque { get; set; }
        public IEnumerable<Speeds> Speeds { get; set; }
    }

    public class Speeds
    {
        public string Speed { get; set; }
        public int Minutes { get; set; }
    }
    #endregion
}
