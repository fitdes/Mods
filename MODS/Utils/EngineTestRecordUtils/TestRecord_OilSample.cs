using System;
using System.ComponentModel.DataAnnotations;

namespace MODS.Utils.EngineTestRecordUtils
{
    public class TestRecord_OilSample
    {
        [Required(ErrorMessage = "Sample Number Required!")]
        public string BottleCode { get; set; }
        [Required(ErrorMessage = "Sample Type Required!")]
        public string Type { get; set; }
        [Required(ErrorMessage = "Time Taken Required!")]
        public DateTime TimeTaken { get; set; }
        [Required(ErrorMessage = "Test Number Required!")]
        public int TestNo { get; set; }
        [Required(ErrorMessage = "Technician Required!")]
        public string Technician { get; set; }
    }
}