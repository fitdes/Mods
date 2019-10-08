using System;
using System.Collections.Generic;

namespace MODS.Utils.TestEngDb
{
    public partial class LiveData
    {
        public int LiveDataId { get; set; }
        public DateTime? Time { get; set; }
        public int? LocationTypeId { get; set; }
        public decimal? TestNo { get; set; }
        public decimal? LogNo { get; set; }
        public decimal? ThrottleDirectDemand { get; set; }
        public decimal? DynoSpeedDemand { get; set; }
        public decimal? DynoTorqueDemand { get; set; }
        public decimal? ThrottleTorqueDemand { get; set; }
        public decimal? ThorttleXdemand { get; set; }
        public decimal? FastSpeed { get; set; }
        public decimal? EngSpeed { get; set; }
        public decimal? EngTorqueObs { get; set; }
        public decimal? FeStdDeviation { get; set; }
        public decimal? FeActFuelT { get; set; }
        public decimal? FeInstVolFlow { get; set; }
        public decimal? FeMovingAv { get; set; }
        public decimal? FeTotalizerTotMass { get; set; }
        public decimal? FeDensityRefT { get; set; }
        public decimal? EngFuelInPress { get; set; }
        public decimal? CellFuelSupplyTemp { get; set; }
        public decimal? PlenAirTempDemand { get; set; }
        public decimal? PlenAirTemp { get; set; }
        public decimal? EngGallOilPress { get; set; }
        public decimal? EngGallOilTemp { get; set; }
        public decimal? EngGallOilTempDemand { get; set; }
        public decimal? OilCoolingValveDuty { get; set; }
        public decimal? OilHeaterDuty { get; set; }
        public decimal? EngCltOutTemp { get; set; }
        public decimal? EngCltFlow { get; set; }
        public decimal? EngCltOutTempDemand { get; set; }
        public decimal? HdTankCltPressDemand { get; set; }
        public decimal? HdTankCltPress { get; set; }
        public decimal? CltCoolingValveDuty { get; set; }
        public decimal? DynoCltOutTemp { get; set; }
        public decimal? DynoCltOutPress { get; set; }
        public decimal? DynoCltInPress { get; set; }
        public decimal? DynoTemp1 { get; set; }
        public decimal? DynoTemp2 { get; set; }
        public decimal? TotalDynoHoursC9 { get; set; }
        public decimal? TotalDynoHoursC1 { get; set; }
        public decimal? BatteryChargerDemand { get; set; }
        public decimal? BattVolt { get; set; }
        public decimal? BattChargerAmp { get; set; }
        public decimal? CellAirTemp { get; set; }
        public decimal? CellAirTempDemand { get; set; }
        public decimal? CellAirValveDuty { get; set; }
        public decimal? CacCltFlow { get; set; }
        public decimal? Cat01Afrplausibility { get; set; }
        public decimal? CellAirPressObs { get; set; }
        public decimal? ChargeAirCoolingValveDuty { get; set; }
        public decimal? DynoCltInTemp { get; set; }
        public decimal? EngCltOutPress { get; set; }
        public decimal? KmaFuelFlowMassSd { get; set; }
        public decimal? KmaFuelInTemp { get; set; }
        public decimal? KmaFuelInTempDemand { get; set; }
        public decimal? KmaFuelOutTemp { get; set; }
        public decimal? KmaFuelOutTempDemand { get; set; }
        public string Operator { get; set; }
        public decimal? Ptobrg01Temp { get; set; }
        public decimal? Ptobrg02Temp { get; set; }
        public decimal? TvdTemp { get; set; }
        public decimal? ThrottleSpeedDemand { get; set; }
        public decimal? DebugColumn { get; set; }
        public decimal? PlenAirtempdemandDup1 { get; set; }
        public decimal? DynoBrgFtTemp { get; set; }
        public decimal? DynoBrgRrTemp { get; set; }

        public virtual LocationType LocationType { get; set; }
    }
}
