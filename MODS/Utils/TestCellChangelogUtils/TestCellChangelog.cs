using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.Linq;
using System.Threading.Tasks;

namespace MODS.Utils.TestCellChangelogUtils
{
    public class TestCellChangelog
    {
        [Required(ErrorMessage = "Test Cell Required!")]
        public string Testcell { get; set; }
        [Required(ErrorMessage = "Engineer Required!")]
        public string Engineer { get; set; }
        [Required(ErrorMessage = "Work Type Required!")]
        public string WorkType { get; set; }
        [Required(ErrorMessage = "Cell Item Required!")]
        public string Item { get; set; }
        [Required(ErrorMessage = "Activity Required!")]
        public string Activity { get; set; }
        [Required(ErrorMessage = "Description Required!")]
        [RegularExpression(@"^[A-Za-z0-9 ,]{7,}$", ErrorMessage = "Please include more detail!")]
        public string Description { get; set; }
    };
}
