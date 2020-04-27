using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;

namespace MODS.Utils.TableUtils
{
    public class TableClasses
    {
        public class FuelCombined
        {
            public int Fuel_Tank { get; set; }
            public DateTime Date_Added { get; set; }
            public string Fuel_Type { get; set; }
            public string Fuel_Blend_No { get; set; }
            public decimal? RON { get; set; }
            public decimal? MON { get; set; }
            public decimal? Density { get; set; }
            public decimal? Sulfur { get; set; }
            public decimal? Ethanol { get; set; }
            public decimal? Carbon { get; set; }
            public decimal? Hydrogen { get; set; }
            public decimal? Oxygen { get; set; }
            public decimal? Gross_Cal_Val { get; set; }
            public decimal? Net_Cal_Val { get; set; }
            public decimal? E70 { get; set; }
            public decimal? E100 { get; set; }
            public decimal? E150 { get; set; }
            public decimal? E180 { get; set; }
            public decimal? IBP { get; set; }
            public decimal? _10pc_Vol_Evap { get; set; }
            public decimal? _20pc_Vol_Evap { get; set; }
            public decimal? _30pc_Vol_Evap { get; set; }
            public decimal? _40pc_Vol_Evap { get; set; }
            public decimal? _50pc_Vol_Evap { get; set; }
            public decimal? _60pc_Vol_Evap { get; set; }
            public decimal? _70pc_Vol_Evap { get; set; }
            public decimal? _80pc_Vol_Evap { get; set; }
            public decimal? _90pc_Vol_Evap { get; set; }
            public decimal? _FBP { get; set; }
            public decimal? Residue { get; set; }
            public decimal? Cetane_No { get; set; }
            public decimal? CFPP { get; set; }
            public decimal? FAME_Content { get; set; }
            public DateTime Delivered { get; set; }
            public DateTime Sampled { get; set; }
            public decimal? Recovery { get; set; }
            public decimal? Nitrogen { get; set; }
            public decimal? Loss { get; set; }
        }
    }
}
