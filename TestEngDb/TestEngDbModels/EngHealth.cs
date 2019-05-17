using System;
using System.Collections.Generic;

namespace MODS.TestEngDbModels
{
    public partial class EngHealth
    {
        public int EngHealthId { get; set; }
        public int TestRecordId { get; set; }
        public string Plug1 { get; set; }
        public string Plug2 { get; set; }
        public string Plug3 { get; set; }
        public string Plug4 { get; set; }
        public string Plug5 { get; set; }
        public string Plug6 { get; set; }
        public string Plug7 { get; set; }
        public string Plug8 { get; set; }
        public string Plug9 { get; set; }
        public string Plug10 { get; set; }
        public string Plug11 { get; set; }
        public string Plug12 { get; set; }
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
        public DateTime HealthAdded { get; set; }
        public string HeathDesc { get; set; }
        public byte[] BoroPics { get; set; }

        public virtual TestRecord TestRecord { get; set; }
    }
}
