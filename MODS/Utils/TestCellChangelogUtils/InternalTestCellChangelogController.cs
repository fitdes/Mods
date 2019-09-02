using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.Linq;
using System.Threading.Tasks;

namespace MODS.Utils.TestCellChangelogUtils
{
    public class InternalTestCellChangelogController
    {
        public string ChannelType { get; set; } = "default";
        public int? ChannelNumber { get; set; } = 0;
        public string ChannelName { get; set; }
        public string NewChannelName { get; set; } = null;
        public int? NormNamesId { get; set; } = 0;
    }
}
