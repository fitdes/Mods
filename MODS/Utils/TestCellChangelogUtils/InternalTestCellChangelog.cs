using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.Linq;
using System.Threading.Tasks;

namespace MODS.Utils.TestCellChangelogUtils
{
    public class InternalTestCellChangelog
    {
        [Required(ErrorMessage = "Test Cell Required!")]
        public string Testcell { get; set; }
        [Required(ErrorMessage = "Engineer Required!")]
        public string Engineer { get; set; }
        [Required(ErrorMessage = "Work Type Required!")]
        public string WorkType { get; set; }
        [Required(ErrorMessage = "Component Required!")]
        public string Component { get; set; }
        [Required(ErrorMessage = "Activity Required!")]
        public string Activity { get; set; }
        [Required(ErrorMessage = "Description Required!")]
        [StringLength(1000, ErrorMessage = "{0} length must be between {2} and {1} characters.", MinimumLength = 5)]
        public string Description { get; set; }
    };
}
