using System;
using System.Collections.Generic;

namespace MODS.TestEngDbModels
{
    public partial class InjConfig
    {
        public int InjConfigId { get; set; }
        public int EngId { get; set; }
        public int InjId1 { get; set; }
        public string InjLoc1 { get; set; }
        public int? InjId2 { get; set; }
        public string InjLoc2 { get; set; }
        public int? InjId3 { get; set; }
        public string InjLoc3 { get; set; }
        public int? InjId4 { get; set; }
        public string InjLoc4 { get; set; }
        public int? InjId5 { get; set; }
        public string InjLoc5 { get; set; }
        public int? InjId6 { get; set; }
        public string InjLoc6 { get; set; }
        public int? InjId7 { get; set; }
        public string InjLoc7 { get; set; }
        public int? InjId8 { get; set; }
        public string InjLoc8 { get; set; }
        public int? InjId9 { get; set; }
        public string InjLoc9 { get; set; }
        public int? InjId10 { get; set; }
        public string InjLoc10 { get; set; }
        public int? InjId11 { get; set; }
        public string InjLoc11 { get; set; }
        public int? InjId12 { get; set; }
        public string InjLoc12 { get; set; }
        public int? InjId13 { get; set; }
        public string InjLoc13 { get; set; }
        public int? InjId14 { get; set; }
        public string InjLoc14 { get; set; }
        public int? InjId15 { get; set; }
        public string InjLoc15 { get; set; }
        public int? InjId16 { get; set; }
        public string InjLoc16 { get; set; }
        public int? InjId17 { get; set; }
        public string InjLoc17 { get; set; }
        public int? InjId18 { get; set; }
        public string InjLoc18 { get; set; }
        public int? InjId19 { get; set; }
        public string InjLoc19 { get; set; }
        public int? InjId20 { get; set; }
        public string InjLoc20 { get; set; }
        public int? InjId21 { get; set; }
        public string InjLoc21 { get; set; }
        public int? InjId22 { get; set; }
        public string InjLoc22 { get; set; }
        public int? InjId23 { get; set; }
        public string InjLoc23 { get; set; }
        public int? InjId24 { get; set; }
        public string InjLoc24 { get; set; }
        public DateTime InjConfigUpdated { get; set; }

        public virtual Eng Eng { get; set; }
        public virtual Inj InjId10Navigation { get; set; }
        public virtual Inj InjId11Navigation { get; set; }
        public virtual Inj InjId12Navigation { get; set; }
        public virtual Inj InjId1Navigation { get; set; }
        public virtual Inj InjId2Navigation { get; set; }
        public virtual Inj InjId3Navigation { get; set; }
        public virtual Inj InjId4Navigation { get; set; }
        public virtual Inj InjId5Navigation { get; set; }
        public virtual Inj InjId6Navigation { get; set; }
        public virtual Inj InjId7Navigation { get; set; }
        public virtual Inj InjId8Navigation { get; set; }
        public virtual Inj InjId9Navigation { get; set; }
    }
}
