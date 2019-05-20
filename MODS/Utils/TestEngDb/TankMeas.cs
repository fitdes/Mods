using System;
using System.Collections.Generic;

namespace MODS.Utils.TestEngDb
{
    public partial class TankMeas
    {
        public int SampleId { get; set; }
        public int TankTypeId { get; set; }
        public string NominalGrade { get; set; }
        public DateTime? DropDate { get; set; }
        public DateTime? SampleDate { get; set; }
        public double? Ron { get; set; }
        public double? Mon { get; set; }
        public double? Carbon { get; set; }
        public double? Hydrogen { get; set; }
        public double? Density { get; set; }
        public double? InitialBoilingPoint { get; set; }
        public double? VapRecTemp10 { get; set; }
        public double? VapRecTemp20 { get; set; }
        public double? VapRecTemp30 { get; set; }
        public double? VapRecTemp40 { get; set; }
        public double? VapRecTemp50 { get; set; }
        public double? VapRecTemp60 { get; set; }
        public double? VapRecTemp70 { get; set; }
        public double? VapRecTemp80 { get; set; }
        public double? VapRecTemp90 { get; set; }
        public double? FinalBoilingPoint { get; set; }
        public double? VapEvapPercent70Deg { get; set; }
        public double? VapEvapPercent100Deg { get; set; }
        public double? VapEvapPercent150Deg { get; set; }
        public string VapEvapPercent180Deg { get; set; }
        public double? Recovery { get; set; }
        public double? Residue { get; set; }
        public double? Loss { get; set; }
        public double? OxySubcontracted { get; set; }
        public string Nitrogen { get; set; }
        public string Ethanol { get; set; }
        public double? NetCalValue { get; set; }
        public double? GrossCalValue { get; set; }
        public string SulphurContent { get; set; }

        public virtual TankType TankType { get; set; }
    }
}
