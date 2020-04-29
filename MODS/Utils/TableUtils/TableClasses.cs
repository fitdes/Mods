using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;

namespace MODS.Utils.TableUtils
{
    public class TableClasses
    {
        public class Engine
        {
            public int Id { get; set; }
            public string EngNo { get; set; }
            public string Description { get; set; }
            public string Project_Code { get; set; }
            public string Engine_Type { get; set; }
            public int Location { get; set; }
            public string Author { get; set; }
            public DateTime Updated { get; set; }
            public string Type { get; set; }
            public int Cylinders { get; set; }
            public decimal Capacity { get; set; }
            public decimal Bore { get; set; }
            public decimal Stroke { get; set; }
            public decimal Crank_Offset { get; set; }
            public decimal? Crank_Throw { get; set; } = 0;
            public decimal Rod_Length { get; set; }
            public decimal? Comp_Ratio { get; set; } = 0;
        }

        public class Component
        {
            public int Id { get; set; }
            public int Type_Id { get; set; }
            public DateTime Added { get; set; }
            public string Serial_No { get; set; }
            public string Man_Part_No { get; set; }
        }

        public class TurboComp : Component
        {
            public string Cust_Part_No { get; set; }
            public string Style { get; set; }
            public string Manufacturer { get; set; }
        }

        public class CamComp : Component
        {
            public string Description { get; set; }
            public string Type { get; set; }
        }

        public class PistonComp : Component
        {
            public string Description { get; set; }
            public string Manufacturer { get; set; }
        }

        public class HeadComp : Component
        {
            public string Manufacturer { get; set; }
            public string Description { get; set; }
        }

        public class InjectorComp : Component
        {
            public string Manufacturer { get; set; }
            public string Type { get; set; }
        }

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
            public DateTime? Sampled { get; set; }
            public decimal? Recovery { get; set; }
            public decimal? Nitrogen { get; set; }
            public decimal? Loss { get; set; }
        }
    }
}
