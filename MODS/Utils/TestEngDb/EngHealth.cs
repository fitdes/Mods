using System;
using System.Collections.Generic;

namespace MODS.Utils.TestEngDb
{
    public partial class EngHealth
    {
        public int EngHealthId { get; set; }
        public int TestRecordId { get; set; }
        public string EngHealthDesc { get; set; }
        public int EngHealthTestNo { get; set; }
        public DateTime EngHealthUpdated { get; set; }
        public string PlugCond1 { get; set; }
        public string PlugCond2 { get; set; }
        public string PlugCond3 { get; set; }
        public string PlugCond4 { get; set; }
        public string PlugCond5 { get; set; }
        public string PlugCond6 { get; set; }
        public string PlugCond7 { get; set; }
        public string PlugCond8 { get; set; }
        public string PlugCond9 { get; set; }
        public string PlugCond10 { get; set; }
        public string PlugCond11 { get; set; }
        public string PlugCond12 { get; set; }
        public decimal? CompressCyl1 { get; set; }
        public decimal? CompressCyl2 { get; set; }
        public decimal? CompressCyl3 { get; set; }
        public decimal? CompressCyl4 { get; set; }
        public decimal? CompressCyl5 { get; set; }
        public decimal? CompressCyl6 { get; set; }
        public decimal? CompressCyl7 { get; set; }
        public decimal? CompressCyl8 { get; set; }
        public decimal? CompressCyl9 { get; set; }
        public decimal? CompressCyl10 { get; set; }
        public decimal? CompressCyl11 { get; set; }
        public decimal? CompressCyl12 { get; set; }
        public decimal? LeakCyl1 { get; set; }
        public decimal? LeakCyl2 { get; set; }
        public decimal? LeakCyl3 { get; set; }
        public decimal? LeakCyl4 { get; set; }
        public decimal? LeakCyl5 { get; set; }
        public decimal? LeakCyl6 { get; set; }
        public decimal? LeakCyl7 { get; set; }
        public decimal? LeakCyl8 { get; set; }
        public decimal? LeakCyl9 { get; set; }
        public decimal? LeakCyl10 { get; set; }
        public decimal? LeakCyl11 { get; set; }
        public decimal? LeakCyl12 { get; set; }
        public decimal? PlugGap1 { get; set; }
        public decimal? PlugGap2 { get; set; }
        public decimal? PlugGap3 { get; set; }
        public decimal? PlugGap4 { get; set; }
        public decimal? PlugGap5 { get; set; }
        public decimal? PlugGap6 { get; set; }
        public decimal? PlugGap7 { get; set; }
        public decimal? PlugGap8 { get; set; }
        public decimal? PlugGap9 { get; set; }
        public decimal? PlugGap10 { get; set; }
        public decimal? PlugGap11 { get; set; }
        public decimal? PlugGap12 { get; set; }
        public decimal? PlugTorque1 { get; set; }
        public decimal? PlugTorque2 { get; set; }
        public decimal? PlugTorque3 { get; set; }
        public decimal? PlugTorque4 { get; set; }
        public decimal? PlugTorque5 { get; set; }
        public decimal? PlugTorque6 { get; set; }
        public decimal? PlugTorque7 { get; set; }
        public decimal? PlugTorque8 { get; set; }
        public decimal? PlugTorque9 { get; set; }
        public decimal? PlugTorque10 { get; set; }
        public decimal? PlugTorque11 { get; set; }
        public decimal? PlugTorque12 { get; set; }

        public virtual TestRecord TestRecord { get; set; }
    }
}
