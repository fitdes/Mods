using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;

namespace MODS.Pages.Services.Charting
{
    public class DataClasses
    {
    }
    // updated for taking into account residency data with more than one time period
    public class CompIdEngIdDates
    {
        public int CompConfId { get; set; }
        public int EngId { get; set; }
        public DateTime Start { get; set; }
        public DateTime? End { get; set; }
        public int LocId { get; set; }
    }

    public class ResHashSet
    {
        public ResHashSet()
        {
            ResRows = new HashSet<ResRow>();
        }
        public DateTime? Id { get; set; }
        public decimal? Speed { get; set; }
        public decimal? Torque { get; set; }
        public ISet<ResRow> ResRows { get; private set; }
    }
    public class ResRow
    {
        public DateTime Id { get; set; }
        public decimal Speed { get; set; }
        public decimal Torque { get; set; }
    }
    public class SingleParamHashSet
    {
        public SingleParamHashSet()
        {
            SingleParamRows = new HashSet<SingleParamRow>();
        }
        public DateTime? Id { get; set; }
        public decimal? Value { get; set; }
        public int? LocId { get; set; }
        public ISet<SingleParamRow> SingleParamRows { get; private set; }
    }
    public class SingleParamRow
    {
        public DateTime Id { get; set; }
        public decimal Value { get; set; }
        public int LocId { get; set; }
    }


    public class DynoDetailsExtended
    {
        public int LocationTypeId { get; set; }
        public DateTime StartDate { get; set; }
        public DateTime EndDate { get; set; }
    }

    public class ComponentIdTimespan
    {
        public int ComponentId { get; set; }
        public DateTime StartDate { get; set; }
        public DateTime EndDate { get; set; }
    }

    public class EngLinkedResidencySqlResult
    {
        public List<ResidencySqlResult> ResidencySqlResult { get; set; }
        public int EngineId { get; set; }
        public string EngineSerial { get; set; }
    }

    public class ResFinToJson
    {
        public List<ResSqlRes> ResSqlRes { get; set; }
        public int EngineId { get; set; }
        public string EngineSerial { get; set; }
        public int Sum { get; set; }
    }

    public class ResidencySqlResult
    {
        public string TorqueBracket { get; set; }
        public int TorqueMin { get; set; }
        public int TorqueMax { get; set; }
        public IEnumerable<Speeds> Speeds { get; set; }
    }

    public class ResSqlRes
    {
        public string TorqueBracket { get; set; }
        public int TorqueMin { get; set; }
        public int TorqueMax { get; set; }
        public List<Speeds> Speeds { get; set; }
    }

    public class Speeds
    {
        public string SpeedBracket { get; set; }
        public int SpeedMin { get; set; }
        public int SpeedMax { get; set; }
        public int? Minutes { get; set; }
    }

    public class DashboardCellOverview
    {
        public DateTime lastUpdated { get; set; }
        public decimal Speed { get; set; }
        public decimal Torque { get; set; }
        public decimal cltTemp { get; set; }
        public string engNo { get; set; }
        public string Project { get; set; }
    }

    public class ValueTimePair
    {
        public DateTime lastUpdated { get; set; }
        public decimal SpeedValue { get; set; }
        public decimal TorqueValue { get; set; }
        public decimal TempValue { get; set; }
    }


}
