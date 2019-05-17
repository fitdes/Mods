using System;
using System.Collections.Generic;

namespace MODS.Utils.TestEngDb
{
    public partial class AveDataTemplate
    {
        public int AveDataId { get; set; }
        public int LocationTypeId { get; set; }
        public string SrcFileHash { get; set; }
        public DateTime? Time { get; set; }
    }
}
