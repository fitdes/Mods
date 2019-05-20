using System;
using System.Collections.Generic;

namespace MODS.Utils.TestEngDb
{
    public partial class LocationType
    {
        public LocationType()
        {
            Dyno = new HashSet<Dyno>();
            Eng = new HashSet<Eng>();
            LiveData = new HashSet<LiveData>();
            Tank = new HashSet<Tank>();
        }

        public int LocationTypeId { get; set; }
        public string LocationType1 { get; set; }

        public virtual ICollection<Dyno> Dyno { get; set; }
        public virtual ICollection<Eng> Eng { get; set; }
        public virtual ICollection<LiveData> LiveData { get; set; }
        public virtual ICollection<Tank> Tank { get; set; }
    }
}
