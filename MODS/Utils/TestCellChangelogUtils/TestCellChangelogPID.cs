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
        [Required(ErrorMessage = "Derivative Time Term Required!")]
        [RegularExpression(@"^[0-9]+([.][0-9]{1,5})?$", ErrorMessage = errorMessage)]
        public decimal pidT1 { get; set; }

    }
}
