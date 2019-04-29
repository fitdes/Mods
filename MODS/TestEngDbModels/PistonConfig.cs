using System;
using System.Collections.Generic;

namespace MODS.TestEngDbModels
{
    public partial class PistonConfig
    {
        public int PistonConfigId { get; set; }
        public int EngId { get; set; }
        public int? PistonId1 { get; set; }
        public string PistonLoc1 { get; set; }
        public int? PistonId2 { get; set; }
        public string PistonLoc2 { get; set; }
        public int? PistonId3 { get; set; }
        public string PistonLoc3 { get; set; }
        public int? PistonId4 { get; set; }
        public string PistonLoc4 { get; set; }
        public int? PistonId5 { get; set; }
        public string PistonLoc5 { get; set; }
        public int? PistonId6 { get; set; }
        public string PistonLoc6 { get; set; }
        public int? PistonId7 { get; set; }
        public string PistonLoc7 { get; set; }
        public int? PistonId8 { get; set; }
        public string PistonLoc8 { get; set; }
        public int? PistonId9 { get; set; }
        public string PistonLoc9 { get; set; }
        public int? PistonId10 { get; set; }
        public string PistonLoc10 { get; set; }
        public int? PistonId11 { get; set; }
        public string PistonLoc11 { get; set; }
        public int? PistonId12 { get; set; }
        public string PistonLoc12 { get; set; }
        public DateTime PistonConfigUpdated { get; set; }

        public virtual Eng Eng { get; set; }
        public virtual Piston PistonId10Navigation { get; set; }
        public virtual Piston PistonId11Navigation { get; set; }
        public virtual Piston PistonId12Navigation { get; set; }
        public virtual Piston PistonId1Navigation { get; set; }
        public virtual Piston PistonId2Navigation { get; set; }
        public virtual Piston PistonId3Navigation { get; set; }
        public virtual Piston PistonId4Navigation { get; set; }
        public virtual Piston PistonId5Navigation { get; set; }
        public virtual Piston PistonId6Navigation { get; set; }
        public virtual Piston PistonId7Navigation { get; set; }
        public virtual Piston PistonId8Navigation { get; set; }
        public virtual Piston PistonId9Navigation { get; set; }
    }
}
