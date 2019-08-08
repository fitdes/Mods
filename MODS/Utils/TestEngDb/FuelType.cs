using System;
using System.Collections.Generic;

namespace MODS.Utils.TestEngDb
{
    public partial class FuelType
    {
        public int FuelTypeId { get; set; }
        public string FuelType1 { get; set; }
        public string FuelBlendNo { get; set; }
        public DateTime FuelTypeUpdated { get; set; }
        public string PdfName { get; set; }
        public byte[] PdfBytes { get; set; }
        public int TankTypeId { get; set; }
        public decimal? Ron { get; set; }
        public decimal? Mon { get; set; }
        public decimal? Density { get; set; }
        public decimal? Sulfur { get; set; }
        public decimal? Ethanol { get; set; }
        public decimal? Carbon { get; set; }
        public decimal? Hydrogen { get; set; }
        public decimal? Oxygen { get; set; }
        public decimal? GrossCalVal { get; set; }
        public decimal? NetCalVal { get; set; }
        public decimal? E70 { get; set; }
        public decimal? E100 { get; set; }
        public decimal? E150 { get; set; }
        public decimal? E180 { get; set; }
        public decimal? Ibp { get; set; }
        public decimal? VolEvap10 { get; set; }
        public decimal? VolEvap20 { get; set; }
        public decimal? VolEvap30 { get; set; }
        public decimal? VolEvap40 { get; set; }
        public decimal? VolEvap50 { get; set; }
        public decimal? VolEvap60 { get; set; }
        public decimal? VolEvap70 { get; set; }
        public decimal? VolEvap80 { get; set; }
        public decimal? VolEvap90 { get; set; }
        public decimal? Fbp { get; set; }
        public decimal? Residue { get; set; }
        public decimal? CetaneNo { get; set; }
        public decimal? Cfpp { get; set; }
        public decimal? FameContent { get; set; }
        public decimal? AfrStoich { get; set; }
        public decimal? AfrStoichOxy { get; set; }
        public decimal? HcRatio { get; set; }
        public decimal? OcRatio { get; set; }
        public decimal? Hpluscpluso { get; set; }

        public virtual TankType TankType { get; set; }
    }
}
