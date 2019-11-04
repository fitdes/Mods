using System;
using System.Collections.Generic;

namespace MODS.Utils.TestEngDb
{
    public partial class LocationType
    {
        public LocationType()
        {
            CellChangelog = new HashSet<CellChangelog>();
            CellChangelogV3 = new HashSet<CellChangelogV3>();
            Eng = new HashSet<Eng>();
            LiveData = new HashSet<LiveData>();
            LiveData1 = new HashSet<LiveData1>();
            Tank = new HashSet<Tank>();
        }

        public int LocationTypeId { get; set; }
        public string LocationType1 { get; set; }

        public virtual ICollection<CellChangelog> CellChangelog { get; set; }
        public virtual ICollection<CellChangelogV3> CellChangelogV3 { get; set; }
        public virtual ICollection<Eng> Eng { get; set; }
        public virtual ICollection<LiveData> LiveData { get; set; }
        public virtual ICollection<LiveData1> LiveData1 { get; set; }
        public virtual ICollection<Tank> Tank { get; set; }
    }
}
