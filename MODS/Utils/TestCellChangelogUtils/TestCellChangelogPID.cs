using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.Linq;
using System.Threading.Tasks;

namespace MODS.Utils.TestCellChangelogUtils
{
    public class TestCellChangelogPID
    {
        private const string errorMessage = "Must be a number with up to five (5) decimal places";
        [Required(ErrorMessage = "Proportional Term Required!")]
        [RegularExpression(@"^[0-9]+([.][0-9]{1,5})?$", ErrorMessage = errorMessage)]
        public decimal pidP { get; set; }
        [Required(ErrorMessage = "Integral Term Required!")]
        [RegularExpression(@"^[0-9]+([.][0-9]{1,5})?$", ErrorMessage = errorMessage)]
        public decimal pidI { get; set; }
        [Required(ErrorMessage = "Derivative Term Required!")]
        [RegularExpression(@"^[0-9]+([.][0-9]{1,5})?$", ErrorMessage = errorMessage)]
        public decimal pidD { get; set; }
        [Required(ErrorMessage = "Select P Switch!")]
        public string pSwitch { get; set; }
        [Required(ErrorMessage = "Select D Switch!")]
        public string dSwitch { get; set; }
        [Required(ErrorMessage = "Derivative Time Term Required!")]
        [RegularExpression(@"^[0-9]+([.][0-9]{1,5})?$", ErrorMessage = errorMessage)]
        public decimal? pidT1 { get; set; } = 0;
        [RegularExpression(@"^[0-9]+([.][0-9]{1,5})?$", ErrorMessage = errorMessage)]
        public decimal? xMin1 { get; set; }
        [RegularExpression(@"^[0-9]+([.][0-9]{1,5})?$", ErrorMessage = errorMessage)]
        public decimal? xMax1 { get; set; }
        [RegularExpression(@"^[0-9]+([.][0-9]{1,5})?$", ErrorMessage = errorMessage)]
        public decimal? yMin1 { get; set; }
        [RegularExpression(@"^[0-9]+([.][0-9]{1,5})?$", ErrorMessage = errorMessage)]
        public decimal? yMax1 { get; set; }
        [RegularExpression(@"^[0-9]+([.][0-9]{1,5})?$", ErrorMessage = errorMessage)]
        public decimal? xMin2 { get; set; }
        [RegularExpression(@"^[0-9]+([.][0-9]{1,5})?$", ErrorMessage = errorMessage)]
        public decimal? xMax2 { get; set; }
        [RegularExpression(@"^[0-9]+([.][0-9]{1,5})?$", ErrorMessage = errorMessage)]
        public decimal? yMin2 { get; set; }
        [RegularExpression(@"^[0-9]+([.][0-9]{1,5})?$", ErrorMessage = errorMessage)]
        public decimal? yMax2 { get; set; }
    }
}
