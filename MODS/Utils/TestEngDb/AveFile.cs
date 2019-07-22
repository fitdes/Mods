using System;
using System.Collections.Generic;

namespace MODS.Utils.TestEngDb
{
    public partial class AveFile
    {
        public AveFile()
        {
            AveData = new HashSet<AveData>();
        }

        public int AveFileId { get; set; }
        public int LocationTypeId { get; set; }
        public string Md5Hash { get; set; }
        public DateTime AveFileTime { get; set; }
        public string AveFileName { get; set; }

        public virtual ICollection<AveData> AveData { get; set; }
    }
}
