using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.Linq;
using System.Threading.Tasks;

namespace MODS.Utils.TestCellChangelogUtils
{
    public class TestCellChangelogPID
    {
        [Required(ErrorMessage = "Proportional Term Required!")]
        public decimal pidP { get; set; }
        [Required(ErrorMessage = "Integral Term Required!")]
        public decimal pidI { get; set; }
        [Required(ErrorMessage = "Derivative Term Required!")]
        public decimal pidD { get; set; }
    }
}
