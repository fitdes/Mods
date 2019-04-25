using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.Linq;
using System.Threading.Tasks;

namespace MODS.Models
{
    public class Gas_95E10
    {
        public int ID { get; set; }
        public string Supplier { get; set; }

        [DataType(DataType.Date)]
        public DateTime ReceivedDate { get; set; }
        public string FuelType { get; set; } = "95E10";
        public decimal Price { get; set; }
        //analysis data fields
        public string MON { get; set; }
        public string Density { get; set; }
        public string Sulfur { get; set; }
        public string Ethanol { get; set; }
        public string Carbon { get; set; }
        public string Hydrogen { get; set; }
        public string Oxygen { get; set; }
        public string GrossCalVal { get; set; }
        public string NetCalVal { get; set; }
        public string E70 { get; set; }
        public string E100 { get; set; }
        public string E150 { get; set; }
        public string E180 { get; set; }
        public string IBP { get; set; }
        public string VolEvap10 { get; set; }
        public string VolEvap20 { get; set; }
        public string VolEvap30 { get; set; }
        public string VolEvap40 { get; set; }
        public string VolEvap50 { get; set; }
        public string VolEvap60 { get; set; }
        public string VolEvap70 { get; set; }
        public string VolEvap80 { get; set; }
        public string VolEvap90 { get; set; }
        public string FBP { get; set; }
        public string Residue { get; set; }
    }
}
