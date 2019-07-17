using System;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata;

namespace MODS.Utils.TestEngDb
{
    public partial class TestEngContext : DbContext
    {
        public TestEngContext()
        {
        }

        public TestEngContext(DbContextOptions<TestEngContext> options)
            : base(options)
        {
        }

        public virtual DbSet<AveData> AveData { get; set; }
        public virtual DbSet<AveDataTemplate> AveDataTemplate { get; set; }
        public virtual DbSet<BoostingType> BoostingType { get; set; }
        public virtual DbSet<Cam> Cam { get; set; }
        public virtual DbSet<CamConfig> CamConfig { get; set; }
        public virtual DbSet<CamType> CamType { get; set; }
        public virtual DbSet<Coolant> Coolant { get; set; }
        public virtual DbSet<CoolantType> CoolantType { get; set; }
        public virtual DbSet<Dyno> Dyno { get; set; }
        public virtual DbSet<DynoTypeId> DynoTypeId { get; set; }
        public virtual DbSet<EmployeeAccessLevel> EmployeeAccessLevel { get; set; }
        public virtual DbSet<EmployeePasswordResets> EmployeePasswordResets { get; set; }
        public virtual DbSet<Employees> Employees { get; set; }
        public virtual DbSet<Eng> Eng { get; set; }
        public virtual DbSet<EngHealth> EngHealth { get; set; }
        public virtual DbSet<EngType> EngType { get; set; }
        public virtual DbSet<FuelType> FuelType { get; set; }
        public virtual DbSet<Head> Head { get; set; }
        public virtual DbSet<HeadConfig> HeadConfig { get; set; }
        public virtual DbSet<HeadMeas> HeadMeas { get; set; }
        public virtual DbSet<HeadType> HeadType { get; set; }
        public virtual DbSet<Inj> Inj { get; set; }
        public virtual DbSet<InjConfig> InjConfig { get; set; }
        public virtual DbSet<InjType> InjType { get; set; }
        public virtual DbSet<LiveData> LiveData { get; set; }
        public virtual DbSet<LocationType> LocationType { get; set; }
        public virtual DbSet<Manufacturer> Manufacturer { get; set; }
        public virtual DbSet<NormNames> NormNames { get; set; }
        public virtual DbSet<Oil> Oil { get; set; }
        public virtual DbSet<OilMeas> OilMeas { get; set; }
        public virtual DbSet<OilType> OilType { get; set; }
        public virtual DbSet<Piston> Piston { get; set; }
        public virtual DbSet<PistonConfig> PistonConfig { get; set; }
        public virtual DbSet<PistonMeas> PistonMeas { get; set; }
        public virtual DbSet<PistonType> PistonType { get; set; }
        public virtual DbSet<Project> Project { get; set; }
        public virtual DbSet<ServiceMessage> ServiceMessage { get; set; }
        public virtual DbSet<Tank> Tank { get; set; }
        public virtual DbSet<TankMeas> TankMeas { get; set; }
        public virtual DbSet<TankType> TankType { get; set; }
        public virtual DbSet<TestRecord> TestRecord { get; set; }
        public virtual DbSet<TurbConfig> TurbConfig { get; set; }
        public virtual DbSet<TurbType> TurbType { get; set; }
        public virtual DbSet<Turbo> Turbo { get; set; }
        public virtual DbSet<Wis> Wis { get; set; }
        public virtual DbSet<WisLocal> WisLocal { get; set; }

		public static string GetConnectionString()
		{
			return Startup.ConnectionString;
		}

		protected override void OnConfiguring(DbContextOptionsBuilder optionsBuilder)
		{
			if (!optionsBuilder.IsConfigured)
			{
				var con = GetConnectionString();
				optionsBuilder.UseSqlServer(con);
			}
		}

		protected override void OnModelCreating(ModelBuilder modelBuilder)
        {
            modelBuilder.HasAnnotation("ProductVersion", "2.2.4-servicing-10062");

            modelBuilder.Entity<AveData>(entity =>
            {
                entity.ToTable("aveData");

                entity.Property(e => e.AveDataId).HasColumnName("aveDataId");

                entity.Property(e => e.Acamex1)
                    .HasColumnName("acamex1")
                    .HasColumnType("decimal(18, 4)")
                    .HasDefaultValueSql("((0))");

                entity.Property(e => e.Acamin1)
                    .HasColumnName("acamin1")
                    .HasColumnType("decimal(18, 4)")
                    .HasDefaultValueSql("((0))");

                entity.Property(e => e.ActmodTrqclth)
                    .HasColumnName("actmod_trqclth")
                    .HasColumnType("decimal(18, 4)")
                    .HasDefaultValueSql("((0))");

                entity.Property(e => e.ActmodTrqcrs)
                    .HasColumnName("actmod_trqcrs")
                    .HasColumnType("decimal(18, 4)")
                    .HasDefaultValueSql("((0))");

                entity.Property(e => e.AfsMairpercyl)
                    .HasColumnName("afs_mairpercyl")
                    .HasColumnType("decimal(18, 4)")
                    .HasDefaultValueSql("((0))");

                entity.Property(e => e.AfsMfmeasb1)
                    .HasColumnName("afs_mfmeasb1")
                    .HasColumnType("decimal(18, 4)")
                    .HasDefaultValueSql("((0))");

                entity.Property(e => e.AfsMfmeasb2)
                    .HasColumnName("afs_mfmeasb2")
                    .HasColumnType("decimal(18, 4)")
                    .HasDefaultValueSql("((0))");

                entity.Property(e => e.Ainjectionstart)
                    .HasColumnName("ainjectionstart")
                    .HasColumnType("decimal(18, 4)")
                    .HasDefaultValueSql("((0))");

                entity.Property(e => e.Ainjectionstartl1)
                    .HasColumnName("ainjectionstartl1")
                    .HasColumnType("decimal(18, 4)")
                    .HasDefaultValueSql("((0))");

                entity.Property(e => e.Ainjectionstartl2)
                    .HasColumnName("ainjectionstartl2")
                    .HasColumnType("decimal(18, 4)")
                    .HasDefaultValueSql("((0))");

                entity.Property(e => e.AirboxAirinpress)
                    .HasColumnName("airbox_airinpress")
                    .HasColumnType("decimal(18, 4)")
                    .HasDefaultValueSql("((0))");

                entity.Property(e => e.AirboxAirinpressLh)
                    .HasColumnName("airbox_airinpress_lh")
                    .HasColumnType("decimal(18, 4)")
                    .HasDefaultValueSql("((0))");

                entity.Property(e => e.AirboxAirinpressRh)
                    .HasColumnName("airbox_airinpress_rh")
                    .HasColumnType("decimal(18, 4)")
                    .HasDefaultValueSql("((0))");

                entity.Property(e => e.AirboxAirintemp)
                    .HasColumnName("airbox_airintemp")
                    .HasColumnType("decimal(18, 4)")
                    .HasDefaultValueSql("((0))");

                entity.Property(e => e.AirboxAirintempDup1)
                    .HasColumnName("airbox_airintemp_dup1")
                    .HasColumnType("decimal(18, 4)")
                    .HasDefaultValueSql("((0))");

                entity.Property(e => e.AirboxAirintempDup2)
                    .HasColumnName("airbox_airintemp_dup2")
                    .HasColumnType("decimal(18, 4)")
                    .HasDefaultValueSql("((0))");

                entity.Property(e => e.AirboxAirintempLh)
                    .HasColumnName("airbox_airintemp_lh")
                    .HasColumnType("decimal(18, 4)")
                    .HasDefaultValueSql("((0))");

                entity.Property(e => e.AirboxAirintempLhDup1)
                    .HasColumnName("airbox_airintemp_lh_dup1")
                    .HasColumnType("decimal(18, 4)")
                    .HasDefaultValueSql("((0))");

                entity.Property(e => e.AirboxAirintempRh)
                    .HasColumnName("airbox_airintemp_rh")
                    .HasColumnType("decimal(18, 4)")
                    .HasDefaultValueSql("((0))");

                entity.Property(e => e.AirboxAirintempRhDup1)
                    .HasColumnName("airbox_airintemp_rh_dup1")
                    .HasColumnType("decimal(18, 4)")
                    .HasDefaultValueSql("((0))");

                entity.Property(e => e.AirboxAiroutpress)
                    .HasColumnName("airbox_airoutpress")
                    .HasColumnType("decimal(18, 4)")
                    .HasDefaultValueSql("((0))");

                entity.Property(e => e.AirboxAiroutpressLh)
                    .HasColumnName("airbox_airoutpress_lh")
                    .HasColumnType("decimal(18, 4)")
                    .HasDefaultValueSql("((0))");

                entity.Property(e => e.AirboxAiroutpressRh)
                    .HasColumnName("airbox_airoutpress_rh")
                    .HasColumnType("decimal(18, 4)")
                    .HasDefaultValueSql("((0))");

                entity.Property(e => e.AirboxAiroutpressaLh)
                    .HasColumnName("airbox_airoutpressa_lh")
                    .HasColumnType("decimal(18, 4)")
                    .HasDefaultValueSql("((0))");

                entity.Property(e => e.AirboxAirouttemp)
                    .HasColumnName("airbox_airouttemp")
                    .HasColumnType("decimal(18, 4)")
                    .HasDefaultValueSql("((0))");

                entity.Property(e => e.AirboxAirouttempLh)
                    .HasColumnName("airbox_airouttemp_lh")
                    .HasColumnType("decimal(18, 4)")
                    .HasDefaultValueSql("((0))");

                entity.Property(e => e.AirboxAirouttempRh)
                    .HasColumnName("airbox_airouttemp_rh")
                    .HasColumnType("decimal(18, 4)")
                    .HasDefaultValueSql("((0))");

                entity.Property(e => e.AirboxfilterAirinpress)
                    .HasColumnName("airboxfilter_airinpress")
                    .HasColumnType("decimal(18, 4)")
                    .HasDefaultValueSql("((0))");

                entity.Property(e => e.AirboxfilterAirintemp)
                    .HasColumnName("airboxfilter_airintemp")
                    .HasColumnType("decimal(18, 4)")
                    .HasDefaultValueSql("((0))");

                entity.Property(e => e.AirboxfilterAiroutpress)
                    .HasColumnName("airboxfilter_airoutpress")
                    .HasColumnType("decimal(18, 4)")
                    .HasDefaultValueSql("((0))");

                entity.Property(e => e.AirboxfilterAirouttemp)
                    .HasColumnName("airboxfilter_airouttemp")
                    .HasColumnType("decimal(18, 4)")
                    .HasDefaultValueSql("((0))");

                entity.Property(e => e.Airfuelratiobrett)
                    .HasColumnName("airfuelratiobrett")
                    .HasColumnType("decimal(18, 4)")
                    .HasDefaultValueSql("((0))");

                entity.Property(e => e.AirfuelratiobrettDup1)
                    .HasColumnName("airfuelratiobrett_dup1")
                    .HasColumnType("decimal(18, 4)")
                    .HasDefaultValueSql("((0))");

                entity.Property(e => e.AirmodFlgadpneivcMp)
                    .HasColumnName("airmod_flgadpneivc_mp")
                    .HasColumnType("decimal(18, 4)")
                    .HasDefaultValueSql("((0))");

                entity.Property(e => e.AirmodFlgadpnfulllftMp)
                    .HasColumnName("airmod_flgadpnfulllft_mp")
                    .HasColumnType("decimal(18, 4)")
                    .HasDefaultValueSql("((0))");

                entity.Property(e => e.AppR)
                    .HasColumnName("app_r")
                    .HasColumnType("decimal(18, 4)")
                    .HasDefaultValueSql("((0))");

                entity.Property(e => e.ApplicationFault)
                    .HasColumnName("application_fault")
                    .HasColumnType("decimal(18, 4)")
                    .HasDefaultValueSql("((0))");

                entity.Property(e => e.ApplicationFaultDup1)
                    .HasColumnName("application_fault_dup1")
                    .HasColumnType("decimal(18, 4)")
                    .HasDefaultValueSql("((0))");

                entity.Property(e => e.Athrottle)
                    .HasColumnName("athrottle")
                    .HasColumnType("decimal(18, 4)")
                    .HasDefaultValueSql("((0))");

                entity.Property(e => e.AtmosPressCorr)
                    .HasColumnName("atmos_press__corr_")
                    .HasColumnType("decimal(18, 4)")
                    .HasDefaultValueSql("((0))");

                entity.Property(e => e.AtmosPressObs)
                    .HasColumnName("atmos_press__obs_")
                    .HasColumnType("decimal(18, 4)")
                    .HasDefaultValueSql("((0))");

                entity.Property(e => e.AveragingPeriod)
                    .HasColumnName("averaging_period")
                    .HasColumnType("decimal(18, 4)")
                    .HasDefaultValueSql("((0))");

                entity.Property(e => e.BFgkfhstMsg)
                    .HasColumnName("b_fgkfhst_msg")
                    .HasColumnType("decimal(18, 4)")
                    .HasDefaultValueSql("((0))");

                entity.Property(e => e.BFlbtsgas)
                    .HasColumnName("b_flbtsgas")
                    .HasColumnType("decimal(18, 4)")
                    .HasDefaultValueSql("((0))");

                entity.Property(e => e.BFlbtskat)
                    .HasColumnName("b_flbtskat")
                    .HasColumnType("decimal(18, 4)")
                    .HasDefaultValueSql("((0))");

                entity.Property(e => e.BFpwdkapMsg)
                    .HasColumnName("b_fpwdkap_msg")
                    .HasColumnType("decimal(18, 4)")
                    .HasDefaultValueSql("((0))");

                entity.Property(e => e.BHldstfwMsg)
                    .HasColumnName("b_hldstfw_msg")
                    .HasColumnType("decimal(18, 4)")
                    .HasDefaultValueSql("((0))");

                entity.Property(e => e.BLdrMsg)
                    .HasColumnName("b_ldr_msg")
                    .HasColumnType("decimal(18, 4)")
                    .HasDefaultValueSql("((0))");

                entity.Property(e => e.BPvdggMsg)
                    .HasColumnName("b_pvdgg_msg")
                    .HasColumnType("decimal(18, 4)")
                    .HasDefaultValueSql("((0))");

                entity.Property(e => e.BWdksapMsg)
                    .HasColumnName("b_wdksap_msg")
                    .HasColumnType("decimal(18, 4)")
                    .HasDefaultValueSql("((0))");

                entity.Property(e => e.BZwapplMsg)
                    .HasColumnName("b_zwappl_msg")
                    .HasColumnType("decimal(18, 4)")
                    .HasDefaultValueSql("((0))");

                entity.Property(e => e.BattChargerAmp)
                    .HasColumnName("BattCharger_Amp")
                    .HasColumnType("decimal(18, 4)")
                    .HasDefaultValueSql("((0))");

                entity.Property(e => e.BattVolt)
                    .HasColumnName("Batt_Volt")
                    .HasColumnType("decimal(18, 4)")
                    .HasDefaultValueSql("((0))");

                entity.Property(e => e.BatteryVoltage)
                    .HasColumnName("battery_voltage")
                    .HasColumnType("decimal(18, 4)")
                    .HasDefaultValueSql("((0))");

                entity.Property(e => e.BattuUsens)
                    .HasColumnName("battu_usens")
                    .HasColumnType("decimal(18, 4)")
                    .HasDefaultValueSql("((0))");

                entity.Property(e => e.BlockCltinpress)
                    .HasColumnName("block_cltinpress")
                    .HasColumnType("decimal(18, 4)")
                    .HasDefaultValueSql("((0))");

                entity.Property(e => e.BlockCltintemp)
                    .HasColumnName("block_cltintemp")
                    .HasColumnType("decimal(18, 4)")
                    .HasDefaultValueSql("((0))");

                entity.Property(e => e.BlockCltouttemp)
                    .HasColumnName("block_cltouttemp")
                    .HasColumnType("decimal(18, 4)")
                    .HasDefaultValueSql("((0))");

                entity.Property(e => e.BlowbyGasflow)
                    .HasColumnName("blowby_gasflow")
                    .HasColumnType("decimal(18, 4)")
                    .HasDefaultValueSql("((0))");

                entity.Property(e => e.BlowbyOriDp)
                    .HasColumnName("blowby__ori__dp")
                    .HasColumnType("decimal(18, 4)")
                    .HasDefaultValueSql("((0))");

                entity.Property(e => e.BlowbyflGasflow)
                    .HasColumnName("blowbyfl_gasflow")
                    .HasColumnType("decimal(18, 4)")
                    .HasDefaultValueSql("((0))");

                entity.Property(e => e.BlowbyflGasflowDup1)
                    .HasColumnName("blowbyfl_gasflow_dup1")
                    .HasColumnType("decimal(18, 4)")
                    .HasDefaultValueSql("((0))");

                entity.Property(e => e.CabhxCltflow)
                    .HasColumnName("cabhx_cltflow")
                    .HasColumnType("decimal(18, 4)")
                    .HasDefaultValueSql("((0))");

                entity.Property(e => e.CacAirinpress)
                    .HasColumnName("cac_airinpress")
                    .HasColumnType("decimal(18, 4)")
                    .HasDefaultValueSql("((0))");

                entity.Property(e => e.CacAirinpressDup1)
                    .HasColumnName("cac_airinpress_dup1")
                    .HasColumnType("decimal(18, 4)")
                    .HasDefaultValueSql("((0))");

                entity.Property(e => e.CacAirinpressLh)
                    .HasColumnName("cac_airinpress_lh")
                    .HasColumnType("decimal(18, 4)")
                    .HasDefaultValueSql("((0))");

                entity.Property(e => e.CacAirinpressRh)
                    .HasColumnName("cac_airinpress_rh")
                    .HasColumnType("decimal(18, 4)")
                    .HasDefaultValueSql("((0))");

                entity.Property(e => e.CacAirinpressabs)
                    .HasColumnName("cac_airinpressabs")
                    .HasColumnType("decimal(18, 4)")
                    .HasDefaultValueSql("((0))");

                entity.Property(e => e.CacAirintemp)
                    .HasColumnName("cac_airintemp")
                    .HasColumnType("decimal(18, 4)")
                    .HasDefaultValueSql("((0))");

                entity.Property(e => e.CacAirintempDup1)
                    .HasColumnName("cac_airintemp_dup1")
                    .HasColumnType("decimal(18, 4)")
                    .HasDefaultValueSql("((0))");

                entity.Property(e => e.CacAirintempLh)
                    .HasColumnName("cac_airintemp_lh")
                    .HasColumnType("decimal(18, 4)")
                    .HasDefaultValueSql("((0))");

                entity.Property(e => e.CacAirintempLhDup1)
                    .HasColumnName("cac_airintemp_lh_dup1")
                    .HasColumnType("decimal(18, 4)")
                    .HasDefaultValueSql("((0))");

                entity.Property(e => e.CacAirintempRh)
                    .HasColumnName("cac_airintemp_rh")
                    .HasColumnType("decimal(18, 4)")
                    .HasDefaultValueSql("((0))");

                entity.Property(e => e.CacAirintempRhDup1)
                    .HasColumnName("cac_airintemp_rh_dup1")
                    .HasColumnType("decimal(18, 4)")
                    .HasDefaultValueSql("((0))");

                entity.Property(e => e.CacAiroutpress)
                    .HasColumnName("cac_airoutpress")
                    .HasColumnType("decimal(18, 4)")
                    .HasDefaultValueSql("((0))");

                entity.Property(e => e.CacAiroutpressDup1)
                    .HasColumnName("cac_airoutpress_dup1")
                    .HasColumnType("decimal(18, 4)")
                    .HasDefaultValueSql("((0))");

                entity.Property(e => e.CacAiroutpressLh)
                    .HasColumnName("cac_airoutpress_lh")
                    .HasColumnType("decimal(18, 4)")
                    .HasDefaultValueSql("((0))");

                entity.Property(e => e.CacAiroutpressRh)
                    .HasColumnName("cac_airoutpress_rh")
                    .HasColumnType("decimal(18, 4)")
                    .HasDefaultValueSql("((0))");

                entity.Property(e => e.CacAiroutpressabs)
                    .HasColumnName("cac_airoutpressabs")
                    .HasColumnType("decimal(18, 4)")
                    .HasDefaultValueSql("((0))");

                entity.Property(e => e.CacAirouttemp)
                    .HasColumnName("cac_airouttemp")
                    .HasColumnType("decimal(18, 4)")
                    .HasDefaultValueSql("((0))");

                entity.Property(e => e.CacAirouttempDup1)
                    .HasColumnName("cac_airouttemp_dup1")
                    .HasColumnType("decimal(18, 4)")
                    .HasDefaultValueSql("((0))");

                entity.Property(e => e.CacAirouttempLh)
                    .HasColumnName("cac_airouttemp_lh")
                    .HasColumnType("decimal(18, 4)")
                    .HasDefaultValueSql("((0))");

                entity.Property(e => e.CacAirouttempRh)
                    .HasColumnName("cac_airouttemp_rh")
                    .HasColumnType("decimal(18, 4)")
                    .HasDefaultValueSql("((0))");

                entity.Property(e => e.CacCltflow)
                    .HasColumnName("cac_cltflow")
                    .HasColumnType("decimal(18, 4)")
                    .HasDefaultValueSql("((0))");

                entity.Property(e => e.CacCltinpress)
                    .HasColumnName("cac_cltinpress")
                    .HasColumnType("decimal(18, 4)")
                    .HasDefaultValueSql("((0))");

                entity.Property(e => e.CacCltintemp)
                    .HasColumnName("cac_cltintemp")
                    .HasColumnType("decimal(18, 4)")
                    .HasDefaultValueSql("((0))");

                entity.Property(e => e.CacCltintempLh)
                    .HasColumnName("cac_cltintemp_lh")
                    .HasColumnType("decimal(18, 4)")
                    .HasDefaultValueSql("((0))");

                entity.Property(e => e.CacCltintempRh)
                    .HasColumnName("cac_cltintemp_rh")
                    .HasColumnType("decimal(18, 4)")
                    .HasDefaultValueSql("((0))");

                entity.Property(e => e.CacCltoutpress)
                    .HasColumnName("cac_cltoutpress")
                    .HasColumnType("decimal(18, 4)")
                    .HasDefaultValueSql("((0))");

                entity.Property(e => e.CacCltouttemp)
                    .HasColumnName("cac_cltouttemp")
                    .HasColumnType("decimal(18, 4)")
                    .HasDefaultValueSql("((0))");

                entity.Property(e => e.CacCltouttempLh)
                    .HasColumnName("cac_cltouttemp_lh")
                    .HasColumnType("decimal(18, 4)")
                    .HasDefaultValueSql("((0))");

                entity.Property(e => e.CacCltouttempRh)
                    .HasColumnName("cac_cltouttemp_rh")
                    .HasColumnType("decimal(18, 4)")
                    .HasDefaultValueSql("((0))");

                entity.Property(e => e.CachtCltflow)
                    .HasColumnName("cacht_cltflow")
                    .HasColumnType("decimal(18, 4)")
                    .HasDefaultValueSql("((0))");

                entity.Property(e => e.CachtCltinpress)
                    .HasColumnName("cacht_cltinpress")
                    .HasColumnType("decimal(18, 4)")
                    .HasDefaultValueSql("((0))");

                entity.Property(e => e.CachtCltinpressg)
                    .HasColumnName("cacht_cltinpressg")
                    .HasColumnType("decimal(18, 4)")
                    .HasDefaultValueSql("((0))");

                entity.Property(e => e.CachtCltintemp)
                    .HasColumnName("cacht_cltintemp")
                    .HasColumnType("decimal(18, 4)")
                    .HasDefaultValueSql("((0))");

                entity.Property(e => e.CachtCltoutpress)
                    .HasColumnName("cacht_cltoutpress")
                    .HasColumnType("decimal(18, 4)")
                    .HasDefaultValueSql("((0))");

                entity.Property(e => e.CachtCltoutpressg)
                    .HasColumnName("cacht_cltoutpressg")
                    .HasColumnType("decimal(18, 4)")
                    .HasDefaultValueSql("((0))");

                entity.Property(e => e.CachtCltouttemp)
                    .HasColumnName("cacht_cltouttemp")
                    .HasColumnType("decimal(18, 4)")
                    .HasDefaultValueSql("((0))");

                entity.Property(e => e.CacltCltflow)
                    .HasColumnName("caclt_cltflow")
                    .HasColumnType("decimal(18, 4)")
                    .HasDefaultValueSql("((0))");

                entity.Property(e => e.CacltCltinpress)
                    .HasColumnName("caclt_cltinpress")
                    .HasColumnType("decimal(18, 4)")
                    .HasDefaultValueSql("((0))");

                entity.Property(e => e.CacltCltinpressg)
                    .HasColumnName("caclt_cltinpressg")
                    .HasColumnType("decimal(18, 4)")
                    .HasDefaultValueSql("((0))");

                entity.Property(e => e.CacltCltintemp)
                    .HasColumnName("caclt_cltintemp")
                    .HasColumnType("decimal(18, 4)")
                    .HasDefaultValueSql("((0))");

                entity.Property(e => e.CacltCltoutpress)
                    .HasColumnName("caclt_cltoutpress")
                    .HasColumnType("decimal(18, 4)")
                    .HasDefaultValueSql("((0))");

                entity.Property(e => e.CacltCltoutpressg)
                    .HasColumnName("caclt_cltoutpressg")
                    .HasColumnType("decimal(18, 4)")
                    .HasDefaultValueSql("((0))");

                entity.Property(e => e.CacltCltouttemp)
                    .HasColumnName("caclt_cltouttemp")
                    .HasColumnType("decimal(18, 4)")
                    .HasDefaultValueSql("((0))");

                entity.Property(e => e.Cat01Co2inconcdry)
                    .HasColumnName("cat01_co2inconcdry")
                    .HasColumnType("decimal(18, 4)")
                    .HasDefaultValueSql("((0))");

                entity.Property(e => e.Cat01Co2inconcdryDup1)
                    .HasColumnName("cat01_co2inconcdry_dup1")
                    .HasColumnType("decimal(18, 4)")
                    .HasDefaultValueSql("((0))");

                entity.Property(e => e.Cat01Co2inconcwet)
                    .HasColumnName("cat01_co2inconcwet")
                    .HasColumnType("decimal(18, 4)")
                    .HasDefaultValueSql("((0))");

                entity.Property(e => e.Cat01Cohighinbs)
                    .HasColumnName("cat01_cohighinbs")
                    .HasColumnType("decimal(18, 4)")
                    .HasDefaultValueSql("((0))");

                entity.Property(e => e.Cat01Cohighinconcdry)
                    .HasColumnName("cat01_cohighinconcdry")
                    .HasColumnType("decimal(18, 4)")
                    .HasDefaultValueSql("((0))");

                entity.Property(e => e.Cat01CohighinconcdryDup1)
                    .HasColumnName("cat01_cohighinconcdry_dup1")
                    .HasColumnType("decimal(18, 4)")
                    .HasDefaultValueSql("((0))");

                entity.Property(e => e.Cat01Cohighinconcwet)
                    .HasColumnName("cat01_cohighinconcwet")
                    .HasColumnType("decimal(18, 4)")
                    .HasDefaultValueSql("((0))");

                entity.Property(e => e.Cat01CohighinconcwetDup1)
                    .HasColumnName("cat01_cohighinconcwet_dup1")
                    .HasColumnType("decimal(18, 4)")
                    .HasDefaultValueSql("((0))");

                entity.Property(e => e.Cat01Cohighinflowbs)
                    .HasColumnName("cat01_cohighinflowbs")
                    .HasColumnType("decimal(18, 4)")
                    .HasDefaultValueSql("((0))");

                entity.Property(e => e.Cat01Gasinlambdala3)
                    .HasColumnName("cat01_gasinlambdala3")
                    .HasColumnType("decimal(18, 4)")
                    .HasDefaultValueSql("((0))");

                entity.Property(e => e.Cat01Gasinlambdala3Dup1)
                    .HasColumnName("cat01_gasinlambdala3_dup1")
                    .HasColumnType("decimal(18, 4)")
                    .HasDefaultValueSql("((0))");

                entity.Property(e => e.Cat01Gasinlambdala3Dup2)
                    .HasColumnName("cat01_gasinlambdala3_dup2")
                    .HasColumnType("decimal(18, 4)")
                    .HasDefaultValueSql("((0))");

                entity.Property(e => e.Cat01Gasinpress)
                    .HasColumnName("cat01_gasinpress")
                    .HasColumnType("decimal(18, 4)")
                    .HasDefaultValueSql("((0))");

                entity.Property(e => e.Cat01GasinpressDup1)
                    .HasColumnName("cat01_gasinpress_dup1")
                    .HasColumnType("decimal(18, 4)")
                    .HasDefaultValueSql("((0))");

                entity.Property(e => e.Cat01GasinpressLh)
                    .HasColumnName("cat01_gasinpress_lh")
                    .HasColumnType("decimal(18, 4)")
                    .HasDefaultValueSql("((0))");

                entity.Property(e => e.Cat01GasinpressRh)
                    .HasColumnName("cat01_gasinpress_rh")
                    .HasColumnType("decimal(18, 4)")
                    .HasDefaultValueSql("((0))");

                entity.Property(e => e.Cat01Gasinpressg)
                    .HasColumnName("cat01_gasinpressg")
                    .HasColumnType("decimal(18, 4)")
                    .HasDefaultValueSql("((0))");

                entity.Property(e => e.Cat01Gasintemp)
                    .HasColumnName("cat01_gasintemp")
                    .HasColumnType("decimal(18, 4)")
                    .HasDefaultValueSql("((0))");

                entity.Property(e => e.Cat01GasintempDup1)
                    .HasColumnName("cat01_gasintemp_dup1")
                    .HasColumnType("decimal(18, 4)")
                    .HasDefaultValueSql("((0))");

                entity.Property(e => e.Cat01GasintempLh)
                    .HasColumnName("cat01_gasintemp_lh")
                    .HasColumnType("decimal(18, 4)")
                    .HasDefaultValueSql("((0))");

                entity.Property(e => e.Cat01GasintempLhDup1)
                    .HasColumnName("cat01_gasintemp_lh_dup1")
                    .HasColumnType("decimal(18, 4)")
                    .HasDefaultValueSql("((0))");

                entity.Property(e => e.Cat01GasintempRh)
                    .HasColumnName("cat01_gasintemp_rh")
                    .HasColumnType("decimal(18, 4)")
                    .HasDefaultValueSql("((0))");

                entity.Property(e => e.Cat01GasintempRhDup1)
                    .HasColumnName("cat01_gasintemp_rh_dup1")
                    .HasColumnType("decimal(18, 4)")
                    .HasDefaultValueSql("((0))");

                entity.Property(e => e.Cat01Gasoutpress)
                    .HasColumnName("cat01_gasoutpress")
                    .HasColumnType("decimal(18, 4)")
                    .HasDefaultValueSql("((0))");

                entity.Property(e => e.Cat01GasoutpressDup1)
                    .HasColumnName("cat01_gasoutpress_dup1")
                    .HasColumnType("decimal(18, 4)")
                    .HasDefaultValueSql("((0))");

                entity.Property(e => e.Cat01Gasoutpressg)
                    .HasColumnName("cat01_gasoutpressg")
                    .HasColumnType("decimal(18, 4)")
                    .HasDefaultValueSql("((0))");

                entity.Property(e => e.Cat01Gasouttemp)
                    .HasColumnName("cat01_gasouttemp")
                    .HasColumnType("decimal(18, 4)")
                    .HasDefaultValueSql("((0))");

                entity.Property(e => e.Cat01GasouttempDup1)
                    .HasColumnName("cat01_gasouttemp_dup1")
                    .HasColumnType("decimal(18, 4)")
                    .HasDefaultValueSql("((0))");

                entity.Property(e => e.Cat01GasouttempLh)
                    .HasColumnName("cat01_gasouttemp_lh")
                    .HasColumnType("decimal(18, 4)")
                    .HasDefaultValueSql("((0))");

                entity.Property(e => e.Cat01GasouttempRh)
                    .HasColumnName("cat01_gasouttemp_rh")
                    .HasColumnType("decimal(18, 4)")
                    .HasDefaultValueSql("((0))");

                entity.Property(e => e.Cat01Lambdainla3)
                    .HasColumnName("cat01_lambdainla3")
                    .HasColumnType("decimal(18, 4)")
                    .HasDefaultValueSql("((0))");

                entity.Property(e => e.Cat01Noxinbs)
                    .HasColumnName("cat01_noxinbs")
                    .HasColumnType("decimal(18, 4)")
                    .HasDefaultValueSql("((0))");

                entity.Property(e => e.Cat01Noxinconcdry)
                    .HasColumnName("cat01_noxinconcdry")
                    .HasColumnType("decimal(18, 4)")
                    .HasDefaultValueSql("((0))");

                entity.Property(e => e.Cat01NoxinconcdryDup1)
                    .HasColumnName("cat01_noxinconcdry_dup1")
                    .HasColumnType("decimal(18, 4)")
                    .HasDefaultValueSql("((0))");

                entity.Property(e => e.Cat01Noxinconcfast)
                    .HasColumnName("cat01_noxinconcfast")
                    .HasColumnType("decimal(18, 4)")
                    .HasDefaultValueSql("((0))");

                entity.Property(e => e.Cat01Noxinconcwet)
                    .HasColumnName("cat01_noxinconcwet")
                    .HasColumnType("decimal(18, 4)")
                    .HasDefaultValueSql("((0))");

                entity.Property(e => e.Cat01Noxinflowbs)
                    .HasColumnName("cat01_noxinflowbs")
                    .HasColumnType("decimal(18, 4)")
                    .HasDefaultValueSql("((0))");

                entity.Property(e => e.Cat01O2inconcdry)
                    .HasColumnName("cat01_o2inconcdry")
                    .HasColumnType("decimal(18, 4)")
                    .HasDefaultValueSql("((0))");

                entity.Property(e => e.Cat01O2inconcdryDup1)
                    .HasColumnName("cat01_o2inconcdry_dup1")
                    .HasColumnType("decimal(18, 4)")
                    .HasDefaultValueSql("((0))");

                entity.Property(e => e.Cat01O2inconcwet)
                    .HasColumnName("cat01_o2inconcwet")
                    .HasColumnType("decimal(18, 4)")
                    .HasDefaultValueSql("((0))");

                entity.Property(e => e.Cat01Thcinbs)
                    .HasColumnName("cat01_thcinbs")
                    .HasColumnType("decimal(18, 4)")
                    .HasDefaultValueSql("((0))");

                entity.Property(e => e.Cat01Thcinconcdry)
                    .HasColumnName("cat01_thcinconcdry")
                    .HasColumnType("decimal(18, 4)")
                    .HasDefaultValueSql("((0))");

                entity.Property(e => e.Cat01ThcinconcdryDup1)
                    .HasColumnName("cat01_thcinconcdry_dup1")
                    .HasColumnType("decimal(18, 4)")
                    .HasDefaultValueSql("((0))");

                entity.Property(e => e.Cat01Thcinconcwet)
                    .HasColumnName("cat01_thcinconcwet")
                    .HasColumnType("decimal(18, 4)")
                    .HasDefaultValueSql("((0))");

                entity.Property(e => e.Cat01Thcinflowbs)
                    .HasColumnName("cat01_thcinflowbs")
                    .HasColumnType("decimal(18, 4)")
                    .HasDefaultValueSql("((0))");

                entity.Property(e => e.Cat02Gasinpress)
                    .HasColumnName("cat02_gasinpress")
                    .HasColumnType("decimal(18, 4)")
                    .HasDefaultValueSql("((0))");

                entity.Property(e => e.Cat02GasinpressDup1)
                    .HasColumnName("cat02_gasinpress_dup1")
                    .HasColumnType("decimal(18, 4)")
                    .HasDefaultValueSql("((0))");

                entity.Property(e => e.Cat02Gasintemp)
                    .HasColumnName("cat02_gasintemp")
                    .HasColumnType("decimal(18, 4)")
                    .HasDefaultValueSql("((0))");

                entity.Property(e => e.Cat02GasintempDup1)
                    .HasColumnName("cat02_gasintemp_dup1")
                    .HasColumnType("decimal(18, 4)")
                    .HasDefaultValueSql("((0))");

                entity.Property(e => e.Cat02Gasoutpress)
                    .HasColumnName("cat02_gasoutpress")
                    .HasColumnType("decimal(18, 4)")
                    .HasDefaultValueSql("((0))");

                entity.Property(e => e.Cat02GasoutpressDup1)
                    .HasColumnName("cat02_gasoutpress_dup1")
                    .HasColumnType("decimal(18, 4)")
                    .HasDefaultValueSql("((0))");

                entity.Property(e => e.Cat02GasoutpressLh)
                    .HasColumnName("cat02_gasoutpress_lh")
                    .HasColumnType("decimal(18, 4)")
                    .HasDefaultValueSql("((0))");

                entity.Property(e => e.Cat02GasoutpressRh)
                    .HasColumnName("cat02_gasoutpress_rh")
                    .HasColumnType("decimal(18, 4)")
                    .HasDefaultValueSql("((0))");

                entity.Property(e => e.Cat02Gasouttemp)
                    .HasColumnName("cat02_gasouttemp")
                    .HasColumnType("decimal(18, 4)")
                    .HasDefaultValueSql("((0))");

                entity.Property(e => e.Cat02GasouttempDup1)
                    .HasColumnName("cat02_gasouttemp_dup1")
                    .HasColumnType("decimal(18, 4)")
                    .HasDefaultValueSql("((0))");

                entity.Property(e => e.Cat02GasouttempLh)
                    .HasColumnName("cat02_gasouttemp_lh")
                    .HasColumnType("decimal(18, 4)")
                    .HasDefaultValueSql("((0))");

                entity.Property(e => e.Cat02GasouttempRh)
                    .HasColumnName("cat02_gasouttemp_rh")
                    .HasColumnType("decimal(18, 4)")
                    .HasDefaultValueSql("((0))");

                entity.Property(e => e.Catbrick01Temp)
                    .HasColumnName("catbrick01_temp")
                    .HasColumnType("decimal(18, 4)")
                    .HasDefaultValueSql("((0))");

                entity.Property(e => e.Catbrick01TempDup1)
                    .HasColumnName("catbrick01_temp_dup1")
                    .HasColumnType("decimal(18, 4)")
                    .HasDefaultValueSql("((0))");

                entity.Property(e => e.Catbrick01TempDup2)
                    .HasColumnName("catbrick01_temp_dup2")
                    .HasColumnType("decimal(18, 4)")
                    .HasDefaultValueSql("((0))");

                entity.Property(e => e.Catbrick02Temp)
                    .HasColumnName("catbrick02_temp")
                    .HasColumnType("decimal(18, 4)")
                    .HasDefaultValueSql("((0))");

                entity.Property(e => e.Catbrick02TempDup1)
                    .HasColumnName("catbrick02_temp_dup1")
                    .HasColumnType("decimal(18, 4)")
                    .HasDefaultValueSql("((0))");

                entity.Property(e => e.Catbrick02TempDup2)
                    .HasColumnName("catbrick02_temp_dup2")
                    .HasColumnType("decimal(18, 4)")
                    .HasDefaultValueSql("((0))");

                entity.Property(e => e.CcvPress)
                    .HasColumnName("ccv_press")
                    .HasColumnType("decimal(18, 4)")
                    .HasDefaultValueSql("((0))");

                entity.Property(e => e.CcvPressDup1)
                    .HasColumnName("ccv_press_dup1")
                    .HasColumnType("decimal(18, 4)")
                    .HasDefaultValueSql("((0))");

                entity.Property(e => e.CcvPressDup2)
                    .HasColumnName("ccv_press_dup2")
                    .HasColumnType("decimal(18, 4)")
                    .HasDefaultValueSql("((0))");

                entity.Property(e => e.CcvPressg)
                    .HasColumnName("ccv_pressg")
                    .HasColumnType("decimal(18, 4)")
                    .HasDefaultValueSql("((0))");

                entity.Property(e => e.CellAirhumidityrel)
                    .HasColumnName("cell_airhumidityrel")
                    .HasColumnType("decimal(18, 4)")
                    .HasDefaultValueSql("((0))");

                entity.Property(e => e.CellAirhumidityrelDup1)
                    .HasColumnName("cell_airhumidityrel_dup1")
                    .HasColumnType("decimal(18, 4)")
                    .HasDefaultValueSql("((0))");

                entity.Property(e => e.CellAirhumidityreltemp)
                    .HasColumnName("cell_airhumidityreltemp")
                    .HasColumnType("decimal(18, 4)")
                    .HasDefaultValueSql("((0))");

                entity.Property(e => e.CellAirhumidityreltempDup1)
                    .HasColumnName("cell_airhumidityreltemp_dup1")
                    .HasColumnType("decimal(18, 4)")
                    .HasDefaultValueSql("((0))");

                entity.Property(e => e.CellAirpresscor)
                    .HasColumnName("cell_airpresscor")
                    .HasColumnType("decimal(18, 4)")
                    .HasDefaultValueSql("((0))");

                entity.Property(e => e.CellAirpressobs)
                    .HasColumnName("cell_airpressobs")
                    .HasColumnType("decimal(18, 4)")
                    .HasDefaultValueSql("((0))");

                entity.Property(e => e.CellAirpressobsDup1)
                    .HasColumnName("cell_airpressobs_dup1")
                    .HasColumnType("decimal(18, 4)")
                    .HasDefaultValueSql("((0))");

                entity.Property(e => e.CellAirtemp)
                    .HasColumnName("cell_airtemp")
                    .HasColumnType("decimal(18, 4)")
                    .HasDefaultValueSql("((0))");

                entity.Property(e => e.CellAirtempDup1)
                    .HasColumnName("cell_airtemp_dup1")
                    .HasColumnType("decimal(18, 4)")
                    .HasDefaultValueSql("((0))");

                entity.Property(e => e.CellAirtempDup2)
                    .HasColumnName("cell_airtemp_dup2")
                    .HasColumnType("decimal(18, 4)")
                    .HasDefaultValueSql("((0))");

                entity.Property(e => e.CellClttempchlp)
                    .HasColumnName("cell_clttempchlp")
                    .HasColumnType("decimal(18, 4)")
                    .HasDefaultValueSql("((0))");

                entity.Property(e => e.CellPerfcorfactor)
                    .HasColumnName("cell_perfcorfactor")
                    .HasColumnType("decimal(18, 4)")
                    .HasDefaultValueSql("((0))");

                entity.Property(e => e.CellTime)
                    .HasColumnName("cell_time")
                    .HasMaxLength(50)
                    .IsUnicode(false)
                    .HasDefaultValueSql("((0))");

                entity.Property(e => e.CellVapourpress)
                    .HasColumnName("cell_vapourpress")
                    .HasColumnType("decimal(18, 4)")
                    .HasDefaultValueSql("((0))");

                entity.Property(e => e.CellVapourpressDup1)
                    .HasColumnName("cell_vapourpress_dup1")
                    .HasColumnType("decimal(18, 4)")
                    .HasDefaultValueSql("((0))");

                entity.Property(e => e.CengblktT)
                    .HasColumnName("cengblkt_t")
                    .HasColumnType("decimal(18, 4)")
                    .HasDefaultValueSql("((0))");

                entity.Property(e => e.CengdstT)
                    .HasColumnName("cengdst_t")
                    .HasColumnType("decimal(18, 4)")
                    .HasDefaultValueSql("((0))");

                entity.Property(e => e.CgpfGasinpress)
                    .HasColumnName("cgpf_gasinpress")
                    .HasColumnType("decimal(18, 4)")
                    .HasDefaultValueSql("((0))");

                entity.Property(e => e.CgpfGasinpressg)
                    .HasColumnName("cgpf_gasinpressg")
                    .HasColumnType("decimal(18, 4)")
                    .HasDefaultValueSql("((0))");

                entity.Property(e => e.CgpfGasintemp)
                    .HasColumnName("cgpf_gasintemp")
                    .HasColumnType("decimal(18, 4)")
                    .HasDefaultValueSql("((0))");

                entity.Property(e => e.CgpfGasoutpress)
                    .HasColumnName("cgpf_gasoutpress")
                    .HasColumnType("decimal(18, 4)")
                    .HasDefaultValueSql("((0))");

                entity.Property(e => e.CgpfGasoutpressg)
                    .HasColumnName("cgpf_gasoutpressg")
                    .HasColumnType("decimal(18, 4)")
                    .HasDefaultValueSql("((0))");

                entity.Property(e => e.CgpfGasouttemp)
                    .HasColumnName("cgpf_gasouttemp")
                    .HasColumnType("decimal(18, 4)")
                    .HasDefaultValueSql("((0))");

                entity.Property(e => e.CgpfInTemp)
                    .HasColumnName("cgpf_in_temp")
                    .HasColumnType("decimal(18, 4)")
                    .HasDefaultValueSql("((0))");

                entity.Property(e => e.ChdtT)
                    .HasColumnName("chdt_t")
                    .HasColumnType("decimal(18, 4)")
                    .HasDefaultValueSql("((0))");

                entity.Property(e => e.ChrsetPspintkmnfpreseiv)
                    .HasColumnName("chrset_pspintkmnfpreseiv")
                    .HasColumnType("decimal(18, 4)")
                    .HasDefaultValueSql("((0))");

                entity.Property(e => e.Clock)
                    .HasColumnName("clock")
                    .HasMaxLength(50)
                    .IsUnicode(false)
                    .HasDefaultValueSql("((0))");

                entity.Property(e => e.CltCoolingvalveduty)
                    .HasColumnName("clt_coolingvalveduty")
                    .HasColumnType("decimal(18, 4)")
                    .HasDefaultValueSql("((0))");

                entity.Property(e => e.Coil2Surfacetemp)
                    .HasColumnName("coil2_surfacetemp")
                    .HasColumnType("decimal(18, 4)")
                    .HasDefaultValueSql("((0))");

                entity.Property(e => e.Coil5Surfacetemp)
                    .HasColumnName("coil5_surfacetemp")
                    .HasColumnType("decimal(18, 4)")
                    .HasDefaultValueSql("((0))");

                entity.Property(e => e.Coil6Surfacetemp)
                    .HasColumnName("coil6_surfacetemp")
                    .HasColumnType("decimal(18, 4)")
                    .HasDefaultValueSql("((0))");

                entity.Property(e => e.CombustionAlarm)
                    .HasColumnName("combustion_alarm")
                    .HasColumnType("decimal(18, 4)")
                    .HasDefaultValueSql("((0))");

                entity.Property(e => e.CombustionPlaus)
                    .HasColumnName("combustion_plaus")
                    .HasColumnType("decimal(18, 4)")
                    .HasDefaultValueSql("((0))");

                entity.Property(e => e.CombustionShutdown)
                    .HasColumnName("combustion_shutdown")
                    .HasColumnType("decimal(18, 4)")
                    .HasDefaultValueSql("((0))");

                entity.Property(e => e.Combustionalarm1)
                    .HasColumnName("combustionalarm")
                    .HasColumnType("decimal(18, 4)")
                    .HasDefaultValueSql("((0))");

                entity.Property(e => e.Combustionplaus1)
                    .HasColumnName("combustionplaus")
                    .HasColumnType("decimal(18, 4)")
                    .HasDefaultValueSql("((0))");

                entity.Property(e => e.Combustionshutdown1)
                    .HasColumnName("combustionshutdown")
                    .HasColumnType("decimal(18, 4)")
                    .HasDefaultValueSql("((0))");

                entity.Property(e => e.CompAirinpress)
                    .HasColumnName("comp_airinpress")
                    .HasColumnType("decimal(18, 4)")
                    .HasDefaultValueSql("((0))");

                entity.Property(e => e.CompAirinpressDup1)
                    .HasColumnName("comp_airinpress_dup1")
                    .HasColumnType("decimal(18, 4)")
                    .HasDefaultValueSql("((0))");

                entity.Property(e => e.CompAirinpressLh)
                    .HasColumnName("comp_airinpress_lh")
                    .HasColumnType("decimal(18, 4)")
                    .HasDefaultValueSql("((0))");

                entity.Property(e => e.CompAirinpressRh)
                    .HasColumnName("comp_airinpress_rh")
                    .HasColumnType("decimal(18, 4)")
                    .HasDefaultValueSql("((0))");

                entity.Property(e => e.CompAirinpressa)
                    .HasColumnName("comp_airinpressa")
                    .HasColumnType("decimal(18, 4)")
                    .HasDefaultValueSql("((0))");

                entity.Property(e => e.CompAirinpresssingle)
                    .HasColumnName("comp_airinpresssingle")
                    .HasColumnType("decimal(18, 4)")
                    .HasDefaultValueSql("((0))");

                entity.Property(e => e.CompAirintemp)
                    .HasColumnName("comp_airintemp")
                    .HasColumnType("decimal(18, 4)")
                    .HasDefaultValueSql("((0))");

                entity.Property(e => e.CompAirintempDup1)
                    .HasColumnName("comp_airintemp_dup1")
                    .HasColumnType("decimal(18, 4)")
                    .HasDefaultValueSql("((0))");

                entity.Property(e => e.CompAirintempLh)
                    .HasColumnName("comp_airintemp_lh")
                    .HasColumnType("decimal(18, 4)")
                    .HasDefaultValueSql("((0))");

                entity.Property(e => e.CompAirintempRh)
                    .HasColumnName("comp_airintemp_rh")
                    .HasColumnType("decimal(18, 4)")
                    .HasDefaultValueSql("((0))");

                entity.Property(e => e.CompAiroutpress)
                    .HasColumnName("comp_airoutpress")
                    .HasColumnType("decimal(18, 4)")
                    .HasDefaultValueSql("((0))");

                entity.Property(e => e.CompAiroutpressDup1)
                    .HasColumnName("comp_airoutpress_dup1")
                    .HasColumnType("decimal(18, 4)")
                    .HasDefaultValueSql("((0))");

                entity.Property(e => e.CompAiroutpressDup2)
                    .HasColumnName("comp_airoutpress_dup2")
                    .HasColumnType("decimal(18, 4)")
                    .HasDefaultValueSql("((0))");

                entity.Property(e => e.CompAiroutpressLh)
                    .HasColumnName("comp_airoutpress_lh")
                    .HasColumnType("decimal(18, 4)")
                    .HasDefaultValueSql("((0))");

                entity.Property(e => e.CompAiroutpressLhDup1)
                    .HasColumnName("comp_airoutpress_lh_dup1")
                    .HasColumnType("decimal(18, 4)")
                    .HasDefaultValueSql("((0))");

                entity.Property(e => e.CompAiroutpressRh)
                    .HasColumnName("comp_airoutpress_rh")
                    .HasColumnType("decimal(18, 4)")
                    .HasDefaultValueSql("((0))");

                entity.Property(e => e.CompAiroutpressRhDup1)
                    .HasColumnName("comp_airoutpress_rh_dup1")
                    .HasColumnType("decimal(18, 4)")
                    .HasDefaultValueSql("((0))");

                entity.Property(e => e.CompAiroutpressa)
                    .HasColumnName("comp_airoutpressa")
                    .HasColumnType("decimal(18, 4)")
                    .HasDefaultValueSql("((0))");

                entity.Property(e => e.CompAirouttemp)
                    .HasColumnName("comp_airouttemp")
                    .HasColumnType("decimal(18, 4)")
                    .HasDefaultValueSql("((0))");

                entity.Property(e => e.CompAirouttempDup1)
                    .HasColumnName("comp_airouttemp_dup1")
                    .HasColumnType("decimal(18, 4)")
                    .HasDefaultValueSql("((0))");

                entity.Property(e => e.CompAirouttempDup2)
                    .HasColumnName("comp_airouttemp_dup2")
                    .HasColumnType("decimal(18, 4)")
                    .HasDefaultValueSql("((0))");

                entity.Property(e => e.CompAirouttempLh)
                    .HasColumnName("comp_airouttemp_lh")
                    .HasColumnType("decimal(18, 4)")
                    .HasDefaultValueSql("((0))");

                entity.Property(e => e.CompAirouttempLhDup1)
                    .HasColumnName("comp_airouttemp_lh_dup1")
                    .HasColumnType("decimal(18, 4)")
                    .HasDefaultValueSql("((0))");

                entity.Property(e => e.CompAirouttempRh)
                    .HasColumnName("comp_airouttemp_rh")
                    .HasColumnType("decimal(18, 4)")
                    .HasDefaultValueSql("((0))");

                entity.Property(e => e.CompAirouttempRhDup1)
                    .HasColumnName("comp_airouttemp_rh_dup1")
                    .HasColumnType("decimal(18, 4)")
                    .HasDefaultValueSql("((0))");

                entity.Property(e => e.CompCltinpress)
                    .HasColumnName("comp_cltinpress")
                    .HasColumnType("decimal(18, 4)")
                    .HasDefaultValueSql("((0))");

                entity.Property(e => e.CompCltoutpress)
                    .HasColumnName("comp_cltoutpress")
                    .HasColumnType("decimal(18, 4)")
                    .HasDefaultValueSql("((0))");

                entity.Property(e => e.CompPower)
                    .HasColumnName("comp_power")
                    .HasColumnType("decimal(18, 4)")
                    .HasDefaultValueSql("((0))");

                entity.Property(e => e.CoolantClrouttemp)
                    .HasColumnName("coolant_clrouttemp")
                    .HasColumnType("decimal(18, 4)")
                    .HasDefaultValueSql("((0))");

                entity.Property(e => e.CoolantFlowOriDp)
                    .HasColumnName("coolant_flow_ori__dp")
                    .HasColumnType("decimal(18, 4)")
                    .HasDefaultValueSql("((0))");

                entity.Property(e => e.CoolantpumpCltinpress)
                    .HasColumnName("coolantpump_cltinpress")
                    .HasColumnType("decimal(18, 4)")
                    .HasDefaultValueSql("((0))");

                entity.Property(e => e.CoolantpumpCltinpressDup1)
                    .HasColumnName("coolantpump_cltinpress_dup1")
                    .HasColumnType("decimal(18, 4)")
                    .HasDefaultValueSql("((0))");

                entity.Property(e => e.CoolantpumpCltinpressg)
                    .HasColumnName("coolantpump_cltinpressg")
                    .HasColumnType("decimal(18, 4)")
                    .HasDefaultValueSql("((0))");

                entity.Property(e => e.CoolantpumpCltintemp)
                    .HasColumnName("coolantpump_cltintemp")
                    .HasColumnType("decimal(18, 4)")
                    .HasDefaultValueSql("((0))");

                entity.Property(e => e.CoolantpumpCltintempDup1)
                    .HasColumnName("coolantpump_cltintemp_dup1")
                    .HasColumnType("decimal(18, 4)")
                    .HasDefaultValueSql("((0))");

                entity.Property(e => e.CoolantpumpCltoutpress)
                    .HasColumnName("coolantpump_cltoutpress")
                    .HasColumnType("decimal(18, 4)")
                    .HasDefaultValueSql("((0))");

                entity.Property(e => e.CoolantpumpCltouttemp)
                    .HasColumnName("coolantpump_cltouttemp")
                    .HasColumnType("decimal(18, 4)")
                    .HasDefaultValueSql("((0))");

                entity.Property(e => e.CoptTrqdes)
                    .HasColumnName("copt_trqdes")
                    .HasColumnType("decimal(18, 4)")
                    .HasDefaultValueSql("((0))");

                entity.Property(e => e.CotsTclntengoutdes)
                    .HasColumnName("cots_tclntengoutdes")
                    .HasColumnType("decimal(18, 4)")
                    .HasDefaultValueSql("((0))");

                entity.Property(e => e.CvvlOilinpress)
                    .HasColumnName("cvvl_oilinpress")
                    .HasColumnType("decimal(18, 4)")
                    .HasDefaultValueSql("((0))");

                entity.Property(e => e.Cycle)
                    .HasColumnName("cycle")
                    .HasColumnType("decimal(18, 4)")
                    .HasDefaultValueSql("((0))");

                entity.Property(e => e.Date)
                    .HasColumnName("date")
                    .HasMaxLength(50)
                    .IsUnicode(false)
                    .HasDefaultValueSql("((0))");

                entity.Property(e => e.DfesNumdfc0)
                    .HasColumnName("dfes_numdfc_0")
                    .HasColumnType("decimal(18, 4)")
                    .HasDefaultValueSql("((0))");

                entity.Property(e => e.DfesNumdfc1)
                    .HasColumnName("dfes_numdfc_1")
                    .HasColumnType("decimal(18, 4)")
                    .HasDefaultValueSql("((0))");

                entity.Property(e => e.DlbtszwrW)
                    .HasColumnName("dlbtszwr_w")
                    .HasColumnType("decimal(18, 4)")
                    .HasDefaultValueSql("((0))");

                entity.Property(e => e.DmsfueW)
                    .HasColumnName("dmsfue_w")
                    .HasColumnType("decimal(18, 4)")
                    .HasDefaultValueSql("((0))");

                entity.Property(e => e.Dtvoilmaperror)
                    .HasColumnName("dtvoilmaperror")
                    .HasColumnType("decimal(18, 4)")
                    .HasDefaultValueSql("((0))");

                entity.Property(e => e.DwmsvdWMsg)
                    .HasColumnName("dwmsvd_w_msg")
                    .HasColumnType("decimal(18, 4)")
                    .HasDefaultValueSql("((0))");

                entity.Property(e => e.DynoDirectdemand)
                    .HasColumnName("dyno_directdemand")
                    .HasColumnType("decimal(18, 4)")
                    .HasDefaultValueSql("((0))");

                entity.Property(e => e.DynoFb)
                    .HasColumnName("dyno_fb")
                    .HasColumnType("decimal(18, 4)")
                    .HasDefaultValueSql("((0))");

                entity.Property(e => e.DynoFeedback)
                    .HasColumnName("dyno_feedback")
                    .HasColumnType("decimal(18, 4)")
                    .HasDefaultValueSql("((0))");

                entity.Property(e => e.DynoPowercor)
                    .HasColumnName("dyno_powercor")
                    .HasColumnType("decimal(18, 4)")
                    .HasDefaultValueSql("((0))");

                entity.Property(e => e.DynoSpeed)
                    .HasColumnName("dyno_speed")
                    .HasColumnType("decimal(18, 4)")
                    .HasDefaultValueSql("((0))");

                entity.Property(e => e.DynoSpeeddemand)
                    .HasColumnName("dyno_speeddemand")
                    .HasColumnType("decimal(18, 4)")
                    .HasDefaultValueSql("((0))");

                entity.Property(e => e.DynoTorquecor)
                    .HasColumnName("dyno_torquecor")
                    .HasColumnType("decimal(18, 4)")
                    .HasDefaultValueSql("((0))");

                entity.Property(e => e.DynoTorquedemand)
                    .HasColumnName("dyno_torquedemand")
                    .HasColumnType("decimal(18, 4)")
                    .HasDefaultValueSql("((0))");

                entity.Property(e => e.EboostAirinpress)
                    .HasColumnName("eboost_airinpress")
                    .HasColumnType("decimal(18, 4)")
                    .HasDefaultValueSql("((0))");

                entity.Property(e => e.EboostAirintemp)
                    .HasColumnName("eboost_airintemp")
                    .HasColumnType("decimal(18, 4)")
                    .HasDefaultValueSql("((0))");

                entity.Property(e => e.EboostAiroutpress)
                    .HasColumnName("eboost_airoutpress")
                    .HasColumnType("decimal(18, 4)")
                    .HasDefaultValueSql("((0))");

                entity.Property(e => e.EboostAirouttemp)
                    .HasColumnName("eboost_airouttemp")
                    .HasColumnType("decimal(18, 4)")
                    .HasDefaultValueSql("((0))");

                entity.Property(e => e.EboostCltinpress)
                    .HasColumnName("eboost_cltinpress")
                    .HasColumnType("decimal(18, 4)")
                    .HasDefaultValueSql("((0))");

                entity.Property(e => e.EboostCltintemp)
                    .HasColumnName("eboost_cltintemp")
                    .HasColumnType("decimal(18, 4)")
                    .HasDefaultValueSql("((0))");

                entity.Property(e => e.EboostCltoutpress)
                    .HasColumnName("eboost_cltoutpress")
                    .HasColumnType("decimal(18, 4)")
                    .HasDefaultValueSql("((0))");

                entity.Property(e => e.EboostCltouttemp)
                    .HasColumnName("eboost_cltouttemp")
                    .HasColumnType("decimal(18, 4)")
                    .HasDefaultValueSql("((0))");

                entity.Property(e => e.EbpValvePos)
                    .HasColumnName("ebp_valve_pos")
                    .HasColumnType("decimal(18, 4)")
                    .HasDefaultValueSql("((0))");

                entity.Property(e => e.EgrCo2inconcdry)
                    .HasColumnName("egr_co2inconcdry")
                    .HasColumnType("decimal(18, 4)")
                    .HasDefaultValueSql("((0))");

                entity.Property(e => e.EgrCo2inconcwet)
                    .HasColumnName("egr_co2inconcwet")
                    .HasColumnType("decimal(18, 4)")
                    .HasDefaultValueSql("((0))");

                entity.Property(e => e.EgrRate)
                    .HasColumnName("egr_rate")
                    .HasColumnType("decimal(18, 4)")
                    .HasDefaultValueSql("((0))");

                entity.Property(e => e.EgrhpclrCltflow)
                    .HasColumnName("egrhpclr_cltflow")
                    .HasColumnType("decimal(18, 4)")
                    .HasDefaultValueSql("((0))");

                entity.Property(e => e.EgrhpclrCltintemp)
                    .HasColumnName("egrhpclr_cltintemp")
                    .HasColumnType("decimal(18, 4)")
                    .HasDefaultValueSql("((0))");

                entity.Property(e => e.EgrhpclrCltouttemp)
                    .HasColumnName("egrhpclr_cltouttemp")
                    .HasColumnType("decimal(18, 4)")
                    .HasDefaultValueSql("((0))");

                entity.Property(e => e.EgrhpclrGasinpress)
                    .HasColumnName("egrhpclr_gasinpress")
                    .HasColumnType("decimal(18, 4)")
                    .HasDefaultValueSql("((0))");

                entity.Property(e => e.EgrhpclrGasintemp)
                    .HasColumnName("egrhpclr_gasintemp")
                    .HasColumnType("decimal(18, 4)")
                    .HasDefaultValueSql("((0))");

                entity.Property(e => e.EgrhpclrGasoutpress)
                    .HasColumnName("egrhpclr_gasoutpress")
                    .HasColumnType("decimal(18, 4)")
                    .HasDefaultValueSql("((0))");

                entity.Property(e => e.EgrhpclrGasouttemp)
                    .HasColumnName("egrhpclr_gasouttemp")
                    .HasColumnType("decimal(18, 4)")
                    .HasDefaultValueSql("((0))");

                entity.Property(e => e.EgrlpclrCltflow)
                    .HasColumnName("egrlpclr_cltflow")
                    .HasColumnType("decimal(18, 4)")
                    .HasDefaultValueSql("((0))");

                entity.Property(e => e.EgrlpclrCltintemp)
                    .HasColumnName("egrlpclr_cltintemp")
                    .HasColumnType("decimal(18, 4)")
                    .HasDefaultValueSql("((0))");

                entity.Property(e => e.EgrlpclrCltouttemp)
                    .HasColumnName("egrlpclr_cltouttemp")
                    .HasColumnType("decimal(18, 4)")
                    .HasDefaultValueSql("((0))");

                entity.Property(e => e.EgrlpclrGasinpress)
                    .HasColumnName("egrlpclr_gasinpress")
                    .HasColumnType("decimal(18, 4)")
                    .HasDefaultValueSql("((0))");

                entity.Property(e => e.EgrlpclrGasintemp)
                    .HasColumnName("egrlpclr_gasintemp")
                    .HasColumnType("decimal(18, 4)")
                    .HasDefaultValueSql("((0))");

                entity.Property(e => e.EgrlpclrGasoutpress)
                    .HasColumnName("egrlpclr_gasoutpress")
                    .HasColumnType("decimal(18, 4)")
                    .HasDefaultValueSql("((0))");

                entity.Property(e => e.EgrlpclrGasouttemp)
                    .HasColumnName("egrlpclr_gasouttemp")
                    .HasColumnType("decimal(18, 4)")
                    .HasDefaultValueSql("((0))");

                entity.Property(e => e.EgrlpvlvGasoutpress)
                    .HasColumnName("egrlpvlv_gasoutpress")
                    .HasColumnType("decimal(18, 4)")
                    .HasDefaultValueSql("((0))");

                entity.Property(e => e.EgrlpvlvGasouttemp)
                    .HasColumnName("egrlpvlv_gasouttemp")
                    .HasColumnType("decimal(18, 4)")
                    .HasDefaultValueSql("((0))");

                entity.Property(e => e.EngBmepcor)
                    .HasColumnName("eng_bmepcor")
                    .HasColumnType("decimal(18, 4)")
                    .HasDefaultValueSql("((0))");

                entity.Property(e => e.EngBmepcorDup1)
                    .HasColumnName("eng_bmepcor_dup1")
                    .HasColumnType("decimal(18, 4)")
                    .HasDefaultValueSql("((0))");

                entity.Property(e => e.EngBmepobs)
                    .HasColumnName("eng_bmepobs")
                    .HasColumnType("decimal(18, 4)")
                    .HasDefaultValueSql("((0))");

                entity.Property(e => e.EngBmepobsDup1)
                    .HasColumnName("eng_bmepobs_dup1")
                    .HasColumnType("decimal(18, 4)")
                    .HasDefaultValueSql("((0))");

                entity.Property(e => e.EngBsac)
                    .HasColumnName("eng_bsac")
                    .HasColumnType("decimal(18, 4)")
                    .HasDefaultValueSql("((0))");

                entity.Property(e => e.EngBsfc)
                    .HasColumnName("eng_bsfc")
                    .HasColumnType("decimal(18, 4)")
                    .HasDefaultValueSql("((0))");

                entity.Property(e => e.EngBsfcDup1)
                    .HasColumnName("eng_bsfc_dup1")
                    .HasColumnType("decimal(18, 4)")
                    .HasDefaultValueSql("((0))");

                entity.Property(e => e.EngCltflow)
                    .HasColumnName("eng_cltflow")
                    .HasColumnType("decimal(18, 4)")
                    .HasDefaultValueSql("((0))");

                entity.Property(e => e.EngCltflowDup1)
                    .HasColumnName("eng_cltflow_dup1")
                    .HasColumnType("decimal(18, 4)")
                    .HasDefaultValueSql("((0))");

                entity.Property(e => e.EngCltflowDup2)
                    .HasColumnName("eng_cltflow_dup2")
                    .HasColumnType("decimal(18, 4)")
                    .HasDefaultValueSql("((0))");

                entity.Property(e => e.EngCltinpress)
                    .HasColumnName("eng_cltinpress")
                    .HasColumnType("decimal(18, 4)")
                    .HasDefaultValueSql("((0))");

                entity.Property(e => e.EngCltinpressDup1)
                    .HasColumnName("eng_cltinpress_dup1")
                    .HasColumnType("decimal(18, 4)")
                    .HasDefaultValueSql("((0))");

                entity.Property(e => e.EngCltinpressg)
                    .HasColumnName("eng_cltinpressg")
                    .HasColumnType("decimal(18, 4)")
                    .HasDefaultValueSql("((0))");

                entity.Property(e => e.EngCltintemp)
                    .HasColumnName("eng_cltintemp")
                    .HasColumnType("decimal(18, 4)")
                    .HasDefaultValueSql("((0))");

                entity.Property(e => e.EngCltintempDup1)
                    .HasColumnName("eng_cltintemp_dup1")
                    .HasColumnType("decimal(18, 4)")
                    .HasDefaultValueSql("((0))");

                entity.Property(e => e.EngCltintempDup2)
                    .HasColumnName("eng_cltintemp_dup2")
                    .HasColumnType("decimal(18, 4)")
                    .HasDefaultValueSql("((0))");

                entity.Property(e => e.EngCltoutflow)
                    .HasColumnName("eng_cltoutflow")
                    .HasColumnType("decimal(18, 4)")
                    .HasDefaultValueSql("((0))");

                entity.Property(e => e.EngCltoutpress)
                    .HasColumnName("eng_cltoutpress")
                    .HasColumnType("decimal(18, 4)")
                    .HasDefaultValueSql("((0))");

                entity.Property(e => e.EngCltoutpressDup1)
                    .HasColumnName("eng_cltoutpress_dup1")
                    .HasColumnType("decimal(18, 4)")
                    .HasDefaultValueSql("((0))");

                entity.Property(e => e.EngCltoutpressg)
                    .HasColumnName("eng_cltoutpressg")
                    .HasColumnType("decimal(18, 4)")
                    .HasDefaultValueSql("((0))");

                entity.Property(e => e.EngCltouttemp)
                    .HasColumnName("eng_cltouttemp")
                    .HasColumnType("decimal(18, 4)")
                    .HasDefaultValueSql("((0))");

                entity.Property(e => e.EngCltouttempDup1)
                    .HasColumnName("eng_cltouttemp_dup1")
                    .HasColumnType("decimal(18, 4)")
                    .HasDefaultValueSql("((0))");

                entity.Property(e => e.EngCltouttempDup2)
                    .HasColumnName("eng_cltouttemp_dup2")
                    .HasColumnType("decimal(18, 4)")
                    .HasDefaultValueSql("((0))");

                entity.Property(e => e.EngCltouttempdemand)
                    .HasColumnName("eng_cltouttempdemand")
                    .HasColumnType("decimal(18, 4)")
                    .HasDefaultValueSql("((0))");

                entity.Property(e => e.EngFuelinpress)
                    .HasColumnName("eng_fuelinpress")
                    .HasColumnType("decimal(18, 4)")
                    .HasDefaultValueSql("((0))");

                entity.Property(e => e.EngFuelinpressDup1)
                    .HasColumnName("eng_fuelinpress_dup1")
                    .HasColumnType("decimal(18, 4)")
                    .HasDefaultValueSql("((0))");

                entity.Property(e => e.EngFuelinpressDup2)
                    .HasColumnName("eng_fuelinpress_dup2")
                    .HasColumnType("decimal(18, 4)")
                    .HasDefaultValueSql("((0))");

                entity.Property(e => e.EngFuelinpressg)
                    .HasColumnName("eng_fuelinpressg")
                    .HasColumnType("decimal(18, 4)")
                    .HasDefaultValueSql("((0))");

                entity.Property(e => e.EngFuelintemp)
                    .HasColumnName("eng_fuelintemp")
                    .HasColumnType("decimal(18, 4)")
                    .HasDefaultValueSql("((0))");

                entity.Property(e => e.EngFuelintempDup1)
                    .HasColumnName("eng_fuelintemp_dup1")
                    .HasColumnType("decimal(18, 4)")
                    .HasDefaultValueSql("((0))");

                entity.Property(e => e.EngGallOilTempDemand)
                    .HasColumnName("EngGall_OilTempDemand")
                    .HasColumnType("decimal(18, 4)")
                    .HasDefaultValueSql("((0))");

                entity.Property(e => e.EngOilflow)
                    .HasColumnName("eng_oilflow")
                    .HasColumnType("decimal(18, 4)")
                    .HasDefaultValueSql("((0))");

                entity.Property(e => e.EngOilinpress)
                    .HasColumnName("eng_oilinpress")
                    .HasColumnType("decimal(18, 4)")
                    .HasDefaultValueSql("((0))");

                entity.Property(e => e.EngOilintemp)
                    .HasColumnName("eng_oilintemp")
                    .HasColumnType("decimal(18, 4)")
                    .HasDefaultValueSql("((0))");

                entity.Property(e => e.EngOiloutpress)
                    .HasColumnName("eng_oiloutpress")
                    .HasColumnType("decimal(18, 4)")
                    .HasDefaultValueSql("((0))");

                entity.Property(e => e.EngOilouttemp)
                    .HasColumnName("eng_oilouttemp")
                    .HasColumnType("decimal(18, 4)")
                    .HasDefaultValueSql("((0))");

                entity.Property(e => e.EngPerfcorfactor)
                    .HasColumnName("eng_perfcorfactor")
                    .HasColumnType("decimal(18, 4)")
                    .HasDefaultValueSql("((0))");

                entity.Property(e => e.EngPerfcornumber)
                    .HasColumnName("eng_perfcornumber")
                    .HasColumnType("decimal(18, 4)")
                    .HasDefaultValueSql("((0))");

                entity.Property(e => e.EngPowercor)
                    .HasColumnName("eng_powercor")
                    .HasColumnType("decimal(18, 4)")
                    .HasDefaultValueSql("((0))");

                entity.Property(e => e.EngPowercorDup1)
                    .HasColumnName("eng_powercor_dup1")
                    .HasColumnType("decimal(18, 4)")
                    .HasDefaultValueSql("((0))");

                entity.Property(e => e.EngPowerobs)
                    .HasColumnName("eng_powerobs")
                    .HasColumnType("decimal(18, 4)")
                    .HasDefaultValueSql("((0))");

                entity.Property(e => e.EngPowerobsDup1)
                    .HasColumnName("eng_powerobs_dup1")
                    .HasColumnType("decimal(18, 4)")
                    .HasDefaultValueSql("((0))");

                entity.Property(e => e.EngSpeed)
                    .HasColumnName("eng_speed")
                    .HasColumnType("decimal(18, 4)")
                    .HasDefaultValueSql("((0))");

                entity.Property(e => e.EngSpeedDup1)
                    .HasColumnName("eng_speed_dup1")
                    .HasColumnType("decimal(18, 4)")
                    .HasDefaultValueSql("((0))");

                entity.Property(e => e.EngSpeedDup2)
                    .HasColumnName("eng_speed_dup2")
                    .HasColumnType("decimal(18, 4)")
                    .HasDefaultValueSql("((0))");

                entity.Property(e => e.EngTorquecor)
                    .HasColumnName("eng_torquecor")
                    .HasColumnType("decimal(18, 4)")
                    .HasDefaultValueSql("((0))");

                entity.Property(e => e.EngTorquecorDup1)
                    .HasColumnName("eng_torquecor_dup1")
                    .HasColumnType("decimal(18, 4)")
                    .HasDefaultValueSql("((0))");

                entity.Property(e => e.EngTorqueobs)
                    .HasColumnName("eng_torqueobs")
                    .HasColumnType("decimal(18, 4)")
                    .HasDefaultValueSql("((0))");

                entity.Property(e => e.EngTorqueobsDup1)
                    .HasColumnName("eng_torqueobs_dup1")
                    .HasColumnType("decimal(18, 4)")
                    .HasDefaultValueSql("((0))");

                entity.Property(e => e.EngTorqueobsmax)
                    .HasColumnName("eng_torqueobsmax")
                    .HasColumnType("decimal(18, 4)")
                    .HasDefaultValueSql("((0))");

                entity.Property(e => e.EngVoleffatmos)
                    .HasColumnName("eng_voleffatmos")
                    .HasColumnType("decimal(18, 4)")
                    .HasDefaultValueSql("((0))");

                entity.Property(e => e.EngVoleffman)
                    .HasColumnName("eng_voleffman")
                    .HasColumnType("decimal(18, 4)")
                    .HasDefaultValueSql("((0))");

                entity.Property(e => e.EngbypasCltouttemp)
                    .HasColumnName("engbypas_cltouttemp")
                    .HasColumnType("decimal(18, 4)")
                    .HasDefaultValueSql("((0))");

                entity.Property(e => e.EngclrCltouttemp)
                    .HasColumnName("engclr_cltouttemp")
                    .HasColumnType("decimal(18, 4)")
                    .HasDefaultValueSql("((0))");

                entity.Property(e => e.EngexhGasflowmassmexa)
                    .HasColumnName("engexh_gasflowmassmexa")
                    .HasColumnType("decimal(18, 4)")
                    .HasDefaultValueSql("((0))");

                entity.Property(e => e.EngexhGasflowmassmexaDup1)
                    .HasColumnName("engexh_gasflowmassmexa_dup1")
                    .HasColumnType("decimal(18, 4)")
                    .HasDefaultValueSql("((0))");

                entity.Property(e => e.EnggallOilpress)
                    .HasColumnName("enggall_oilpress")
                    .HasColumnType("decimal(18, 4)")
                    .HasDefaultValueSql("((0))");

                entity.Property(e => e.EnggallOilpressDup1)
                    .HasColumnName("enggall_oilpress_dup1")
                    .HasColumnType("decimal(18, 4)")
                    .HasDefaultValueSql("((0))");

                entity.Property(e => e.EnggallOilpressDup2)
                    .HasColumnName("enggall_oilpress_dup2")
                    .HasColumnType("decimal(18, 4)")
                    .HasDefaultValueSql("((0))");

                entity.Property(e => e.EnggallOilpressg)
                    .HasColumnName("enggall_oilpressg")
                    .HasColumnType("decimal(18, 4)")
                    .HasDefaultValueSql("((0))");

                entity.Property(e => e.EnggallOiltemp)
                    .HasColumnName("enggall_oiltemp")
                    .HasColumnType("decimal(18, 4)")
                    .HasDefaultValueSql("((0))");

                entity.Property(e => e.EnggallOiltempDup1)
                    .HasColumnName("enggall_oiltemp_dup1")
                    .HasColumnType("decimal(18, 4)")
                    .HasDefaultValueSql("((0))");

                entity.Property(e => e.EnggallOiltempDup2)
                    .HasColumnName("enggall_oiltemp_dup2")
                    .HasColumnType("decimal(18, 4)")
                    .HasDefaultValueSql("((0))");

                entity.Property(e => e.EngineSpeedFast)
                    .HasColumnName("engine_speed_fast_")
                    .HasColumnType("decimal(18, 4)")
                    .HasDefaultValueSql("((0))");

                entity.Property(e => e.EngineSpeedFastDup1)
                    .HasColumnName("engine_speed_fast__dup1")
                    .HasColumnType("decimal(18, 4)")
                    .HasDefaultValueSql("((0))");

                entity.Property(e => e.EnginlAirflowmassmexa)
                    .HasColumnName("enginl_airflowmassmexa")
                    .HasColumnType("decimal(18, 4)")
                    .HasDefaultValueSql("((0))");

                entity.Property(e => e.EnginlAirflowmassmexaDup1)
                    .HasColumnName("enginl_airflowmassmexa_dup1")
                    .HasColumnType("decimal(18, 4)")
                    .HasDefaultValueSql("((0))");

                entity.Property(e => e.EngsumpOiltemp)
                    .HasColumnName("engsump_oiltemp")
                    .HasColumnType("decimal(18, 4)")
                    .HasDefaultValueSql("((0))");

                entity.Property(e => e.EngsumpOiltempDup1)
                    .HasColumnName("engsump_oiltemp_dup1")
                    .HasColumnType("decimal(18, 4)")
                    .HasDefaultValueSql("((0))");

                entity.Property(e => e.EngsumpOiltempDup2)
                    .HasColumnName("engsump_oiltemp_dup2")
                    .HasColumnType("decimal(18, 4)")
                    .HasDefaultValueSql("((0))");

                entity.Property(e => e.EpmNeng)
                    .HasColumnName("epm_neng")
                    .HasColumnType("decimal(18, 4)")
                    .HasDefaultValueSql("((0))");

                entity.Property(e => e.EpmcasPhicasofsavg0)
                    .HasColumnName("epmcas_phicasofsavg_0")
                    .HasColumnType("decimal(18, 4)")
                    .HasDefaultValueSql("((0))");

                entity.Property(e => e.EpmcasPhidiffavrg0)
                    .HasColumnName("epmcas_phidiffavrg_0")
                    .HasColumnType("decimal(18, 4)")
                    .HasDefaultValueSql("((0))");

                entity.Property(e => e.EpmcasStadap0)
                    .HasColumnName("epmcas_stadap_0")
                    .HasColumnType("decimal(18, 4)")
                    .HasDefaultValueSql("((0))");

                entity.Property(e => e.ErclntvlvRact)
                    .HasColumnName("erclntvlv_ract")
                    .HasColumnType("decimal(18, 4)")
                    .HasDefaultValueSql("((0))");

                entity.Property(e => e.ErclntvlvRdesval)
                    .HasColumnName("erclntvlv_rdesval")
                    .HasColumnType("decimal(18, 4)")
                    .HasDefaultValueSql("((0))");

                entity.Property(e => e.ExhmgtRatdeltalamcptpro)
                    .HasColumnName("exhmgt_ratdeltalamcptpro")
                    .HasColumnType("decimal(18, 4)")
                    .HasDefaultValueSql("((0))");

                entity.Property(e => e.ExhmodPexhcat1usb1)
                    .HasColumnName("exhmod_pexhcat1usb1")
                    .HasColumnType("decimal(18, 4)")
                    .HasDefaultValueSql("((0))");

                entity.Property(e => e.ExhmodTcat1b1)
                    .HasColumnName("exhmod_tcat1b1")
                    .HasColumnType("decimal(18, 4)")
                    .HasDefaultValueSql("((0))");

                entity.Property(e => e.ExhmodTcat2b1)
                    .HasColumnName("exhmod_tcat2b1")
                    .HasColumnType("decimal(18, 4)")
                    .HasDefaultValueSql("((0))");

                entity.Property(e => e.ExhmodTeng)
                    .HasColumnName("exhmod_teng")
                    .HasColumnType("decimal(18, 4)")
                    .HasDefaultValueSql("((0))");

                entity.Property(e => e.ExhmodTexhcat1dsb1)
                    .HasColumnName("exhmod_texhcat1dsb1")
                    .HasColumnType("decimal(18, 4)")
                    .HasDefaultValueSql("((0))");

                entity.Property(e => e.ExhmodTexhcat1usb1)
                    .HasColumnName("exhmod_texhcat1usb1")
                    .HasColumnType("decimal(18, 4)")
                    .HasDefaultValueSql("((0))");

                entity.Property(e => e.ExhmodTexhcat2usb1)
                    .HasColumnName("exhmod_texhcat2usb1")
                    .HasColumnType("decimal(18, 4)")
                    .HasDefaultValueSql("((0))");

                entity.Property(e => e.ExhmodTexhmnfb1)
                    .HasColumnName("exhmod_texhmnfb1")
                    .HasColumnType("decimal(18, 4)")
                    .HasDefaultValueSql("((0))");

                entity.Property(e => e.ExhresDiffPress)
                    .HasColumnName("exhres_diff_press")
                    .HasColumnType("decimal(18, 4)")
                    .HasDefaultValueSql("((0))");

                entity.Property(e => e.Exhstrun01Gastemp)
                    .HasColumnName("exhstrun01_gastemp")
                    .HasColumnType("decimal(18, 4)")
                    .HasDefaultValueSql("((0))");

                entity.Property(e => e.Exhstrun01GastempDup1)
                    .HasColumnName("exhstrun01_gastemp_dup1")
                    .HasColumnType("decimal(18, 4)")
                    .HasDefaultValueSql("((0))");

                entity.Property(e => e.Exhstrun01GastempRh)
                    .HasColumnName("exhstrun01_gastemp_rh")
                    .HasColumnType("decimal(18, 4)")
                    .HasDefaultValueSql("((0))");

                entity.Property(e => e.Exhstrun02Gastemp)
                    .HasColumnName("exhstrun02_gastemp")
                    .HasColumnType("decimal(18, 4)")
                    .HasDefaultValueSql("((0))");

                entity.Property(e => e.Exhstrun02GastempDup1)
                    .HasColumnName("exhstrun02_gastemp_dup1")
                    .HasColumnType("decimal(18, 4)")
                    .HasDefaultValueSql("((0))");

                entity.Property(e => e.Exhstrun02GastempRh)
                    .HasColumnName("exhstrun02_gastemp_rh")
                    .HasColumnType("decimal(18, 4)")
                    .HasDefaultValueSql("((0))");

                entity.Property(e => e.Exhstrun03Gastemp)
                    .HasColumnName("exhstrun03_gastemp")
                    .HasColumnType("decimal(18, 4)")
                    .HasDefaultValueSql("((0))");

                entity.Property(e => e.Exhstrun03GastempDup1)
                    .HasColumnName("exhstrun03_gastemp_dup1")
                    .HasColumnType("decimal(18, 4)")
                    .HasDefaultValueSql("((0))");

                entity.Property(e => e.Exhstrun03GastempRh)
                    .HasColumnName("exhstrun03_gastemp_rh")
                    .HasColumnType("decimal(18, 4)")
                    .HasDefaultValueSql("((0))");

                entity.Property(e => e.Exhstrun04Gastemp)
                    .HasColumnName("exhstrun04_gastemp")
                    .HasColumnType("decimal(18, 4)")
                    .HasDefaultValueSql("((0))");

                entity.Property(e => e.Exhstrun04GastempDup1)
                    .HasColumnName("exhstrun04_gastemp_dup1")
                    .HasColumnType("decimal(18, 4)")
                    .HasDefaultValueSql("((0))");

                entity.Property(e => e.Exhstrun04GastempRh)
                    .HasColumnName("exhstrun04_gastemp_rh")
                    .HasColumnType("decimal(18, 4)")
                    .HasDefaultValueSql("((0))");

                entity.Property(e => e.Exhstrun05Gastemp)
                    .HasColumnName("exhstrun05_gastemp")
                    .HasColumnType("decimal(18, 4)")
                    .HasDefaultValueSql("((0))");

                entity.Property(e => e.Exhstrun05GastempDup1)
                    .HasColumnName("exhstrun05_gastemp_dup1")
                    .HasColumnType("decimal(18, 4)")
                    .HasDefaultValueSql("((0))");

                entity.Property(e => e.Exhstrun05GastempRh)
                    .HasColumnName("exhstrun05_gastemp_rh")
                    .HasColumnType("decimal(18, 4)")
                    .HasDefaultValueSql("((0))");

                entity.Property(e => e.Exhstrun06Gastemp)
                    .HasColumnName("exhstrun06_gastemp")
                    .HasColumnType("decimal(18, 4)")
                    .HasDefaultValueSql("((0))");

                entity.Property(e => e.Exhstrun06GastempDup1)
                    .HasColumnName("exhstrun06_gastemp_dup1")
                    .HasColumnType("decimal(18, 4)")
                    .HasDefaultValueSql("((0))");

                entity.Property(e => e.Exhstrun06GastempRh)
                    .HasColumnName("exhstrun06_gastemp_rh")
                    .HasColumnType("decimal(18, 4)")
                    .HasDefaultValueSql("((0))");

                entity.Property(e => e.Exhstrun07GastempLh)
                    .HasColumnName("exhstrun07_gastemp_lh")
                    .HasColumnType("decimal(18, 4)")
                    .HasDefaultValueSql("((0))");

                entity.Property(e => e.Exhstrun08GastempLh)
                    .HasColumnName("exhstrun08_gastemp_lh")
                    .HasColumnType("decimal(18, 4)")
                    .HasDefaultValueSql("((0))");

                entity.Property(e => e.Exhstrun09GastempLh)
                    .HasColumnName("exhstrun09_gastemp_lh")
                    .HasColumnType("decimal(18, 4)")
                    .HasDefaultValueSql("((0))");

                entity.Property(e => e.Exhstrun10GastempLh)
                    .HasColumnName("exhstrun10_gastemp_lh")
                    .HasColumnType("decimal(18, 4)")
                    .HasDefaultValueSql("((0))");

                entity.Property(e => e.Exhstrun11GastempLh)
                    .HasColumnName("exhstrun11_gastemp_lh")
                    .HasColumnType("decimal(18, 4)")
                    .HasDefaultValueSql("((0))");

                entity.Property(e => e.Exhstrun12GastempLh)
                    .HasColumnName("exhstrun12_gastemp_lh")
                    .HasColumnType("decimal(18, 4)")
                    .HasDefaultValueSql("((0))");

                entity.Property(e => e.FcinS16edeltacamphase)
                    .HasColumnName("fcin_s16edeltacamphase")
                    .HasColumnType("decimal(18, 4)")
                    .HasDefaultValueSql("((0))");

                entity.Property(e => e.FcinU16eclosreqec)
                    .HasColumnName("fcin_u16eclosreqec")
                    .HasColumnType("decimal(18, 4)")
                    .HasDefaultValueSql("((0))");

                entity.Property(e => e.FcinU16eopenreqhb)
                    .HasColumnName("fcin_u16eopenreqhb")
                    .HasColumnType("decimal(18, 4)")
                    .HasDefaultValueSql("((0))");

                entity.Property(e => e.FcinU8nmodeactmaintp)
                    .HasColumnName("fcin_u8nmodeactmaintp")
                    .HasColumnType("decimal(18, 4)")
                    .HasDefaultValueSql("((0))");

                entity.Property(e => e.FeActFuelT)
                    .HasColumnName("FE_ActFuelT")
                    .HasColumnType("decimal(18, 4)")
                    .HasDefaultValueSql("((0))");

                entity.Property(e => e.FeDensityRefT)
                    .HasColumnName("FE_DensityRefT")
                    .HasColumnType("decimal(18, 4)")
                    .HasDefaultValueSql("((0))");

                entity.Property(e => e.FeInstVolFlow)
                    .HasColumnName("FE_InstVolFlow")
                    .HasColumnType("decimal(18, 4)")
                    .HasDefaultValueSql("((0))");

                entity.Property(e => e.FeMovingAv)
                    .HasColumnName("FE_MovingAv")
                    .HasColumnType("decimal(18, 4)")
                    .HasDefaultValueSql("((0))");

                entity.Property(e => e.FeStdDeviation)
                    .HasColumnName("FE_StdDeviation")
                    .HasColumnType("decimal(18, 4)")
                    .HasDefaultValueSql("((0))");

                entity.Property(e => e.FeTotalizerTotMass)
                    .HasColumnName("FE_TotalizerTotMass")
                    .HasColumnType("decimal(18, 4)")
                    .HasDefaultValueSql("((0))");

                entity.Property(e => e.Ffuelcorr)
                    .HasColumnName("ffuelcorr")
                    .HasColumnType("decimal(18, 4)")
                    .HasDefaultValueSql("((0))");

                entity.Property(e => e.Ffuellam)
                    .HasColumnName("ffuellam")
                    .HasColumnType("decimal(18, 4)")
                    .HasDefaultValueSql("((0))");

                entity.Property(e => e.Filename)
                    .HasColumnName("filename")
                    .HasMaxLength(50)
                    .IsUnicode(false)
                    .HasDefaultValueSql("((0))");

                entity.Property(e => e.FkfupsrlWMsg)
                    .HasColumnName("fkfupsrl_w_msg")
                    .HasColumnType("decimal(18, 4)")
                    .HasDefaultValueSql("((0))");

                entity.Property(e => e.FkmsdkWMsg)
                    .HasColumnName("fkmsdk_w_msg")
                    .HasColumnType("decimal(18, 4)")
                    .HasDefaultValueSql("((0))");

                entity.Property(e => e.FlsysTflhpsys)
                    .HasColumnName("flsys_tflhpsys")
                    .HasColumnType("decimal(18, 4)")
                    .HasDefaultValueSql("((0))");

                entity.Property(e => e.Fluctuation)
                    .HasColumnName("fluctuation")
                    .HasColumnType("decimal(18, 4)")
                    .HasDefaultValueSql("((0))");

                entity.Property(e => e.Fms400Mass1)
                    .HasColumnName("fms_400_mass_1")
                    .HasColumnType("decimal(18, 4)")
                    .HasDefaultValueSql("((0))");

                entity.Property(e => e.FrWMsg)
                    .HasColumnName("fr_w_msg")
                    .HasColumnType("decimal(18, 4)")
                    .HasDefaultValueSql("((0))");

                entity.Property(e => e.FraWMsg)
                    .HasColumnName("fra_w_msg")
                    .HasColumnType("decimal(18, 4)")
                    .HasDefaultValueSql("((0))");

                entity.Property(e => e.FrmWMsg)
                    .HasColumnName("frm_w_msg")
                    .HasColumnType("decimal(18, 4)")
                    .HasDefaultValueSql("((0))");

                entity.Property(e => e.FuelFlowAvKma)
                    .HasColumnName("fuel_flow_av_kma")
                    .HasColumnType("decimal(18, 4)")
                    .HasDefaultValueSql("((0))");

                entity.Property(e => e.FuelFlowInstKma)
                    .HasColumnName("fuel_flow_inst_kma")
                    .HasColumnType("decimal(18, 4)")
                    .HasDefaultValueSql("((0))");

                entity.Property(e => e.FuelFlowSdKma)
                    .HasColumnName("fuel_flow_sd_kma")
                    .HasColumnType("decimal(18, 4)")
                    .HasDefaultValueSql("((0))");

                entity.Property(e => e.FuelFlowTotal)
                    .HasColumnName("fuel_flow_total")
                    .HasColumnType("decimal(18, 4)")
                    .HasDefaultValueSql("((0))");

                entity.Property(e => e.FuelInPresskma)
                    .HasColumnName("fuel_in_presskma")
                    .HasColumnType("decimal(18, 4)")
                    .HasDefaultValueSql("((0))");

                entity.Property(e => e.FuelInTempKma1)
                    .HasColumnName("fuel_in_temp_kma")
                    .HasColumnType("decimal(18, 4)")
                    .HasDefaultValueSql("((0))");

                entity.Property(e => e.FuelInTempkma)
                    .HasColumnName("fuel_in_tempkma")
                    .HasColumnType("decimal(18, 4)")
                    .HasDefaultValueSql("((0))");

                entity.Property(e => e.FuelInstantFlow)
                    .HasColumnName("fuel_instant_flow")
                    .HasColumnType("decimal(18, 4)")
                    .HasDefaultValueSql("((0))");

                entity.Property(e => e.FuelMassConsumed)
                    .HasColumnName("fuel_mass_consumed")
                    .HasColumnType("decimal(18, 4)")
                    .HasDefaultValueSql("((0))");

                entity.Property(e => e.FuelOutPresskma)
                    .HasColumnName("fuel__out_presskma")
                    .HasColumnType("decimal(18, 4)")
                    .HasDefaultValueSql("((0))");

                entity.Property(e => e.FuelOutTempKma1)
                    .HasColumnName("fuel_out_temp_kma")
                    .HasColumnType("decimal(18, 4)")
                    .HasDefaultValueSql("((0))");

                entity.Property(e => e.FuelOutTempkma)
                    .HasColumnName("fuel_out_tempkma")
                    .HasColumnType("decimal(18, 4)")
                    .HasDefaultValueSql("((0))");

                entity.Property(e => e.FuelRetPresskma)
                    .HasColumnName("fuel__ret_presskma")
                    .HasColumnType("decimal(18, 4)")
                    .HasDefaultValueSql("((0))");

                entity.Property(e => e.FuelRollAvFlow)
                    .HasColumnName("fuel_roll_av_flow")
                    .HasColumnType("decimal(18, 4)")
                    .HasDefaultValueSql("((0))");

                entity.Property(e => e.FuelVolflowAvkma)
                    .HasColumnName("fuel_volflow_avkma")
                    .HasColumnType("decimal(18, 4)")
                    .HasDefaultValueSql("((0))");

                entity.Property(e => e.FuelVolflowsdkma)
                    .HasColumnName("fuel_volflowsdkma")
                    .HasColumnType("decimal(18, 4)")
                    .HasDefaultValueSql("((0))");

                entity.Property(e => e.Fuelhcratio)
                    .HasColumnName("fuelhcratio")
                    .HasColumnType("decimal(18, 4)")
                    .HasDefaultValueSql("((0))");

                entity.Property(e => e.Fuelncratio)
                    .HasColumnName("fuelncratio")
                    .HasColumnType("decimal(18, 4)")
                    .HasDefaultValueSql("((0))");

                entity.Property(e => e.Fuelocratio)
                    .HasColumnName("fuelocratio")
                    .HasColumnType("decimal(18, 4)")
                    .HasDefaultValueSql("((0))");

                entity.Property(e => e.FupsrlWMsg)
                    .HasColumnName("fupsrl_w_msg")
                    .HasColumnType("decimal(18, 4)")
                    .HasDefaultValueSql("((0))");

                entity.Property(e => e.GevctlAgintkclsd)
                    .HasColumnName("gevctl_agintkclsd")
                    .HasColumnType("decimal(18, 4)")
                    .HasDefaultValueSql("((0))");

                entity.Property(e => e.GevctlAgintkopen)
                    .HasColumnName("gevctl_agintkopen")
                    .HasColumnType("decimal(18, 4)")
                    .HasDefaultValueSql("((0))");

                entity.Property(e => e.GevctlAgspeivcclsdintk)
                    .HasColumnName("gevctl_agspeivcclsdintk")
                    .HasColumnType("decimal(18, 4)")
                    .HasDefaultValueSql("((0))");

                entity.Property(e => e.GevctlAgspintkb1)
                    .HasColumnName("gevctl_agspintkb1")
                    .HasColumnType("decimal(18, 4)")
                    .HasDefaultValueSql("((0))");

                entity.Property(e => e.GevctlAgspintkclsd)
                    .HasColumnName("gevctl_agspintkclsd")
                    .HasColumnType("decimal(18, 4)")
                    .HasDefaultValueSql("((0))");

                entity.Property(e => e.GevctlAgspintkopen)
                    .HasColumnName("gevctl_agspintkopen")
                    .HasColumnType("decimal(18, 4)")
                    .HasDefaultValueSql("((0))");

                entity.Property(e => e.GevctlAgspopenintklivo)
                    .HasColumnName("gevctl_agspopenintklivo")
                    .HasColumnType("decimal(18, 4)")
                    .HasDefaultValueSql("((0))");

                entity.Property(e => e.GevctlAgspoutlb1)
                    .HasColumnName("gevctl_agspoutlb1")
                    .HasColumnType("decimal(18, 4)")
                    .HasDefaultValueSql("((0))");

                entity.Property(e => e.GevlvAgintkb1)
                    .HasColumnName("gevlv_agintkb1")
                    .HasColumnType("decimal(18, 4)")
                    .HasDefaultValueSql("((0))");

                entity.Property(e => e.GevlvAgoutlb1)
                    .HasColumnName("gevlv_agoutlb1")
                    .HasColumnType("decimal(18, 4)")
                    .HasDefaultValueSql("((0))");

                entity.Property(e => e.GevlvRatphaintkb1)
                    .HasColumnName("gevlv_ratphaintkb1")
                    .HasColumnType("decimal(18, 4)")
                    .HasDefaultValueSql("((0))");

                entity.Property(e => e.GevlvRatphaoutlb1)
                    .HasColumnName("gevlv_ratphaoutlb1")
                    .HasColumnType("decimal(18, 4)")
                    .HasDefaultValueSql("((0))");

                entity.Property(e => e.GroupingRatio)
                    .HasColumnName("grouping_ratio")
                    .HasColumnType("decimal(18, 4)")
                    .HasDefaultValueSql("((0))");

                entity.Property(e => e.HatlstrWMsg)
                    .HasColumnName("hatlstr_w_msg")
                    .HasColumnType("decimal(18, 4)")
                    .HasDefaultValueSql("((0))");

                entity.Property(e => e.HatlstsrWMsg)
                    .HasColumnName("hatlstsr_w_msg")
                    .HasColumnType("decimal(18, 4)")
                    .HasDefaultValueSql("((0))");

                entity.Property(e => e.HdTankCltPressDemand)
                    .HasColumnName("HdTank_CltPressDemand")
                    .HasColumnType("decimal(18, 4)")
                    .HasDefaultValueSql("((0))");

                entity.Property(e => e.HdtankCltpress)
                    .HasColumnName("hdtank_cltpress")
                    .HasColumnType("decimal(18, 4)")
                    .HasDefaultValueSql("((0))");

                entity.Property(e => e.HdtankCltpressDup1)
                    .HasColumnName("hdtank_cltpress_dup1")
                    .HasColumnType("decimal(18, 4)")
                    .HasDefaultValueSql("((0))");

                entity.Property(e => e.HdtankCltpressDup2)
                    .HasColumnName("hdtank_cltpress_dup2")
                    .HasColumnType("decimal(18, 4)")
                    .HasDefaultValueSql("((0))");

                entity.Property(e => e.HdtankCltpressg)
                    .HasColumnName("hdtank_cltpressg")
                    .HasColumnType("decimal(18, 4)")
                    .HasDefaultValueSql("((0))");

                entity.Property(e => e.HeadCltinpress)
                    .HasColumnName("head_cltinpress")
                    .HasColumnType("decimal(18, 4)")
                    .HasDefaultValueSql("((0))");

                entity.Property(e => e.HeadCltintemp)
                    .HasColumnName("head_cltintemp")
                    .HasColumnType("decimal(18, 4)")
                    .HasDefaultValueSql("((0))");

                entity.Property(e => e.HeadCltoutpress)
                    .HasColumnName("head_cltoutpress")
                    .HasColumnType("decimal(18, 4)")
                    .HasDefaultValueSql("((0))");

                entity.Property(e => e.HeadCltouttemp)
                    .HasColumnName("head_cltouttemp")
                    .HasColumnType("decimal(18, 4)")
                    .HasDefaultValueSql("((0))");

                entity.Property(e => e.HeadgallOilpress)
                    .HasColumnName("headgall_oilpress")
                    .HasColumnType("decimal(18, 4)")
                    .HasDefaultValueSql("((0))");

                entity.Property(e => e.HeaterOilintemp)
                    .HasColumnName("heater_oilintemp")
                    .HasColumnType("decimal(18, 4)")
                    .HasDefaultValueSql("((0))");

                entity.Property(e => e.IemCltoutpress)
                    .HasColumnName("iem_cltoutpress")
                    .HasColumnType("decimal(18, 4)")
                    .HasDefaultValueSql("((0))");

                entity.Property(e => e.IemCltouttemp)
                    .HasColumnName("iem_cltouttemp")
                    .HasColumnType("decimal(18, 4)")
                    .HasDefaultValueSql("((0))");

                entity.Property(e => e.IemCltouttempDup1)
                    .HasColumnName("iem_cltouttemp_dup1")
                    .HasColumnType("decimal(18, 4)")
                    .HasDefaultValueSql("((0))");

                entity.Property(e => e.IemCltouttempDup2)
                    .HasColumnName("iem_cltouttemp_dup2")
                    .HasColumnType("decimal(18, 4)")
                    .HasDefaultValueSql("((0))");

                entity.Property(e => e.Iemrun01Gastemp)
                    .HasColumnName("iemrun01_gastemp")
                    .HasColumnType("decimal(18, 4)")
                    .HasDefaultValueSql("((0))");

                entity.Property(e => e.Iemrun02Gastemp)
                    .HasColumnName("iemrun02_gastemp")
                    .HasColumnType("decimal(18, 4)")
                    .HasDefaultValueSql("((0))");

                entity.Property(e => e.Iemrun03Gastemp)
                    .HasColumnName("iemrun03_gastemp")
                    .HasColumnType("decimal(18, 4)")
                    .HasDefaultValueSql("((0))");

                entity.Property(e => e.Iemrun04Gastemp)
                    .HasColumnName("iemrun04_gastemp")
                    .HasColumnType("decimal(18, 4)")
                    .HasDefaultValueSql("((0))");

                entity.Property(e => e.IgctlDwltU16)
                    .HasColumnName("igctl_dwlt_u16")
                    .HasColumnType("decimal(18, 4)")
                    .HasDefaultValueSql("((0))");

                entity.Property(e => e.IgnIaRealS16)
                    .HasColumnName("ign_ia_real_s16")
                    .HasColumnType("decimal(18, 4)")
                    .HasDefaultValueSql("((0))");

                entity.Property(e => e.IgnIabasS16)
                    .HasColumnName("ign_iabas_s16")
                    .HasColumnType("decimal(18, 4)")
                    .HasDefaultValueSql("((0))");

                entity.Property(e => e.IkctlAgknkavrgS16)
                    .HasColumnName("ikctl_agknkavrg_s16")
                    .HasColumnType("decimal(18, 4)")
                    .HasDefaultValueSql("((0))");

                entity.Property(e => e.IkctlAgknkintAs160)
                    .HasColumnName("ikctl_agknkint_as16_0")
                    .HasColumnType("decimal(18, 4)")
                    .HasDefaultValueSql("((0))");

                entity.Property(e => e.IkctlAgknkintAs161)
                    .HasColumnName("ikctl_agknkint_as16_1")
                    .HasColumnType("decimal(18, 4)")
                    .HasDefaultValueSql("((0))");

                entity.Property(e => e.IkctlAgknkintAs162)
                    .HasColumnName("ikctl_agknkint_as16_2")
                    .HasColumnType("decimal(18, 4)")
                    .HasDefaultValueSql("((0))");

                entity.Property(e => e.IkctlAgknkintAs163)
                    .HasColumnName("ikctl_agknkint_as16_3")
                    .HasColumnType("decimal(18, 4)")
                    .HasDefaultValueSql("((0))");

                entity.Property(e => e.IkctlAgknkintAs164)
                    .HasColumnName("ikctl_agknkint_as16_4")
                    .HasColumnType("decimal(18, 4)")
                    .HasDefaultValueSql("((0))");

                entity.Property(e => e.IkctlAgknkintAs165)
                    .HasColumnName("ikctl_agknkint_as16_5")
                    .HasColumnType("decimal(18, 4)")
                    .HasDefaultValueSql("((0))");

                entity.Property(e => e.IkctlAgknkrtdtaryS160)
                    .HasColumnName("ikctl_agknkrtdtary_s16_0")
                    .HasColumnType("decimal(18, 4)")
                    .HasDefaultValueSql("((0))");

                entity.Property(e => e.IkctlAgknkrtdtaryS161)
                    .HasColumnName("ikctl_agknkrtdtary_s16_1")
                    .HasColumnType("decimal(18, 4)")
                    .HasDefaultValueSql("((0))");

                entity.Property(e => e.IkctlAgknkrtdtaryS162)
                    .HasColumnName("ikctl_agknkrtdtary_s16_2")
                    .HasColumnType("decimal(18, 4)")
                    .HasDefaultValueSql("((0))");

                entity.Property(e => e.IkctlAgknkrtdtaryS163)
                    .HasColumnName("ikctl_agknkrtdtary_s16_3")
                    .HasColumnType("decimal(18, 4)")
                    .HasDefaultValueSql("((0))");

                entity.Property(e => e.IkctlAgknkrtdtaryS164)
                    .HasColumnName("ikctl_agknkrtdtary_s16_4")
                    .HasColumnType("decimal(18, 4)")
                    .HasDefaultValueSql("((0))");

                entity.Property(e => e.IkctlAgknkrtdtaryS165)
                    .HasColumnName("ikctl_agknkrtdtary_s16_5")
                    .HasColumnType("decimal(18, 4)")
                    .HasDefaultValueSql("((0))");

                entity.Property(e => e.IkctlCntrpreignAu160)
                    .HasColumnName("ikctl_cntrpreign_au16_0")
                    .HasColumnType("decimal(18, 4)")
                    .HasDefaultValueSql("((0))");

                entity.Property(e => e.IkctlCntrpreignAu161)
                    .HasColumnName("ikctl_cntrpreign_au16_1")
                    .HasColumnType("decimal(18, 4)")
                    .HasDefaultValueSql("((0))");

                entity.Property(e => e.IkctlCntrpreignAu162)
                    .HasColumnName("ikctl_cntrpreign_au16_2")
                    .HasColumnType("decimal(18, 4)")
                    .HasDefaultValueSql("((0))");

                entity.Property(e => e.IkctlCntrpreignAu163)
                    .HasColumnName("ikctl_cntrpreign_au16_3")
                    .HasColumnType("decimal(18, 4)")
                    .HasDefaultValueSql("((0))");

                entity.Property(e => e.IkctlCntrpreignAu164)
                    .HasColumnName("ikctl_cntrpreign_au16_4")
                    .HasColumnType("decimal(18, 4)")
                    .HasDefaultValueSql("((0))");

                entity.Property(e => e.IkctlCntrpreignAu165)
                    .HasColumnName("ikctl_cntrpreign_au16_5")
                    .HasColumnType("decimal(18, 4)")
                    .HasDefaultValueSql("((0))");

                entity.Property(e => e.Iknockadjav)
                    .HasColumnName("iknockadjav")
                    .HasColumnType("decimal(18, 4)")
                    .HasDefaultValueSql("((0))");

                entity.Property(e => e.InjsysAgeoisyn00)
                    .HasColumnName("injsys_ageoisyn0_0")
                    .HasColumnType("decimal(18, 4)")
                    .HasDefaultValueSql("((0))");

                entity.Property(e => e.InjsysMfengfurate)
                    .HasColumnName("injsys_mfengfurate")
                    .HasColumnType("decimal(18, 4)")
                    .HasDefaultValueSql("((0))");

                entity.Property(e => e.InjsysRatfum)
                    .HasColumnName("injsys_ratfum")
                    .HasColumnType("decimal(18, 4)")
                    .HasDefaultValueSql("((0))");

                entity.Property(e => e.InjsysStinjmod)
                    .HasColumnName("injsys_stinjmod")
                    .HasColumnType("decimal(18, 4)")
                    .HasDefaultValueSql("((0))");

                entity.Property(e => e.InjsysTiinjsum)
                    .HasColumnName("injsys_tiinjsum")
                    .HasColumnType("decimal(18, 4)")
                    .HasDefaultValueSql("((0))");

                entity.Property(e => e.InletCircQty)
                    .HasColumnName("inlet_circ_qty")
                    .HasColumnType("decimal(18, 4)")
                    .HasDefaultValueSql("((0))");

                entity.Property(e => e.InletCircQtyDup1)
                    .HasColumnName("inlet_circ_qty_dup1")
                    .HasColumnType("decimal(18, 4)")
                    .HasDefaultValueSql("((0))");

                entity.Property(e => e.Iout)
                    .HasColumnName("iout")
                    .HasColumnType("decimal(18, 4)")
                    .HasDefaultValueSql("((0))");

                entity.Property(e => e.Iout1)
                    .HasColumnName("iout1")
                    .HasColumnType("decimal(18, 4)")
                    .HasDefaultValueSql("((0))");

                entity.Property(e => e.Iout2)
                    .HasColumnName("iout2")
                    .HasColumnType("decimal(18, 4)")
                    .HasDefaultValueSql("((0))");

                entity.Property(e => e.Iout3)
                    .HasColumnName("iout3")
                    .HasColumnType("decimal(18, 4)")
                    .HasDefaultValueSql("((0))");

                entity.Property(e => e.Kistlerclr1Cltinpress)
                    .HasColumnName("kistlerclr1_cltinpress")
                    .HasColumnType("decimal(18, 4)")
                    .HasDefaultValueSql("((0))");

                entity.Property(e => e.Kistlerclr1Cltintemp)
                    .HasColumnName("kistlerclr1_cltintemp")
                    .HasColumnType("decimal(18, 4)")
                    .HasDefaultValueSql("((0))");

                entity.Property(e => e.Kistlerclr1Cltoutpress)
                    .HasColumnName("kistlerclr1_cltoutpress")
                    .HasColumnType("decimal(18, 4)")
                    .HasDefaultValueSql("((0))");

                entity.Property(e => e.Kistlerclr1Cltoutpressg)
                    .HasColumnName("kistlerclr1_cltoutpressg")
                    .HasColumnType("decimal(18, 4)")
                    .HasDefaultValueSql("((0))");

                entity.Property(e => e.Kistlerclr1Cltouttemp)
                    .HasColumnName("kistlerclr1_cltouttemp")
                    .HasColumnType("decimal(18, 4)")
                    .HasDefaultValueSql("((0))");

                entity.Property(e => e.Kistlerclr1Cltretpress)
                    .HasColumnName("kistlerclr1_cltretpress")
                    .HasColumnType("decimal(18, 4)")
                    .HasDefaultValueSql("((0))");

                entity.Property(e => e.Kistlerclr1CltretpressDup1)
                    .HasColumnName("kistlerclr1_cltretpress_dup1")
                    .HasColumnType("decimal(18, 4)")
                    .HasDefaultValueSql("((0))");

                entity.Property(e => e.Kistlerclr2Cltoutpress)
                    .HasColumnName("kistlerclr2_cltoutpress")
                    .HasColumnType("decimal(18, 4)")
                    .HasDefaultValueSql("((0))");

                entity.Property(e => e.Kistlerclr2Cltoutpressg)
                    .HasColumnName("kistlerclr2_cltoutpressg")
                    .HasColumnType("decimal(18, 4)")
                    .HasDefaultValueSql("((0))");

                entity.Property(e => e.Kistlerclr2Cltretpress)
                    .HasColumnName("kistlerclr2_cltretpress")
                    .HasColumnType("decimal(18, 4)")
                    .HasDefaultValueSql("((0))");

                entity.Property(e => e.Kistlerclr2CltretpressDup1)
                    .HasColumnName("kistlerclr2_cltretpress_dup1")
                    .HasColumnType("decimal(18, 4)")
                    .HasDefaultValueSql("((0))");

                entity.Property(e => e.KmaFuelflow)
                    .HasColumnName("kma_fuelflow")
                    .HasColumnType("decimal(18, 4)")
                    .HasDefaultValueSql("((0))");

                entity.Property(e => e.KmaFuelflowDup1)
                    .HasColumnName("kma_fuelflow_dup1")
                    .HasColumnType("decimal(18, 4)")
                    .HasDefaultValueSql("((0))");

                entity.Property(e => e.KmaFuelflowmassave)
                    .HasColumnName("kma_fuelflowmassave")
                    .HasColumnType("decimal(18, 4)")
                    .HasDefaultValueSql("((0))");

                entity.Property(e => e.KmaFuelflowmassaveDup1)
                    .HasColumnName("kma_fuelflowmassave_dup1")
                    .HasColumnType("decimal(18, 4)")
                    .HasDefaultValueSql("((0))");

                entity.Property(e => e.KmaFuelflowmassaveDup2)
                    .HasColumnName("kma_fuelflowmassave_dup2")
                    .HasColumnType("decimal(18, 4)")
                    .HasDefaultValueSql("((0))");

                entity.Property(e => e.KmaFuelflowmassinst)
                    .HasColumnName("kma_fuelflowmassinst")
                    .HasColumnType("decimal(18, 4)")
                    .HasDefaultValueSql("((0))");

                entity.Property(e => e.KmaFuelflowmassinstDup1)
                    .HasColumnName("kma_fuelflowmassinst_dup1")
                    .HasColumnType("decimal(18, 4)")
                    .HasDefaultValueSql("((0))");

                entity.Property(e => e.KmaFuelflowmasssd)
                    .HasColumnName("kma_fuelflowmasssd")
                    .HasColumnType("decimal(18, 4)")
                    .HasDefaultValueSql("((0))");

                entity.Property(e => e.KmaFuelflowmasssdDup1)
                    .HasColumnName("kma_fuelflowmasssd_dup1")
                    .HasColumnType("decimal(18, 4)")
                    .HasDefaultValueSql("((0))");

                entity.Property(e => e.KmaFuelflowvolave)
                    .HasColumnName("kma_fuelflowvolave")
                    .HasColumnType("decimal(18, 4)")
                    .HasDefaultValueSql("((0))");

                entity.Property(e => e.KmaFuelflowvolaveDup1)
                    .HasColumnName("kma_fuelflowvolave_dup1")
                    .HasColumnType("decimal(18, 4)")
                    .HasDefaultValueSql("((0))");

                entity.Property(e => e.KmaFuelflowvolsd)
                    .HasColumnName("kma_fuelflowvolsd")
                    .HasColumnType("decimal(18, 4)")
                    .HasDefaultValueSql("((0))");

                entity.Property(e => e.KmaFuelflowvolsdDup1)
                    .HasColumnName("kma_fuelflowvolsd_dup1")
                    .HasColumnType("decimal(18, 4)")
                    .HasDefaultValueSql("((0))");

                entity.Property(e => e.KmaFuelinpress)
                    .HasColumnName("kma_fuelinpress")
                    .HasColumnType("decimal(18, 4)")
                    .HasDefaultValueSql("((0))");

                entity.Property(e => e.KmaFuelinpressDup1)
                    .HasColumnName("kma_fuelinpress_dup1")
                    .HasColumnType("decimal(18, 4)")
                    .HasDefaultValueSql("((0))");

                entity.Property(e => e.KmaFuelintemp)
                    .HasColumnName("kma_fuelintemp")
                    .HasColumnType("decimal(18, 4)")
                    .HasDefaultValueSql("((0))");

                entity.Property(e => e.KmaFuelintempDup1)
                    .HasColumnName("kma_fuelintemp_dup1")
                    .HasColumnType("decimal(18, 4)")
                    .HasDefaultValueSql("((0))");

                entity.Property(e => e.KmaFuelintempdemand)
                    .HasColumnName("kma_fuelintempdemand")
                    .HasColumnType("decimal(18, 4)")
                    .HasDefaultValueSql("((0))");

                entity.Property(e => e.KmaFuelintempdemandDup1)
                    .HasColumnName("kma_fuelintempdemand_dup1")
                    .HasColumnType("decimal(18, 4)")
                    .HasDefaultValueSql("((0))");

                entity.Property(e => e.KmaFueloutpress)
                    .HasColumnName("kma_fueloutpress")
                    .HasColumnType("decimal(18, 4)")
                    .HasDefaultValueSql("((0))");

                entity.Property(e => e.KmaFueloutpressDup1)
                    .HasColumnName("kma_fueloutpress_dup1")
                    .HasColumnType("decimal(18, 4)")
                    .HasDefaultValueSql("((0))");

                entity.Property(e => e.KmaFuelouttemp)
                    .HasColumnName("kma_fuelouttemp")
                    .HasColumnType("decimal(18, 4)")
                    .HasDefaultValueSql("((0))");

                entity.Property(e => e.KmaFuelouttempDup1)
                    .HasColumnName("kma_fuelouttemp_dup1")
                    .HasColumnType("decimal(18, 4)")
                    .HasDefaultValueSql("((0))");

                entity.Property(e => e.KmaFuelouttempdemand)
                    .HasColumnName("kma_fuelouttempdemand")
                    .HasColumnType("decimal(18, 4)")
                    .HasDefaultValueSql("((0))");

                entity.Property(e => e.KmaFuelouttempdemandDup1)
                    .HasColumnName("kma_fuelouttempdemand_dup1")
                    .HasColumnType("decimal(18, 4)")
                    .HasDefaultValueSql("((0))");

                entity.Property(e => e.KmaFuelretpress)
                    .HasColumnName("kma_fuelretpress")
                    .HasColumnType("decimal(18, 4)")
                    .HasDefaultValueSql("((0))");

                entity.Property(e => e.KmaFuelretpressDup1)
                    .HasColumnName("kma_fuelretpress_dup1")
                    .HasColumnType("decimal(18, 4)")
                    .HasDefaultValueSql("((0))");

                entity.Property(e => e.KmaInletCirc)
                    .HasColumnName("kma_inlet_circ")
                    .HasColumnType("decimal(18, 4)")
                    .HasDefaultValueSql("((0))");

                entity.Property(e => e.KmaOutletCirc)
                    .HasColumnName("kma_outlet_circ")
                    .HasColumnType("decimal(18, 4)")
                    .HasDefaultValueSql("((0))");

                entity.Property(e => e.KmaReqInletCirc)
                    .HasColumnName("kma_req_inlet_circ")
                    .HasColumnType("decimal(18, 4)")
                    .HasDefaultValueSql("((0))");

                entity.Property(e => e.KmaReqOutletCirc)
                    .HasColumnName("kma_req_outlet_circ")
                    .HasColumnType("decimal(18, 4)")
                    .HasDefaultValueSql("((0))");

                entity.Property(e => e.KmainlFuelcircdemand)
                    .HasColumnName("kmainl_fuelcircdemand")
                    .HasColumnType("decimal(18, 4)")
                    .HasDefaultValueSql("((0))");

                entity.Property(e => e.KmainlFuelcircdemandDup1)
                    .HasColumnName("kmainl_fuelcircdemand_dup1")
                    .HasColumnType("decimal(18, 4)")
                    .HasDefaultValueSql("((0))");

                entity.Property(e => e.KmainlFueltempdemand)
                    .HasColumnName("kmainl_fueltempdemand")
                    .HasColumnType("decimal(18, 4)")
                    .HasDefaultValueSql("((0))");

                entity.Property(e => e.KmaoutFuelcircdemand)
                    .HasColumnName("kmaout_fuelcircdemand")
                    .HasColumnType("decimal(18, 4)")
                    .HasDefaultValueSql("((0))");

                entity.Property(e => e.KmaoutFuelcircdemandDup1)
                    .HasColumnName("kmaout_fuelcircdemand_dup1")
                    .HasColumnType("decimal(18, 4)")
                    .HasDefaultValueSql("((0))");

                entity.Property(e => e.KmaoutFueltempdemand)
                    .HasColumnName("kmaout_fueltempdemand")
                    .HasColumnType("decimal(18, 4)")
                    .HasDefaultValueSql("((0))");

                entity.Property(e => e.LamsonbWMsg)
                    .HasColumnName("lamsonb_w_msg")
                    .HasColumnType("decimal(18, 4)")
                    .HasDefaultValueSql("((0))");

                entity.Property(e => e.Lmeasured)
                    .HasColumnName("lmeasured")
                    .HasColumnType("decimal(18, 4)")
                    .HasDefaultValueSql("((0))");

                entity.Property(e => e.LocationTypeId).HasColumnName("locationTypeID");

                entity.Property(e => e.Log)
                    .HasColumnName("log")
                    .HasColumnType("decimal(18, 4)")
                    .HasDefaultValueSql("((0))");

                entity.Property(e => e.LogDate)
                    .HasColumnName("log_date")
                    .HasMaxLength(50)
                    .IsUnicode(false)
                    .HasDefaultValueSql("((0))");

                entity.Property(e => e.LogTime)
                    .HasColumnName("log_time")
                    .HasMaxLength(50)
                    .IsUnicode(false)
                    .HasDefaultValueSql("((0))");

                entity.Property(e => e.Logno)
                    .HasColumnName("logno")
                    .HasColumnType("decimal(18, 4)")
                    .HasDefaultValueSql("((0))");

                entity.Property(e => e.Loopno)
                    .HasColumnName("loopno")
                    .HasColumnType("decimal(18, 4)")
                    .HasDefaultValueSql("((0))");

                entity.Property(e => e.MinoilpressureAlarm)
                    .HasColumnName("minoilpressure_alarm")
                    .HasColumnType("decimal(18, 4)")
                    .HasDefaultValueSql("((0))");

                entity.Property(e => e.MsdkWMsg)
                    .HasColumnName("msdk_w_msg")
                    .HasColumnType("decimal(18, 4)")
                    .HasDefaultValueSql("((0))");

                entity.Property(e => e.MsdksWMsg)
                    .HasColumnName("msdks_w_msg")
                    .HasColumnType("decimal(18, 4)")
                    .HasDefaultValueSql("((0))");

                entity.Property(e => e.MshfmWMsg)
                    .HasColumnName("mshfm_w_msg")
                    .HasColumnType("decimal(18, 4)")
                    .HasDefaultValueSql("((0))");

                entity.Property(e => e.Mssconcsensor)
                    .HasColumnName("mssconcsensor")
                    .HasColumnType("decimal(18, 4)")
                    .HasDefaultValueSql("((0))");

                entity.Property(e => e.Mssdilratio)
                    .HasColumnName("mssdilratio")
                    .HasColumnType("decimal(18, 4)")
                    .HasDefaultValueSql("((0))");

                entity.Property(e => e.Nengine)
                    .HasColumnName("nengine")
                    .HasColumnType("decimal(18, 4)")
                    .HasDefaultValueSql("((0))");

                entity.Property(e => e.NumAvgMassVals)
                    .HasColumnName("num_avg_mass_vals")
                    .HasColumnType("decimal(18, 4)")
                    .HasDefaultValueSql("((0))");

                entity.Property(e => e.NumAvgMassValsDup1)
                    .HasColumnName("num_avg_mass_vals_dup1")
                    .HasColumnType("decimal(18, 4)")
                    .HasDefaultValueSql("((0))");

                entity.Property(e => e.NumAvgVolVals)
                    .HasColumnName("num_avg_vol_vals")
                    .HasColumnType("decimal(18, 4)")
                    .HasDefaultValueSql("((0))");

                entity.Property(e => e.NumAvgVolValsDup1)
                    .HasColumnName("num_avg_vol_vals_dup1")
                    .HasColumnType("decimal(18, 4)")
                    .HasDefaultValueSql("((0))");

                entity.Property(e => e.OfmsndkWMsg)
                    .HasColumnName("ofmsndk_w_msg")
                    .HasColumnType("decimal(18, 4)")
                    .HasDefaultValueSql("((0))");

                entity.Property(e => e.OilPswmp)
                    .HasColumnName("oil_pswmp")
                    .HasColumnType("decimal(18, 4)")
                    .HasDefaultValueSql("((0))");

                entity.Property(e => e.OilTvlvtrainpchmbmdl)
                    .HasColumnName("oil_tvlvtrainpchmbmdl")
                    .HasColumnType("decimal(18, 4)")
                    .HasDefaultValueSql("((0))");

                entity.Property(e => e.OilclrCltflow)
                    .HasColumnName("oilclr_cltflow")
                    .HasColumnType("decimal(18, 4)")
                    .HasDefaultValueSql("((0))");

                entity.Property(e => e.OilclrCltinpress)
                    .HasColumnName("oilclr_cltinpress")
                    .HasColumnType("decimal(18, 4)")
                    .HasDefaultValueSql("((0))");

                entity.Property(e => e.OilclrCltintemp)
                    .HasColumnName("oilclr_cltintemp")
                    .HasColumnType("decimal(18, 4)")
                    .HasDefaultValueSql("((0))");

                entity.Property(e => e.OilclrCltintempDup1)
                    .HasColumnName("oilclr_cltintemp_dup1")
                    .HasColumnType("decimal(18, 4)")
                    .HasDefaultValueSql("((0))");

                entity.Property(e => e.OilclrCltouttemp)
                    .HasColumnName("oilclr_cltouttemp")
                    .HasColumnType("decimal(18, 4)")
                    .HasDefaultValueSql("((0))");

                entity.Property(e => e.OilclrOilflow)
                    .HasColumnName("oilclr_oilflow")
                    .HasColumnType("decimal(18, 4)")
                    .HasDefaultValueSql("((0))");

                entity.Property(e => e.OilclrOilintemp)
                    .HasColumnName("oilclr_oilintemp")
                    .HasColumnType("decimal(18, 4)")
                    .HasDefaultValueSql("((0))");

                entity.Property(e => e.OilclrOilouttemp)
                    .HasColumnName("oilclr_oilouttemp")
                    .HasColumnType("decimal(18, 4)")
                    .HasDefaultValueSql("((0))");

                entity.Property(e => e.OilclrOilouttempDup1)
                    .HasColumnName("oilclr_oilouttemp_dup1")
                    .HasColumnType("decimal(18, 4)")
                    .HasDefaultValueSql("((0))");

                entity.Property(e => e.OilclrOutpress)
                    .HasColumnName("oilclr_outpress")
                    .HasColumnType("decimal(18, 4)")
                    .HasDefaultValueSql("((0))");

                entity.Property(e => e.OilclrOutpressg)
                    .HasColumnName("oilclr_outpressg")
                    .HasColumnType("decimal(18, 4)")
                    .HasDefaultValueSql("((0))");

                entity.Property(e => e.OilcmbdsenPsnsr)
                    .HasColumnName("oilcmbdsen_psnsr")
                    .HasColumnType("decimal(18, 4)")
                    .HasDefaultValueSql("((0))");

                entity.Property(e => e.OilcmbdsenTsnsr)
                    .HasColumnName("oilcmbdsen_tsnsr")
                    .HasColumnType("decimal(18, 4)")
                    .HasDefaultValueSql("((0))");

                entity.Property(e => e.OilcylhdtT)
                    .HasColumnName("oilcylhdt_t")
                    .HasColumnType("decimal(18, 4)")
                    .HasDefaultValueSql("((0))");

                entity.Property(e => e.OilpctlPnom)
                    .HasColumnName("oilpctl_pnom")
                    .HasColumnType("decimal(18, 4)")
                    .HasDefaultValueSql("((0))");

                entity.Property(e => e.OilpmpRps)
                    .HasColumnName("oilpmp_rps")
                    .HasColumnType("decimal(18, 4)")
                    .HasDefaultValueSql("((0))");

                entity.Property(e => e.OilpumpOutpress)
                    .HasColumnName("oilpump_outpress")
                    .HasColumnType("decimal(18, 4)")
                    .HasDefaultValueSql("((0))");

                entity.Property(e => e.OilpumpOutpressg)
                    .HasColumnName("oilpump_outpressg")
                    .HasColumnType("decimal(18, 4)")
                    .HasDefaultValueSql("((0))");

                entity.Property(e => e.OilswmptT)
                    .HasColumnName("oilswmpt_t")
                    .HasColumnType("decimal(18, 4)")
                    .HasDefaultValueSql("((0))");

                entity.Property(e => e.OraWMsg)
                    .HasColumnName("ora_w_msg")
                    .HasColumnType("decimal(18, 4)")
                    .HasDefaultValueSql("((0))");

                entity.Property(e => e.OutletCircQty)
                    .HasColumnName("outlet_circ_qty")
                    .HasColumnType("decimal(18, 4)")
                    .HasDefaultValueSql("((0))");

                entity.Property(e => e.OutletCircQtyDup1)
                    .HasColumnName("outlet_circ_qty_dup1")
                    .HasColumnType("decimal(18, 4)")
                    .HasDefaultValueSql("((0))");

                entity.Property(e => e.PabnavWMsg)
                    .HasColumnName("pabnav_w_msg")
                    .HasColumnType("decimal(18, 4)")
                    .HasDefaultValueSql("((0))");

                entity.Property(e => e.Pboost)
                    .HasColumnName("pboost")
                    .HasColumnType("decimal(18, 4)")
                    .HasDefaultValueSql("((0))");

                entity.Property(e => e.PbrintWMsg)
                    .HasColumnName("pbrint_w_msg")
                    .HasColumnType("decimal(18, 4)")
                    .HasDefaultValueSql("((0))");

                entity.Property(e => e.PcCodc)
                    .HasColumnName("pc_codc")
                    .HasColumnType("decimal(18, 4)")
                    .HasDefaultValueSql("((0))");

                entity.Property(e => e.PcCos)
                    .HasColumnName("pc_cos")
                    .HasColumnType("decimal(18, 4)")
                    .HasDefaultValueSql("((0))");

                entity.Property(e => e.Pcf)
                    .HasColumnName("pcf")
                    .HasColumnType("decimal(18, 4)")
                    .HasDefaultValueSql("((0))");

                entity.Property(e => e.PcjOilinpress)
                    .HasColumnName("pcj_oilinpress")
                    .HasColumnType("decimal(18, 4)")
                    .HasDefaultValueSql("((0))");

                entity.Property(e => e.PcjOilinpressg)
                    .HasColumnName("pcj_oilinpressg")
                    .HasColumnType("decimal(18, 4)")
                    .HasDefaultValueSql("((0))");

                entity.Property(e => e.PenvP)
                    .HasColumnName("penv_p")
                    .HasColumnType("decimal(18, 4)")
                    .HasDefaultValueSql("((0))");

                entity.Property(e => e.PerfCorrFactor)
                    .HasColumnName("perf_corr_factor")
                    .HasColumnType("decimal(18, 4)")
                    .HasDefaultValueSql("((0))");

                entity.Property(e => e.PlenAirpress)
                    .HasColumnName("plen_airpress")
                    .HasColumnType("decimal(18, 4)")
                    .HasDefaultValueSql("((0))");

                entity.Property(e => e.PlenAirpressDup1)
                    .HasColumnName("plen_airpress_dup1")
                    .HasColumnType("decimal(18, 4)")
                    .HasDefaultValueSql("((0))");

                entity.Property(e => e.PlenAirpressDup2)
                    .HasColumnName("plen_airpress_dup2")
                    .HasColumnType("decimal(18, 4)")
                    .HasDefaultValueSql("((0))");

                entity.Property(e => e.PlenAirpressLh)
                    .HasColumnName("plen_airpress_lh")
                    .HasColumnType("decimal(18, 4)")
                    .HasDefaultValueSql("((0))");

                entity.Property(e => e.PlenAirpressLhDup1)
                    .HasColumnName("plen_airpress_lh_dup1")
                    .HasColumnType("decimal(18, 4)")
                    .HasDefaultValueSql("((0))");

                entity.Property(e => e.PlenAirpressRh)
                    .HasColumnName("plen_airpress_rh")
                    .HasColumnType("decimal(18, 4)")
                    .HasDefaultValueSql("((0))");

                entity.Property(e => e.PlenAirpressRhDup1)
                    .HasColumnName("plen_airpress_rh_dup1")
                    .HasColumnType("decimal(18, 4)")
                    .HasDefaultValueSql("((0))");

                entity.Property(e => e.PlenAirpressabs)
                    .HasColumnName("plen_airpressabs")
                    .HasColumnType("decimal(18, 4)")
                    .HasDefaultValueSql("((0))");

                entity.Property(e => e.PlenAirpressabsDup1)
                    .HasColumnName("plen_airpressabs_dup1")
                    .HasColumnType("decimal(18, 4)")
                    .HasDefaultValueSql("((0))");

                entity.Property(e => e.PlenAirtemp)
                    .HasColumnName("plen_airtemp")
                    .HasColumnType("decimal(18, 4)")
                    .HasDefaultValueSql("((0))");

                entity.Property(e => e.PlenAirtempDup1)
                    .HasColumnName("plen_airtemp_dup1")
                    .HasColumnType("decimal(18, 4)")
                    .HasDefaultValueSql("((0))");

                entity.Property(e => e.PlenAirtempDup2)
                    .HasColumnName("plen_airtemp_dup2")
                    .HasColumnType("decimal(18, 4)")
                    .HasDefaultValueSql("((0))");

                entity.Property(e => e.PlenAirtempLh)
                    .HasColumnName("plen_airtemp_lh")
                    .HasColumnType("decimal(18, 4)")
                    .HasDefaultValueSql("((0))");

                entity.Property(e => e.PlenAirtempLhDup1)
                    .HasColumnName("plen_airtemp_lh_dup1")
                    .HasColumnType("decimal(18, 4)")
                    .HasDefaultValueSql("((0))");

                entity.Property(e => e.PlenAirtempRh)
                    .HasColumnName("plen_airtemp_rh")
                    .HasColumnType("decimal(18, 4)")
                    .HasDefaultValueSql("((0))");

                entity.Property(e => e.PlenAirtempRhDup1)
                    .HasColumnName("plen_airtemp_rh_dup1")
                    .HasColumnType("decimal(18, 4)")
                    .HasDefaultValueSql("((0))");

                entity.Property(e => e.PlenAirtempdemand)
                    .HasColumnName("plen_airtempdemand")
                    .HasColumnType("decimal(18, 4)")
                    .HasDefaultValueSql("((0))");

                entity.Property(e => e.Plenrun01Airtemp)
                    .HasColumnName("plenrun01_airtemp")
                    .HasColumnType("decimal(18, 4)")
                    .HasDefaultValueSql("((0))");

                entity.Property(e => e.Plenrun01AirtempDup1)
                    .HasColumnName("plenrun01_airtemp_dup1")
                    .HasColumnType("decimal(18, 4)")
                    .HasDefaultValueSql("((0))");

                entity.Property(e => e.Plenrun01AirtempRh)
                    .HasColumnName("plenrun01_airtemp_rh")
                    .HasColumnType("decimal(18, 4)")
                    .HasDefaultValueSql("((0))");

                entity.Property(e => e.Plenrun02Airtemp)
                    .HasColumnName("plenrun02_airtemp")
                    .HasColumnType("decimal(18, 4)")
                    .HasDefaultValueSql("((0))");

                entity.Property(e => e.Plenrun02AirtempDup1)
                    .HasColumnName("plenrun02_airtemp_dup1")
                    .HasColumnType("decimal(18, 4)")
                    .HasDefaultValueSql("((0))");

                entity.Property(e => e.Plenrun02AirtempRh)
                    .HasColumnName("plenrun02_airtemp_rh")
                    .HasColumnType("decimal(18, 4)")
                    .HasDefaultValueSql("((0))");

                entity.Property(e => e.Plenrun03Airtemp)
                    .HasColumnName("plenrun03_airtemp")
                    .HasColumnType("decimal(18, 4)")
                    .HasDefaultValueSql("((0))");

                entity.Property(e => e.Plenrun03AirtempDup1)
                    .HasColumnName("plenrun03_airtemp_dup1")
                    .HasColumnType("decimal(18, 4)")
                    .HasDefaultValueSql("((0))");

                entity.Property(e => e.Plenrun03AirtempRh)
                    .HasColumnName("plenrun03_airtemp_rh")
                    .HasColumnType("decimal(18, 4)")
                    .HasDefaultValueSql("((0))");

                entity.Property(e => e.Plenrun04Airtemp)
                    .HasColumnName("plenrun04_airtemp")
                    .HasColumnType("decimal(18, 4)")
                    .HasDefaultValueSql("((0))");

                entity.Property(e => e.Plenrun04AirtempDup1)
                    .HasColumnName("plenrun04_airtemp_dup1")
                    .HasColumnType("decimal(18, 4)")
                    .HasDefaultValueSql("((0))");

                entity.Property(e => e.Plenrun04AirtempRh)
                    .HasColumnName("plenrun04_airtemp_rh")
                    .HasColumnType("decimal(18, 4)")
                    .HasDefaultValueSql("((0))");

                entity.Property(e => e.Plenrun05Airtemp)
                    .HasColumnName("plenrun05_airtemp")
                    .HasColumnType("decimal(18, 4)")
                    .HasDefaultValueSql("((0))");

                entity.Property(e => e.Plenrun05AirtempRh)
                    .HasColumnName("plenrun05_airtemp_rh")
                    .HasColumnType("decimal(18, 4)")
                    .HasDefaultValueSql("((0))");

                entity.Property(e => e.Plenrun06Airtemp)
                    .HasColumnName("plenrun06_airtemp")
                    .HasColumnType("decimal(18, 4)")
                    .HasDefaultValueSql("((0))");

                entity.Property(e => e.Plenrun06AirtempRh)
                    .HasColumnName("plenrun06_airtemp_rh")
                    .HasColumnType("decimal(18, 4)")
                    .HasDefaultValueSql("((0))");

                entity.Property(e => e.Plenrun07AirtempLh)
                    .HasColumnName("plenrun07_airtemp_lh")
                    .HasColumnType("decimal(18, 4)")
                    .HasDefaultValueSql("((0))");

                entity.Property(e => e.Plenrun08AirtempLh)
                    .HasColumnName("plenrun08_airtemp_lh")
                    .HasColumnType("decimal(18, 4)")
                    .HasDefaultValueSql("((0))");

                entity.Property(e => e.Plenrun09AirtempLh)
                    .HasColumnName("plenrun09_airtemp_lh")
                    .HasColumnType("decimal(18, 4)")
                    .HasDefaultValueSql("((0))");

                entity.Property(e => e.Plenrun10AirtempLh)
                    .HasColumnName("plenrun10_airtemp_lh")
                    .HasColumnType("decimal(18, 4)")
                    .HasDefaultValueSql("((0))");

                entity.Property(e => e.Plenrun11AirtempLh)
                    .HasColumnName("plenrun11_airtemp_lh")
                    .HasColumnType("decimal(18, 4)")
                    .HasDefaultValueSql("((0))");

                entity.Property(e => e.Plenrun12AirtempLh)
                    .HasColumnName("plenrun12_airtemp_lh")
                    .HasColumnType("decimal(18, 4)")
                    .HasDefaultValueSql("((0))");

                entity.Property(e => e.Pmanifold)
                    .HasColumnName("pmanifold")
                    .HasColumnType("decimal(18, 4)")
                    .HasDefaultValueSql("((0))");

                entity.Property(e => e.Prail)
                    .HasColumnName("prail")
                    .HasColumnType("decimal(18, 4)")
                    .HasDefaultValueSql("((0))");

                entity.Property(e => e.PristWMsg)
                    .HasColumnName("prist_w_msg")
                    .HasColumnType("decimal(18, 4)")
                    .HasDefaultValueSql("((0))");

                entity.Property(e => e.PrsollWMsg)
                    .HasColumnName("prsoll_w_msg")
                    .HasColumnType("decimal(18, 4)")
                    .HasDefaultValueSql("((0))");

                entity.Property(e => e.PsrWMsg)
                    .HasColumnName("psr_w_msg")
                    .HasColumnType("decimal(18, 4)")
                    .HasDefaultValueSql("((0))");

                entity.Property(e => e.PsrsWMsg)
                    .HasColumnName("psrs_w_msg")
                    .HasColumnType("decimal(18, 4)")
                    .HasDefaultValueSql("((0))");

                entity.Property(e => e.PtcopTrqclth)
                    .HasColumnName("ptcop_trqclth")
                    .HasColumnType("decimal(18, 4)")
                    .HasDefaultValueSql("((0))");

                entity.Property(e => e.PtnclgvlvStps)
                    .HasColumnName("ptnclgvlv_stps")
                    .HasColumnType("decimal(18, 4)")
                    .HasDefaultValueSql("((0))");

                entity.Property(e => e.Ptobrg01Temp)
                    .HasColumnName("ptobrg01_temp")
                    .HasColumnType("decimal(18, 4)")
                    .HasDefaultValueSql("((0))");

                entity.Property(e => e.Ptobrg01TempDup1)
                    .HasColumnName("ptobrg01_temp_dup1")
                    .HasColumnType("decimal(18, 4)")
                    .HasDefaultValueSql("((0))");

                entity.Property(e => e.Ptobrg02Temp)
                    .HasColumnName("ptobrg02_temp")
                    .HasColumnType("decimal(18, 4)")
                    .HasDefaultValueSql("((0))");

                entity.Property(e => e.Ptobrg02TempDup1)
                    .HasColumnName("ptobrg02_temp_dup1")
                    .HasColumnType("decimal(18, 4)")
                    .HasDefaultValueSql("((0))");

                entity.Property(e => e.PtobrgfrTemp)
                    .HasColumnName("ptobrgfr_temp")
                    .HasColumnType("decimal(18, 4)")
                    .HasDefaultValueSql("((0))");

                entity.Property(e => e.PtobrgrrTemp)
                    .HasColumnName("ptobrgrr_temp")
                    .HasColumnType("decimal(18, 4)")
                    .HasDefaultValueSql("((0))");

                entity.Property(e => e.PvdgruWMsg)
                    .HasColumnName("pvdgru_w_msg")
                    .HasColumnType("decimal(18, 4)")
                    .HasDefaultValueSql("((0))");

                entity.Property(e => e.PvdrWMsg)
                    .HasColumnName("pvdr_w_msg")
                    .HasColumnType("decimal(18, 4)")
                    .HasDefaultValueSql("((0))");

                entity.Property(e => e.PvdrlsWMsg)
                    .HasColumnName("pvdrls_w_msg")
                    .HasColumnType("decimal(18, 4)")
                    .HasDefaultValueSql("((0))");

                entity.Property(e => e.PvdsWMsg)
                    .HasColumnName("pvds_w_msg")
                    .HasColumnType("decimal(18, 4)")
                    .HasDefaultValueSql("((0))");

                entity.Property(e => e.PvdxsWMsg)
                    .HasColumnName("pvdxs_w_msg")
                    .HasColumnType("decimal(18, 4)")
                    .HasDefaultValueSql("((0))");

                entity.Property(e => e.Qairmassflow)
                    .HasColumnName("qairmassflow")
                    .HasColumnType("decimal(18, 4)")
                    .HasDefaultValueSql("((0))");

                entity.Property(e => e.Raircharge)
                    .HasColumnName("raircharge")
                    .HasColumnType("decimal(18, 4)")
                    .HasDefaultValueSql("((0))");

                entity.Property(e => e.Rauxthrottlepos)
                    .HasColumnName("rauxthrottlepos")
                    .HasColumnType("decimal(18, 4)")
                    .HasDefaultValueSql("((0))");

                entity.Property(e => e.Rboostactuator)
                    .HasColumnName("rboostactuator")
                    .HasColumnType("decimal(18, 4)")
                    .HasDefaultValueSql("((0))");

                entity.Property(e => e.Regrvalvepos)
                    .HasColumnName("regrvalvepos")
                    .HasColumnType("decimal(18, 4)")
                    .HasDefaultValueSql("((0))");

                entity.Property(e => e.Regrvalvesetpoint)
                    .HasColumnName("regrvalvesetpoint")
                    .HasColumnType("decimal(18, 4)")
                    .HasDefaultValueSql("((0))");

                entity.Property(e => e.RelHumidityTemp)
                    .HasColumnName("rel_humidity_temp")
                    .HasColumnType("decimal(18, 4)")
                    .HasDefaultValueSql("((0))");

                entity.Property(e => e.RelativeHumidity)
                    .HasColumnName("relative_humidity")
                    .HasColumnType("decimal(18, 4)")
                    .HasDefaultValueSql("((0))");

                entity.Property(e => e.ReqFuelInTempkma)
                    .HasColumnName("req_fuel_in_tempkma")
                    .HasColumnType("decimal(18, 4)")
                    .HasDefaultValueSql("((0))");

                entity.Property(e => e.ReqFuelOutTempkma)
                    .HasColumnName("req_fuel_out_tempkma")
                    .HasColumnType("decimal(18, 4)")
                    .HasDefaultValueSql("((0))");

                entity.Property(e => e.ReqInletCirc)
                    .HasColumnName("req_inlet_circ")
                    .HasColumnType("decimal(18, 4)")
                    .HasDefaultValueSql("((0))");

                entity.Property(e => e.ReqInletTemp)
                    .HasColumnName("req_inlet_temp")
                    .HasColumnType("decimal(18, 4)")
                    .HasDefaultValueSql("((0))");

                entity.Property(e => e.ReqMeasureTime)
                    .HasColumnName("req_measure_time")
                    .HasColumnType("decimal(18, 4)")
                    .HasDefaultValueSql("((0))");

                entity.Property(e => e.ReqMeasureTimeDup1)
                    .HasColumnName("req_measure_time_dup1")
                    .HasColumnType("decimal(18, 4)")
                    .HasDefaultValueSql("((0))");

                entity.Property(e => e.ReqOutletCirc)
                    .HasColumnName("req_outlet_circ")
                    .HasColumnType("decimal(18, 4)")
                    .HasDefaultValueSql("((0))");

                entity.Property(e => e.ReqOutletTemp)
                    .HasColumnName("req_outlet_temp")
                    .HasColumnType("decimal(18, 4)")
                    .HasDefaultValueSql("((0))");

                entity.Property(e => e.RirWMsg)
                    .HasColumnName("rir_w_msg")
                    .HasColumnType("decimal(18, 4)")
                    .HasDefaultValueSql("((0))");

                entity.Property(e => e.RkaWMsg)
                    .HasColumnName("rka_w_msg")
                    .HasColumnType("decimal(18, 4)")
                    .HasDefaultValueSql("((0))");

                entity.Property(e => e.RlWMsg)
                    .HasColumnName("rl_w_msg")
                    .HasColumnType("decimal(18, 4)")
                    .HasDefaultValueSql("((0))");

                entity.Property(e => e.RlfgdsWMsg)
                    .HasColumnName("rlfgds_w_msg")
                    .HasColumnType("decimal(18, 4)")
                    .HasDefaultValueSql("((0))");

                entity.Property(e => e.RlfglmWMsg)
                    .HasColumnName("rlfglm_w_msg")
                    .HasColumnType("decimal(18, 4)")
                    .HasDefaultValueSql("((0))");

                entity.Property(e => e.RlmdsWMsg)
                    .HasColumnName("rlmds_w_msg")
                    .HasColumnType("decimal(18, 4)")
                    .HasDefaultValueSql("((0))");

                entity.Property(e => e.RlmxsWMsg)
                    .HasColumnName("rlmxs_w_msg")
                    .HasColumnType("decimal(18, 4)")
                    .HasDefaultValueSql("((0))");

                entity.Property(e => e.RlsolWMsg)
                    .HasColumnName("rlsol_w_msg")
                    .HasColumnType("decimal(18, 4)")
                    .HasDefaultValueSql("((0))");

                entity.Property(e => e.Rpedal)
                    .HasColumnName("rpedal")
                    .HasColumnType("decimal(18, 4)")
                    .HasDefaultValueSql("((0))");

                entity.Property(e => e.Rwastegate)
                    .HasColumnName("rwastegate")
                    .HasColumnType("decimal(18, 4)")
                    .HasDefaultValueSql("((0))");

                entity.Property(e => e.Rwastegatesp)
                    .HasColumnName("rwastegatesp")
                    .HasColumnType("decimal(18, 4)")
                    .HasDefaultValueSql("((0))");

                entity.Property(e => e.Specialfaultstatus)
                    .HasColumnName("specialfaultstatus")
                    .HasColumnType("decimal(18, 4)")
                    .HasDefaultValueSql("((0))");

                entity.Property(e => e.SpecialfaultstatusDup1)
                    .HasColumnName("specialfaultstatus_dup1")
                    .HasColumnType("decimal(18, 4)")
                    .HasDefaultValueSql("((0))");

                entity.Property(e => e.SrcFileHash)
                    .HasColumnName("srcFileHash")
                    .HasMaxLength(50);

                entity.Property(e => e.StablefuelflowDtvch)
                    .HasColumnName("stablefuelflow_dtvch")
                    .HasColumnType("decimal(18, 4)")
                    .HasDefaultValueSql("((0))");

                entity.Property(e => e.Stage)
                    .HasColumnName("stage")
                    .HasColumnType("decimal(18, 4)")
                    .HasDefaultValueSql("((0))");

                entity.Property(e => e.Stepno)
                    .HasColumnName("stepno")
                    .HasColumnType("decimal(18, 4)")
                    .HasDefaultValueSql("((0))");

                entity.Property(e => e.Tans)
                    .HasColumnName("tans")
                    .HasColumnType("decimal(18, 4)")
                    .HasDefaultValueSql("((0))");

                entity.Property(e => e.Testno)
                    .HasColumnName("testno")
                    .HasColumnType("decimal(18, 4)")
                    .HasDefaultValueSql("((0))");

                entity.Property(e => e.Texhgas)
                    .HasColumnName("texhgas")
                    .HasColumnType("decimal(18, 4)")
                    .HasDefaultValueSql("((0))");

                entity.Property(e => e.ThrotActPosition)
                    .HasColumnName("throt_act_position")
                    .HasColumnType("decimal(18, 4)")
                    .HasDefaultValueSql("((0))");

                entity.Property(e => e.ThrotAirinpress)
                    .HasColumnName("throt_airinpress")
                    .HasColumnType("decimal(18, 4)")
                    .HasDefaultValueSql("((0))");

                entity.Property(e => e.ThrotSpeeddemand)
                    .HasColumnName("throt_speeddemand")
                    .HasColumnType("decimal(18, 4)")
                    .HasDefaultValueSql("((0))");

                entity.Property(e => e.ThrotTorquedemand)
                    .HasColumnName("throt_torquedemand")
                    .HasColumnType("decimal(18, 4)")
                    .HasDefaultValueSql("((0))");

                entity.Property(e => e.ThrottlePosition)
                    .HasColumnName("throttle_position")
                    .HasColumnType("decimal(18, 4)")
                    .HasDefaultValueSql("((0))");

                entity.Property(e => e.ThrvlvRatactposnb1)
                    .HasColumnName("thrvlv_ratactposnb1")
                    .HasColumnType("decimal(18, 4)")
                    .HasDefaultValueSql("((0))");

                entity.Property(e => e.Ti1aLMsg0)
                    .HasColumnName("ti1a_l_msg_0")
                    .HasColumnType("decimal(18, 4)")
                    .HasDefaultValueSql("((0))");

                entity.Property(e => e.Ti1aLMsg1)
                    .HasColumnName("ti1a_l_msg_1")
                    .HasColumnType("decimal(18, 4)")
                    .HasDefaultValueSql("((0))");

                entity.Property(e => e.Ti1aLMsg2)
                    .HasColumnName("ti1a_l_msg_2")
                    .HasColumnType("decimal(18, 4)")
                    .HasDefaultValueSql("((0))");

                entity.Property(e => e.Ti1aLMsg3)
                    .HasColumnName("ti1a_l_msg_3")
                    .HasColumnType("decimal(18, 4)")
                    .HasDefaultValueSql("((0))");

                entity.Property(e => e.Ti1aLMsg4)
                    .HasColumnName("ti1a_l_msg_4")
                    .HasColumnType("decimal(18, 4)")
                    .HasDefaultValueSql("((0))");

                entity.Property(e => e.Ti1aLMsg5)
                    .HasColumnName("ti1a_l_msg_5")
                    .HasColumnType("decimal(18, 4)")
                    .HasDefaultValueSql("((0))");

                entity.Property(e => e.Time).HasColumnType("smalldatetime");

                entity.Property(e => e.TimeIntoSequence)
                    .HasColumnName("time_into_sequence")
                    .HasMaxLength(50)
                    .IsUnicode(false)
                    .HasDefaultValueSql("((0))");

                entity.Property(e => e.TorqueObsFast)
                    .HasColumnName("torque__obs__fast_")
                    .HasColumnType("decimal(18, 4)")
                    .HasDefaultValueSql("((0))");

                entity.Property(e => e.TorqueObsFastDup1)
                    .HasColumnName("torque__obs__fast__dup1")
                    .HasColumnType("decimal(18, 4)")
                    .HasDefaultValueSql("((0))");

                entity.Property(e => e.TpmshfmWMsg)
                    .HasColumnName("tpmshfm_w_msg")
                    .HasColumnType("decimal(18, 4)")
                    .HasDefaultValueSql("((0))");

                entity.Property(e => e.TrbchRact)
                    .HasColumnName("trbch_ract")
                    .HasColumnType("decimal(18, 4)")
                    .HasDefaultValueSql("((0))");

                entity.Property(e => e.TrbchRatactposnb1)
                    .HasColumnName("trbch_ratactposnb1")
                    .HasColumnType("decimal(18, 4)")
                    .HasDefaultValueSql("((0))");

                entity.Property(e => e.TstatCltintemp)
                    .HasColumnName("tstat_cltintemp")
                    .HasColumnType("decimal(18, 4)")
                    .HasDefaultValueSql("((0))");

                entity.Property(e => e.TstatCltouttemp)
                    .HasColumnName("tstat_cltouttemp")
                    .HasColumnType("decimal(18, 4)")
                    .HasDefaultValueSql("((0))");

                entity.Property(e => e.TurbCltflow)
                    .HasColumnName("turb_cltflow")
                    .HasColumnType("decimal(18, 4)")
                    .HasDefaultValueSql("((0))");

                entity.Property(e => e.TurbCltinpress)
                    .HasColumnName("turb_cltinpress")
                    .HasColumnType("decimal(18, 4)")
                    .HasDefaultValueSql("((0))");

                entity.Property(e => e.TurbCltinpressDup1)
                    .HasColumnName("turb_cltinpress_dup1")
                    .HasColumnType("decimal(18, 4)")
                    .HasDefaultValueSql("((0))");

                entity.Property(e => e.TurbCltinpressg)
                    .HasColumnName("turb_cltinpressg")
                    .HasColumnType("decimal(18, 4)")
                    .HasDefaultValueSql("((0))");

                entity.Property(e => e.TurbCltintemp)
                    .HasColumnName("turb_cltintemp")
                    .HasColumnType("decimal(18, 4)")
                    .HasDefaultValueSql("((0))");

                entity.Property(e => e.TurbCltoutpress)
                    .HasColumnName("turb_cltoutpress")
                    .HasColumnType("decimal(18, 4)")
                    .HasDefaultValueSql("((0))");

                entity.Property(e => e.TurbCltoutpressg)
                    .HasColumnName("turb_cltoutpressg")
                    .HasColumnType("decimal(18, 4)")
                    .HasDefaultValueSql("((0))");

                entity.Property(e => e.TurbCltouttemp)
                    .HasColumnName("turb_cltouttemp")
                    .HasColumnType("decimal(18, 4)")
                    .HasDefaultValueSql("((0))");

                entity.Property(e => e.TurbCltouttempDup1)
                    .HasColumnName("turb_cltouttemp_dup1")
                    .HasColumnType("decimal(18, 4)")
                    .HasDefaultValueSql("((0))");

                entity.Property(e => e.TurbGasinpress)
                    .HasColumnName("turb_gasinpress")
                    .HasColumnType("decimal(18, 4)")
                    .HasDefaultValueSql("((0))");

                entity.Property(e => e.TurbGasinpressDup1)
                    .HasColumnName("turb_gasinpress_dup1")
                    .HasColumnType("decimal(18, 4)")
                    .HasDefaultValueSql("((0))");

                entity.Property(e => e.TurbGasintemp)
                    .HasColumnName("turb_gasintemp")
                    .HasColumnType("decimal(18, 4)")
                    .HasDefaultValueSql("((0))");

                entity.Property(e => e.TurbGasintempDup1)
                    .HasColumnName("turb_gasintemp_dup1")
                    .HasColumnType("decimal(18, 4)")
                    .HasDefaultValueSql("((0))");

                entity.Property(e => e.TurbGasoutpress)
                    .HasColumnName("turb_gasoutpress")
                    .HasColumnType("decimal(18, 4)")
                    .HasDefaultValueSql("((0))");

                entity.Property(e => e.TurbGasoutpressg)
                    .HasColumnName("turb_gasoutpressg")
                    .HasColumnType("decimal(18, 4)")
                    .HasDefaultValueSql("((0))");

                entity.Property(e => e.TurbGasouttemp)
                    .HasColumnName("turb_gasouttemp")
                    .HasColumnType("decimal(18, 4)")
                    .HasDefaultValueSql("((0))");

                entity.Property(e => e.TurbGasouttempLh)
                    .HasColumnName("turb_gasouttemp_lh")
                    .HasColumnType("decimal(18, 4)")
                    .HasDefaultValueSql("((0))");

                entity.Property(e => e.TurbGasouttempRh)
                    .HasColumnName("turb_gasouttemp_rh")
                    .HasColumnType("decimal(18, 4)")
                    .HasDefaultValueSql("((0))");

                entity.Property(e => e.TurbOilinpress)
                    .HasColumnName("turb_oilinpress")
                    .HasColumnType("decimal(18, 4)")
                    .HasDefaultValueSql("((0))");

                entity.Property(e => e.TurbOilintemp)
                    .HasColumnName("turb_oilintemp")
                    .HasColumnType("decimal(18, 4)")
                    .HasDefaultValueSql("((0))");

                entity.Property(e => e.TurbOilintempDup1)
                    .HasColumnName("turb_oilintemp_dup1")
                    .HasColumnType("decimal(18, 4)")
                    .HasDefaultValueSql("((0))");

                entity.Property(e => e.TurbOilouttemp)
                    .HasColumnName("turb_oilouttemp")
                    .HasColumnType("decimal(18, 4)")
                    .HasDefaultValueSql("((0))");

                entity.Property(e => e.TurbSpeed)
                    .HasColumnName("turb_speed")
                    .HasColumnType("decimal(18, 4)")
                    .HasDefaultValueSql("((0))");

                entity.Property(e => e.TurbSpeedDup1)
                    .HasColumnName("turb_speed_dup1")
                    .HasColumnType("decimal(18, 4)")
                    .HasDefaultValueSql("((0))");

                entity.Property(e => e.TurbSpeedDup2)
                    .HasColumnName("turb_speed_dup2")
                    .HasColumnType("decimal(18, 4)")
                    .HasDefaultValueSql("((0))");

                entity.Property(e => e.TurbhpCltflow)
                    .HasColumnName("turbhp_cltflow")
                    .HasColumnType("decimal(18, 4)")
                    .HasDefaultValueSql("((0))");

                entity.Property(e => e.TurbhpCltinpress)
                    .HasColumnName("turbhp_cltinpress")
                    .HasColumnType("decimal(18, 4)")
                    .HasDefaultValueSql("((0))");

                entity.Property(e => e.TurbhpCltintemp)
                    .HasColumnName("turbhp_cltintemp")
                    .HasColumnType("decimal(18, 4)")
                    .HasDefaultValueSql("((0))");

                entity.Property(e => e.TurbhpCltoutpress)
                    .HasColumnName("turbhp_cltoutpress")
                    .HasColumnType("decimal(18, 4)")
                    .HasDefaultValueSql("((0))");

                entity.Property(e => e.TurbhpCltouttemp)
                    .HasColumnName("turbhp_cltouttemp")
                    .HasColumnType("decimal(18, 4)")
                    .HasDefaultValueSql("((0))");

                entity.Property(e => e.TurbhpOilinpress)
                    .HasColumnName("turbhp_oilinpress")
                    .HasColumnType("decimal(18, 4)")
                    .HasDefaultValueSql("((0))");

                entity.Property(e => e.Turbscroll1Gasinpress)
                    .HasColumnName("turbscroll1_gasinpress")
                    .HasColumnType("decimal(18, 4)")
                    .HasDefaultValueSql("((0))");

                entity.Property(e => e.Turbscroll1Gasinpressg)
                    .HasColumnName("turbscroll1_gasinpressg")
                    .HasColumnType("decimal(18, 4)")
                    .HasDefaultValueSql("((0))");

                entity.Property(e => e.Turbscroll1Gasintemp)
                    .HasColumnName("turbscroll1_gasintemp")
                    .HasColumnType("decimal(18, 4)")
                    .HasDefaultValueSql("((0))");

                entity.Property(e => e.Turbscroll1GasintempDup1)
                    .HasColumnName("turbscroll1_gasintemp_dup1")
                    .HasColumnType("decimal(18, 4)")
                    .HasDefaultValueSql("((0))");

                entity.Property(e => e.Turbscroll2Gasinpress)
                    .HasColumnName("turbscroll2_gasinpress")
                    .HasColumnType("decimal(18, 4)")
                    .HasDefaultValueSql("((0))");

                entity.Property(e => e.Turbscroll2Gasinpressg)
                    .HasColumnName("turbscroll2_gasinpressg")
                    .HasColumnType("decimal(18, 4)")
                    .HasDefaultValueSql("((0))");

                entity.Property(e => e.Turbscroll2Gasintemp)
                    .HasColumnName("turbscroll2_gasintemp")
                    .HasColumnType("decimal(18, 4)")
                    .HasDefaultValueSql("((0))");

                entity.Property(e => e.Turbscroll2GasintempDup1)
                    .HasColumnName("turbscroll2_gasintemp_dup1")
                    .HasColumnType("decimal(18, 4)")
                    .HasDefaultValueSql("((0))");

                entity.Property(e => e.TurbscrollftGasinpress)
                    .HasColumnName("turbscrollft_gasinpress")
                    .HasColumnType("decimal(18, 4)")
                    .HasDefaultValueSql("((0))");

                entity.Property(e => e.TurbscrollftGasinpressDup1)
                    .HasColumnName("turbscrollft_gasinpress_dup1")
                    .HasColumnType("decimal(18, 4)")
                    .HasDefaultValueSql("((0))");

                entity.Property(e => e.TurbscrollftGasinpressLh)
                    .HasColumnName("turbscrollft_gasinpress_lh")
                    .HasColumnType("decimal(18, 4)")
                    .HasDefaultValueSql("((0))");

                entity.Property(e => e.TurbscrollftGasinpressRh)
                    .HasColumnName("turbscrollft_gasinpress_rh")
                    .HasColumnType("decimal(18, 4)")
                    .HasDefaultValueSql("((0))");

                entity.Property(e => e.TurbscrollftGasintemp)
                    .HasColumnName("turbscrollft_gasintemp")
                    .HasColumnType("decimal(18, 4)")
                    .HasDefaultValueSql("((0))");

                entity.Property(e => e.TurbscrollftGasintempDup1)
                    .HasColumnName("turbscrollft_gasintemp_dup1")
                    .HasColumnType("decimal(18, 4)")
                    .HasDefaultValueSql("((0))");

                entity.Property(e => e.TurbscrollftGasintempDup2)
                    .HasColumnName("turbscrollft_gasintemp_dup2")
                    .HasColumnType("decimal(18, 4)")
                    .HasDefaultValueSql("((0))");

                entity.Property(e => e.TurbscrollftGasintempLh)
                    .HasColumnName("turbscrollft_gasintemp_lh")
                    .HasColumnType("decimal(18, 4)")
                    .HasDefaultValueSql("((0))");

                entity.Property(e => e.TurbscrollftGasintempLhDup1)
                    .HasColumnName("turbscrollft_gasintemp_lh_dup1")
                    .HasColumnType("decimal(18, 4)")
                    .HasDefaultValueSql("((0))");

                entity.Property(e => e.TurbscrollftGasintempRh)
                    .HasColumnName("turbscrollft_gasintemp_rh")
                    .HasColumnType("decimal(18, 4)")
                    .HasDefaultValueSql("((0))");

                entity.Property(e => e.TurbscrollftGasintempRhDup1)
                    .HasColumnName("turbscrollft_gasintemp_rh_dup1")
                    .HasColumnType("decimal(18, 4)")
                    .HasDefaultValueSql("((0))");

                entity.Property(e => e.TurbscrollrrGasinpress)
                    .HasColumnName("turbscrollrr_gasinpress")
                    .HasColumnType("decimal(18, 4)")
                    .HasDefaultValueSql("((0))");

                entity.Property(e => e.TurbscrollrrGasinpressDup1)
                    .HasColumnName("turbscrollrr_gasinpress_dup1")
                    .HasColumnType("decimal(18, 4)")
                    .HasDefaultValueSql("((0))");

                entity.Property(e => e.TurbscrollrrGasinpressLh)
                    .HasColumnName("turbscrollrr_gasinpress_lh")
                    .HasColumnType("decimal(18, 4)")
                    .HasDefaultValueSql("((0))");

                entity.Property(e => e.TurbscrollrrGasinpressRh)
                    .HasColumnName("turbscrollrr_gasinpress_rh")
                    .HasColumnType("decimal(18, 4)")
                    .HasDefaultValueSql("((0))");

                entity.Property(e => e.TurbscrollrrGasintemp)
                    .HasColumnName("turbscrollrr_gasintemp")
                    .HasColumnType("decimal(18, 4)")
                    .HasDefaultValueSql("((0))");

                entity.Property(e => e.TurbscrollrrGasintempDup1)
                    .HasColumnName("turbscrollrr_gasintemp_dup1")
                    .HasColumnType("decimal(18, 4)")
                    .HasDefaultValueSql("((0))");

                entity.Property(e => e.TurbscrollrrGasintempDup2)
                    .HasColumnName("turbscrollrr_gasintemp_dup2")
                    .HasColumnType("decimal(18, 4)")
                    .HasDefaultValueSql("((0))");

                entity.Property(e => e.TurbscrollrrGasintempLh)
                    .HasColumnName("turbscrollrr_gasintemp_lh")
                    .HasColumnType("decimal(18, 4)")
                    .HasDefaultValueSql("((0))");

                entity.Property(e => e.TurbscrollrrGasintempLhDup1)
                    .HasColumnName("turbscrollrr_gasintemp_lh_dup1")
                    .HasColumnType("decimal(18, 4)")
                    .HasDefaultValueSql("((0))");

                entity.Property(e => e.TurbscrollrrGasintempRh)
                    .HasColumnName("turbscrollrr_gasintemp_rh")
                    .HasColumnType("decimal(18, 4)")
                    .HasDefaultValueSql("((0))");

                entity.Property(e => e.TurbscrollrrGasintempRhDup1)
                    .HasColumnName("turbscrollrr_gasintemp_rh_dup1")
                    .HasColumnType("decimal(18, 4)")
                    .HasDefaultValueSql("((0))");

                entity.Property(e => e.TvdTemp)
                    .HasColumnName("tvd_temp")
                    .HasColumnType("decimal(18, 4)")
                    .HasDefaultValueSql("((0))");

                entity.Property(e => e.TvdTempDup1)
                    .HasColumnName("tvd_temp_dup1")
                    .HasColumnType("decimal(18, 4)")
                    .HasDefaultValueSql("((0))");

                entity.Property(e => e.Type)
                    .HasColumnName("type")
                    .HasMaxLength(50)
                    .IsUnicode(false)
                    .HasDefaultValueSql("((0))");

                entity.Property(e => e.UegoRatheatrpsctrls1b1)
                    .HasColumnName("uego_ratheatrpsctrls1b1")
                    .HasColumnType("decimal(18, 4)")
                    .HasDefaultValueSql("((0))");

                entity.Property(e => e.UegoRlams1b1)
                    .HasColumnName("uego_rlams1b1")
                    .HasColumnType("decimal(18, 4)")
                    .HasDefaultValueSql("((0))");

                entity.Property(e => e.UegoTcers1b1)
                    .HasColumnName("uego_tcers1b1")
                    .HasColumnType("decimal(18, 4)")
                    .HasDefaultValueSql("((0))");

                entity.Property(e => e.UegoUhtrctleffs1b1)
                    .HasColumnName("uego_uhtrctleffs1b1")
                    .HasColumnType("decimal(18, 4)")
                    .HasDefaultValueSql("((0))");

                entity.Property(e => e.VapourPress)
                    .HasColumnName("vapour_press")
                    .HasColumnType("decimal(18, 4)")
                    .HasDefaultValueSql("((0))");

                entity.Property(e => e.VctexhOilinpress)
                    .HasColumnName("vctexh_oilinpress")
                    .HasColumnType("decimal(18, 4)")
                    .HasDefaultValueSql("((0))");

                entity.Property(e => e.VctinlOilinpress)
                    .HasColumnName("vctinl_oilinpress")
                    .HasColumnType("decimal(18, 4)")
                    .HasDefaultValueSql("((0))");

                entity.Property(e => e.VoithshaftfrTemp)
                    .HasColumnName("voithshaftfr_temp")
                    .HasColumnType("decimal(18, 4)")
                    .HasDefaultValueSql("((0))");

                entity.Property(e => e.VpsrsvdsWMsg)
                    .HasColumnName("vpsrsvds_w_msg")
                    .HasColumnType("decimal(18, 4)")
                    .HasDefaultValueSql("((0))");

                entity.Property(e => e.VpsrvdkWMsg)
                    .HasColumnName("vpsrvdk_w_msg")
                    .HasColumnType("decimal(18, 4)")
                    .HasDefaultValueSql("((0))");

                entity.Property(e => e.WdkbaWMsg)
                    .HasColumnName("wdkba_w_msg")
                    .HasColumnType("decimal(18, 4)")
                    .HasDefaultValueSql("((0))");

                entity.Property(e => e.Wesot1aWMsg0)
                    .HasColumnName("wesot1a_w_msg_0")
                    .HasColumnType("decimal(18, 4)")
                    .HasDefaultValueSql("((0))");

                entity.Property(e => e.Wesot2aWMsg0)
                    .HasColumnName("wesot2a_w_msg_0")
                    .HasColumnType("decimal(18, 4)")
                    .HasDefaultValueSql("((0))");

                entity.Property(e => e.Zinjection)
                    .HasColumnName("zinjection")
                    .HasColumnType("decimal(18, 4)")
                    .HasDefaultValueSql("((0))");

                entity.Property(e => e.Zinjectionl1)
                    .HasColumnName("zinjectionl1")
                    .HasColumnType("decimal(18, 4)")
                    .HasDefaultValueSql("((0))");

                entity.Property(e => e.Zinjout1)
                    .HasColumnName("zinjout1")
                    .HasColumnType("decimal(18, 4)")
                    .HasDefaultValueSql("((0))");

                entity.Property(e => e.Zinjout2)
                    .HasColumnName("zinjout2")
                    .HasColumnType("decimal(18, 4)")
                    .HasDefaultValueSql("((0))");

                entity.Property(e => e.Zinjout3)
                    .HasColumnName("zinjout3")
                    .HasColumnType("decimal(18, 4)")
                    .HasDefaultValueSql("((0))");

                entity.Property(e => e.ZlamkoMsg)
                    .HasColumnName("zlamko_msg")
                    .HasColumnType("decimal(18, 4)")
                    .HasDefaultValueSql("((0))");

                entity.Property(e => e.ZwoutzylWMsg0)
                    .HasColumnName("zwoutzyl_w_msg_0")
                    .HasColumnType("decimal(18, 4)")
                    .HasDefaultValueSql("((0))");

                entity.Property(e => e.ZwoutzylWMsg1)
                    .HasColumnName("zwoutzyl_w_msg_1")
                    .HasColumnType("decimal(18, 4)")
                    .HasDefaultValueSql("((0))");

                entity.Property(e => e.ZwoutzylWMsg2)
                    .HasColumnName("zwoutzyl_w_msg_2")
                    .HasColumnType("decimal(18, 4)")
                    .HasDefaultValueSql("((0))");

                entity.Property(e => e.ZwoutzylWMsg3)
                    .HasColumnName("zwoutzyl_w_msg_3")
                    .HasColumnType("decimal(18, 4)")
                    .HasDefaultValueSql("((0))");

                entity.Property(e => e.ZwoutzylWMsg4)
                    .HasColumnName("zwoutzyl_w_msg_4")
                    .HasColumnType("decimal(18, 4)")
                    .HasDefaultValueSql("((0))");

                entity.Property(e => e.ZwoutzylWMsg5)
                    .HasColumnName("zwoutzyl_w_msg_5")
                    .HasColumnType("decimal(18, 4)")
                    .HasDefaultValueSql("((0))");
            });

            modelBuilder.Entity<AveDataTemplate>(entity =>
            {
                entity.HasKey(e => e.LocationTypeId);

                entity.ToTable("aveDataTemplate");

                entity.Property(e => e.LocationTypeId)
                    .HasColumnName("locationTypeID")
                    .ValueGeneratedNever();

                entity.Property(e => e.AveDataId).HasColumnName("aveDataId");

                entity.Property(e => e.SrcFileHash)
                    .HasColumnName("srcFileHash")
                    .HasMaxLength(50);

                entity.Property(e => e.Time).HasColumnType("smalldatetime");
            });

            modelBuilder.Entity<BoostingType>(entity =>
            {
                entity.ToTable("boostingType");

                entity.Property(e => e.BoostingTypeId).HasColumnName("boostingTypeId");

                entity.Property(e => e.BoostingType1)
                    .IsRequired()
                    .HasColumnName("boostingType")
                    .HasMaxLength(50)
                    .IsUnicode(false);
            });

            modelBuilder.Entity<Cam>(entity =>
            {
                entity.ToTable("cam");

                entity.Property(e => e.CamId).HasColumnName("camId");

                entity.Property(e => e.CamAdded)
                    .HasColumnName("camAdded")
                    .HasColumnType("smalldatetime")
                    .HasDefaultValueSql("(getdate())");

                entity.Property(e => e.CamSn)
                    .HasColumnName("camSn")
                    .HasMaxLength(50)
                    .IsUnicode(false);

                entity.Property(e => e.CamTypeId).HasColumnName("camTypeId");

                entity.HasOne(d => d.CamType)
                    .WithMany(p => p.Cam)
                    .HasForeignKey(d => d.CamTypeId)
                    .OnDelete(DeleteBehavior.ClientSetNull)
                    .HasConstraintName("FK_cam_camType");
            });

            modelBuilder.Entity<CamConfig>(entity =>
            {
                entity.ToTable("camConfig");

                entity.Property(e => e.CamConfigId).HasColumnName("camConfigId");

                entity.Property(e => e.CamConfigUpdated)
                    .HasColumnName("camConfigUpdated")
                    .HasColumnType("smalldatetime")
                    .HasDefaultValueSql("(getdate())");

                entity.Property(e => e.CamId1).HasColumnName("camId1");

                entity.Property(e => e.CamId2).HasColumnName("camId2");

                entity.Property(e => e.CamId3).HasColumnName("camId3");

                entity.Property(e => e.CamId4).HasColumnName("camId4");

                entity.Property(e => e.CamLoc1)
                    .IsRequired()
                    .HasColumnName("camLoc1")
                    .HasMaxLength(50)
                    .IsUnicode(false);

                entity.Property(e => e.CamLoc2)
                    .HasColumnName("camLoc2")
                    .HasMaxLength(50)
                    .IsUnicode(false);

                entity.Property(e => e.CamLoc3)
                    .HasColumnName("camLoc3")
                    .HasMaxLength(50)
                    .IsUnicode(false);

                entity.Property(e => e.CamLoc4)
                    .HasColumnName("camLoc4")
                    .HasMaxLength(50)
                    .IsUnicode(false);

                entity.Property(e => e.EngId).HasColumnName("engId");

                entity.Property(e => e.Mop1)
                    .HasColumnName("mop1")
                    .HasColumnType("decimal(4, 1)");

                entity.Property(e => e.Mop2)
                    .HasColumnName("mop2")
                    .HasColumnType("decimal(4, 1)");

                entity.Property(e => e.Mop3)
                    .HasColumnName("mop3")
                    .HasColumnType("decimal(4, 1)");

                entity.Property(e => e.Mop4)
                    .HasColumnName("mop4")
                    .HasColumnType("decimal(4, 1)");

                entity.HasOne(d => d.CamId1Navigation)
                    .WithMany(p => p.CamConfigCamId1Navigation)
                    .HasForeignKey(d => d.CamId1)
                    .OnDelete(DeleteBehavior.ClientSetNull)
                    .HasConstraintName("FK_camConfig_cam");

                entity.HasOne(d => d.CamId2Navigation)
                    .WithMany(p => p.CamConfigCamId2Navigation)
                    .HasForeignKey(d => d.CamId2)
                    .HasConstraintName("FK_camConfig_cam1");

                entity.HasOne(d => d.CamId3Navigation)
                    .WithMany(p => p.CamConfigCamId3Navigation)
                    .HasForeignKey(d => d.CamId3)
                    .HasConstraintName("FK_camConfig_cam2");

                entity.HasOne(d => d.CamId4Navigation)
                    .WithMany(p => p.CamConfigCamId4Navigation)
                    .HasForeignKey(d => d.CamId4)
                    .HasConstraintName("FK_camConfig_cam3");

                entity.HasOne(d => d.Eng)
                    .WithMany(p => p.CamConfig)
                    .HasForeignKey(d => d.EngId)
                    .OnDelete(DeleteBehavior.ClientSetNull)
                    .HasConstraintName("FK_camConfig_eng");
            });

            modelBuilder.Entity<CamType>(entity =>
            {
                entity.ToTable("camType");

                entity.Property(e => e.CamTypeId).HasColumnName("camTypeId");

                entity.Property(e => e.CamDuration)
                    .HasColumnName("camDuration")
                    .HasColumnType("decimal(5, 1)");

                entity.Property(e => e.CamMaxLift)
                    .HasColumnName("camMaxLift")
                    .HasColumnType("decimal(4, 2)");

                entity.Property(e => e.CamPartNo)
                    .IsRequired()
                    .HasColumnName("camPartNo")
                    .HasMaxLength(50)
                    .IsUnicode(false);

                entity.Property(e => e.CamProfile).HasColumnName("camProfile");

                entity.Property(e => e.CamProfileName)
                    .HasColumnName("camProfileName")
                    .IsUnicode(false);

                entity.Property(e => e.CamType1)
                    .IsRequired()
                    .HasColumnName("camType")
                    .HasMaxLength(20)
                    .IsUnicode(false);

                entity.Property(e => e.CamTypeDesc)
                    .HasColumnName("camTypeDesc")
                    .HasMaxLength(50)
                    .IsUnicode(false);
            });

            modelBuilder.Entity<Coolant>(entity =>
            {
                entity.ToTable("coolant");

                entity.Property(e => e.CoolantId).HasColumnName("coolantId");

                entity.Property(e => e.CoolantAdded)
                    .HasColumnName("coolantAdded")
                    .HasColumnType("smalldatetime")
                    .HasDefaultValueSql("(getdate())");

                entity.Property(e => e.CoolantQuantity)
                    .HasColumnName("coolantQuantity")
                    .HasColumnType("decimal(6, 2)");

                entity.Property(e => e.CoolantTypeId).HasColumnName("coolantTypeId");

                entity.Property(e => e.EngId).HasColumnName("engId");

                entity.HasOne(d => d.CoolantType)
                    .WithMany(p => p.Coolant)
                    .HasForeignKey(d => d.CoolantTypeId)
                    .OnDelete(DeleteBehavior.ClientSetNull)
                    .HasConstraintName("FK_coolant_coolantType");

                entity.HasOne(d => d.Eng)
                    .WithMany(p => p.Coolant)
                    .HasForeignKey(d => d.EngId)
                    .OnDelete(DeleteBehavior.ClientSetNull)
                    .HasConstraintName("FK_coolant_eng");
            });

            modelBuilder.Entity<CoolantType>(entity =>
            {
                entity.ToTable("coolantType");

                entity.Property(e => e.CoolantTypeId).HasColumnName("coolantTypeId");

                entity.Property(e => e.CoolantRatio)
                    .IsRequired()
                    .HasColumnName("coolantRatio")
                    .HasMaxLength(50)
                    .IsUnicode(false);

                entity.Property(e => e.CoolantType1)
                    .IsRequired()
                    .HasColumnName("coolantType")
                    .HasMaxLength(50)
                    .IsUnicode(false);

                entity.Property(e => e.ProductCode)
                    .IsRequired()
                    .HasColumnName("productCode")
                    .HasMaxLength(50)
                    .IsUnicode(false);
            });

            modelBuilder.Entity<Dyno>(entity =>
            {
                entity.ToTable("dyno");

                entity.Property(e => e.DynoId).HasColumnName("dynoId");

                entity.Property(e => e.DynoTypeId).HasColumnName("dynoTypeId");

                entity.Property(e => e.DynoUpdated)
                    .HasColumnName("dynoUpdated")
                    .HasColumnType("smalldatetime")
                    .HasDefaultValueSql("(getdate())");

                entity.Property(e => e.LocationTypeId).HasColumnName("locationTypeId");

                entity.HasOne(d => d.DynoType)
                    .WithMany(p => p.Dyno)
                    .HasForeignKey(d => d.DynoTypeId)
                    .OnDelete(DeleteBehavior.ClientSetNull)
                    .HasConstraintName("FK_dyno_dynoTypeId");

                entity.HasOne(d => d.LocationType)
                    .WithMany(p => p.Dyno)
                    .HasForeignKey(d => d.LocationTypeId)
                    .OnDelete(DeleteBehavior.ClientSetNull)
                    .HasConstraintName("FK_dyno_locationType");
            });

            modelBuilder.Entity<DynoTypeId>(entity =>
            {
                entity.HasKey(e => e.DynoTypeId1);

                entity.ToTable("dynoTypeId");

                entity.Property(e => e.DynoTypeId1).HasColumnName("dynoTypeId");

                entity.Property(e => e.DynoManufacturer)
                    .IsRequired()
                    .HasColumnName("dynoManufacturer")
                    .HasMaxLength(50)
                    .IsUnicode(false);

                entity.Property(e => e.DynoMaxPower).HasColumnName("dynoMaxPower");

                entity.Property(e => e.DynoMaxPowerSpeed).HasColumnName("dynoMaxPowerSpeed");

                entity.Property(e => e.DynoMaxSpeed).HasColumnName("dynoMaxSpeed");

                entity.Property(e => e.DynoModel)
                    .IsRequired()
                    .HasColumnName("dynoModel")
                    .HasMaxLength(50)
                    .IsUnicode(false);

                entity.Property(e => e.DynoSn)
                    .IsRequired()
                    .HasColumnName("dynoSn")
                    .HasMaxLength(50)
                    .IsUnicode(false);

                entity.Property(e => e.DynoType)
                    .IsRequired()
                    .HasColumnName("dynoType")
                    .HasMaxLength(50)
                    .IsUnicode(false);
            });

            modelBuilder.Entity<EmployeeAccessLevel>(entity =>
            {
                entity.HasKey(e => e.AccessLevelId);

                entity.ToTable("employeeAccessLevel");

                entity.Property(e => e.AccessLevelId).HasColumnName("accessLevelId");

                entity.Property(e => e.AccessLevel)
                    .IsRequired()
                    .HasColumnName("accessLevel")
                    .IsUnicode(false);
            });

            modelBuilder.Entity<EmployeePasswordResets>(entity =>
            {
                entity.HasKey(e => e.ResetId);

                entity.ToTable("employeePasswordResets");

                entity.Property(e => e.ResetId).HasColumnName("resetId");

                entity.Property(e => e.EmployeeId).HasColumnName("employeeId");

                entity.Property(e => e.Expiry)
                    .HasColumnName("expiry")
                    .HasColumnType("smalldatetime")
                    .HasDefaultValueSql("(getdate())");

                entity.Property(e => e.Hash)
                    .IsRequired()
                    .HasColumnName("hash")
                    .HasMaxLength(64)
                    .IsUnicode(false);
            });

            modelBuilder.Entity<Employees>(entity =>
            {
                entity.HasKey(e => e.EmployeeId);

                entity.ToTable("employees");

                entity.Property(e => e.EmployeeId).HasColumnName("employeeId");

                entity.Property(e => e.AccessLevelId).HasColumnName("accessLevelId");

                entity.Property(e => e.FirstName)
                    .IsRequired()
                    .HasColumnName("firstName")
                    .HasMaxLength(20)
                    .IsUnicode(false);

                entity.Property(e => e.InternalEmail)
                    .HasColumnName("internalEmail")
                    .IsUnicode(false);

                entity.Property(e => e.InternalNumber).HasColumnName("internalNumber");

                entity.Property(e => e.LastName)
                    .IsRequired()
                    .HasColumnName("lastName")
                    .HasMaxLength(20)
                    .IsUnicode(false);

                entity.Property(e => e.PasswordEncrypted)
                    .HasColumnName("passwordEncrypted")
                    .IsUnicode(false);

                entity.Property(e => e.ProjectId).HasColumnName("projectId");

                entity.Property(e => e.Title)
                    .HasColumnName("title")
                    .HasMaxLength(50)
                    .IsUnicode(false);

                entity.Property(e => e.UserName)
                    .IsRequired()
                    .HasColumnName("userName")
                    .HasMaxLength(20)
                    .IsUnicode(false);

                entity.HasOne(d => d.Project)
                    .WithMany(p => p.Employees)
                    .HasForeignKey(d => d.ProjectId)
                    .HasConstraintName("FK_employees_project");
            });

            modelBuilder.Entity<Eng>(entity =>
            {
                entity.ToTable("eng");

                entity.Property(e => e.EngId).HasColumnName("engId");

                entity.Property(e => e.Bore)
                    .HasColumnName("bore")
                    .HasColumnType("decimal(6, 2)");

                entity.Property(e => e.Capacity)
                    .HasColumnName("capacity")
                    .HasColumnType("decimal(7, 1)");

                entity.Property(e => e.Cr)
                    .HasColumnName("cr")
                    .HasColumnType("decimal(6, 2)");

                entity.Property(e => e.CrankOffset)
                    .HasColumnName("crankOffset")
                    .HasColumnType("decimal(6, 2)");

                entity.Property(e => e.CrankThrow)
                    .HasColumnName("crankThrow")
                    .HasColumnType("decimal(6, 2)");

                entity.Property(e => e.CylNo).HasColumnName("cylNo");

                entity.Property(e => e.EmployeeId).HasColumnName("employeeId");

                entity.Property(e => e.EngDesc)
                    .HasColumnName("engDesc")
                    .IsUnicode(false);

                entity.Property(e => e.EngEdited)
                    .HasColumnName("engEdited")
                    .IsUnicode(false);

                entity.Property(e => e.EngNumb)
                    .IsRequired()
                    .HasColumnName("engNumb")
                    .IsUnicode(false);

                entity.Property(e => e.EngTypeId).HasColumnName("engTypeId");

                entity.Property(e => e.EngUpdated)
                    .HasColumnName("engUpdated")
                    .HasColumnType("smalldatetime")
                    .HasDefaultValueSql("(getdate())");

                entity.Property(e => e.LocationTypeId).HasColumnName("locationTypeId");

                entity.Property(e => e.PinOffset)
                    .HasColumnName("pinOffset")
                    .HasColumnType("decimal(6, 2)");

                entity.Property(e => e.ProjectId).HasColumnName("projectId");

                entity.Property(e => e.RodLength)
                    .HasColumnName("rodLength")
                    .HasColumnType("decimal(6, 2)");

                entity.Property(e => e.Stroke)
                    .HasColumnName("stroke")
                    .HasColumnType("decimal(6, 2)");

                entity.HasOne(d => d.Employee)
                    .WithMany(p => p.Eng)
                    .HasForeignKey(d => d.EmployeeId)
                    .OnDelete(DeleteBehavior.ClientSetNull)
                    .HasConstraintName("FK__eng__employee");

                entity.HasOne(d => d.EngType)
                    .WithMany(p => p.Eng)
                    .HasForeignKey(d => d.EngTypeId)
                    .OnDelete(DeleteBehavior.ClientSetNull)
                    .HasConstraintName("FK_eng_engType");

                entity.HasOne(d => d.LocationType)
                    .WithMany(p => p.Eng)
                    .HasForeignKey(d => d.LocationTypeId)
                    .OnDelete(DeleteBehavior.ClientSetNull)
                    .HasConstraintName("FK_eng_locationType");

                entity.HasOne(d => d.Project)
                    .WithMany(p => p.Eng)
                    .HasForeignKey(d => d.ProjectId)
                    .OnDelete(DeleteBehavior.ClientSetNull)
                    .HasConstraintName("FK_eng_project");
            });

            modelBuilder.Entity<EngHealth>(entity =>
            {
                entity.ToTable("engHealth");

                entity.Property(e => e.EngHealthId).HasColumnName("engHealthId");

                entity.Property(e => e.CompressCyl1)
                    .HasColumnName("compressCyl1")
                    .HasColumnType("decimal(4, 1)");

                entity.Property(e => e.CompressCyl10)
                    .HasColumnName("compressCyl10")
                    .HasColumnType("decimal(4, 1)");

                entity.Property(e => e.CompressCyl11)
                    .HasColumnName("compressCyl11")
                    .HasColumnType("decimal(4, 1)");

                entity.Property(e => e.CompressCyl12)
                    .HasColumnName("compressCyl12")
                    .HasColumnType("decimal(4, 1)");

                entity.Property(e => e.CompressCyl2)
                    .HasColumnName("compressCyl2")
                    .HasColumnType("decimal(4, 1)");

                entity.Property(e => e.CompressCyl3)
                    .HasColumnName("compressCyl3")
                    .HasColumnType("decimal(4, 1)");

                entity.Property(e => e.CompressCyl4)
                    .HasColumnName("compressCyl4")
                    .HasColumnType("decimal(4, 1)");

                entity.Property(e => e.CompressCyl5)
                    .HasColumnName("compressCyl5")
                    .HasColumnType("decimal(4, 1)");

                entity.Property(e => e.CompressCyl6)
                    .HasColumnName("compressCyl6")
                    .HasColumnType("decimal(4, 1)");

                entity.Property(e => e.CompressCyl7)
                    .HasColumnName("compressCyl7")
                    .HasColumnType("decimal(4, 1)");

                entity.Property(e => e.CompressCyl8)
                    .HasColumnName("compressCyl8")
                    .HasColumnType("decimal(4, 1)");

                entity.Property(e => e.CompressCyl9)
                    .HasColumnName("compressCyl9")
                    .HasColumnType("decimal(4, 1)");

                entity.Property(e => e.EngHealthDesc)
                    .HasColumnName("engHealthDesc")
                    .IsUnicode(false);

                entity.Property(e => e.EngHealthTestNo).HasColumnName("engHealthTestNo");

                entity.Property(e => e.EngHealthUpdated)
                    .HasColumnName("engHealthUpdated")
                    .HasColumnType("smalldatetime")
                    .HasDefaultValueSql("(getdate())");

                entity.Property(e => e.LeakCyl1)
                    .HasColumnName("leakCyl1")
                    .HasColumnType("decimal(4, 1)");

                entity.Property(e => e.LeakCyl10)
                    .HasColumnName("leakCyl10")
                    .HasColumnType("decimal(4, 1)");

                entity.Property(e => e.LeakCyl11)
                    .HasColumnName("leakCyl11")
                    .HasColumnType("decimal(4, 1)");

                entity.Property(e => e.LeakCyl12)
                    .HasColumnName("leakCyl12")
                    .HasColumnType("decimal(4, 1)");

                entity.Property(e => e.LeakCyl2)
                    .HasColumnName("leakCyl2")
                    .HasColumnType("decimal(4, 1)");

                entity.Property(e => e.LeakCyl3)
                    .HasColumnName("leakCyl3")
                    .HasColumnType("decimal(4, 1)");

                entity.Property(e => e.LeakCyl4)
                    .HasColumnName("leakCyl4")
                    .HasColumnType("decimal(4, 1)");

                entity.Property(e => e.LeakCyl5)
                    .HasColumnName("leakCyl5")
                    .HasColumnType("decimal(4, 1)");

                entity.Property(e => e.LeakCyl6)
                    .HasColumnName("leakCyl6")
                    .HasColumnType("decimal(4, 1)");

                entity.Property(e => e.LeakCyl7)
                    .HasColumnName("leakCyl7")
                    .HasColumnType("decimal(4, 1)");

                entity.Property(e => e.LeakCyl8)
                    .HasColumnName("leakCyl8")
                    .HasColumnType("decimal(4, 1)");

                entity.Property(e => e.LeakCyl9)
                    .HasColumnName("leakCyl9")
                    .HasColumnType("decimal(4, 1)");

                entity.Property(e => e.PlugCond1)
                    .HasColumnName("plugCond1")
                    .IsUnicode(false);

                entity.Property(e => e.PlugCond10)
                    .HasColumnName("plugCond10")
                    .IsUnicode(false);

                entity.Property(e => e.PlugCond11)
                    .HasColumnName("plugCond11")
                    .IsUnicode(false);

                entity.Property(e => e.PlugCond12)
                    .HasColumnName("plugCond12")
                    .IsUnicode(false);

                entity.Property(e => e.PlugCond2)
                    .HasColumnName("plugCond2")
                    .IsUnicode(false);

                entity.Property(e => e.PlugCond3)
                    .HasColumnName("plugCond3")
                    .IsUnicode(false);

                entity.Property(e => e.PlugCond4)
                    .HasColumnName("plugCond4")
                    .IsUnicode(false);

                entity.Property(e => e.PlugCond5)
                    .HasColumnName("plugCond5")
                    .IsUnicode(false);

                entity.Property(e => e.PlugCond6)
                    .HasColumnName("plugCond6")
                    .IsUnicode(false);

                entity.Property(e => e.PlugCond7)
                    .HasColumnName("plugCond7")
                    .IsUnicode(false);

                entity.Property(e => e.PlugCond8)
                    .HasColumnName("plugCond8")
                    .IsUnicode(false);

                entity.Property(e => e.PlugCond9)
                    .HasColumnName("plugCond9")
                    .IsUnicode(false);

                entity.Property(e => e.PlugGap1)
                    .HasColumnName("plugGap1")
                    .HasColumnType("decimal(4, 2)");

                entity.Property(e => e.PlugGap10)
                    .HasColumnName("plugGap10")
                    .HasColumnType("decimal(4, 2)");

                entity.Property(e => e.PlugGap11)
                    .HasColumnName("plugGap11")
                    .HasColumnType("decimal(4, 2)");

                entity.Property(e => e.PlugGap12)
                    .HasColumnName("plugGap12")
                    .HasColumnType("decimal(4, 2)");

                entity.Property(e => e.PlugGap2)
                    .HasColumnName("plugGap2")
                    .HasColumnType("decimal(4, 2)");

                entity.Property(e => e.PlugGap3)
                    .HasColumnName("plugGap3")
                    .HasColumnType("decimal(4, 2)");

                entity.Property(e => e.PlugGap4)
                    .HasColumnName("plugGap4")
                    .HasColumnType("decimal(4, 2)");

                entity.Property(e => e.PlugGap5)
                    .HasColumnName("plugGap5")
                    .HasColumnType("decimal(4, 2)");

                entity.Property(e => e.PlugGap6)
                    .HasColumnName("plugGap6")
                    .HasColumnType("decimal(4, 2)");

                entity.Property(e => e.PlugGap7)
                    .HasColumnName("plugGap7")
                    .HasColumnType("decimal(4, 2)");

                entity.Property(e => e.PlugGap8)
                    .HasColumnName("plugGap8")
                    .HasColumnType("decimal(4, 2)");

                entity.Property(e => e.PlugGap9)
                    .HasColumnName("plugGap9")
                    .HasColumnType("decimal(4, 2)");

                entity.Property(e => e.PlugTorque1)
                    .HasColumnName("plugTorque1")
                    .HasColumnType("decimal(4, 2)");

                entity.Property(e => e.PlugTorque10)
                    .HasColumnName("plugTorque10")
                    .HasColumnType("decimal(4, 2)");

                entity.Property(e => e.PlugTorque11)
                    .HasColumnName("plugTorque11")
                    .HasColumnType("decimal(4, 2)");

                entity.Property(e => e.PlugTorque12)
                    .HasColumnName("plugTorque12")
                    .HasColumnType("decimal(4, 2)");

                entity.Property(e => e.PlugTorque2)
                    .HasColumnName("plugTorque2")
                    .HasColumnType("decimal(4, 2)");

                entity.Property(e => e.PlugTorque3)
                    .HasColumnName("plugTorque3")
                    .HasColumnType("decimal(4, 2)");

                entity.Property(e => e.PlugTorque4)
                    .HasColumnName("plugTorque4")
                    .HasColumnType("decimal(4, 2)");

                entity.Property(e => e.PlugTorque5)
                    .HasColumnName("plugTorque5")
                    .HasColumnType("decimal(4, 2)");

                entity.Property(e => e.PlugTorque6)
                    .HasColumnName("plugTorque6")
                    .HasColumnType("decimal(4, 2)");

                entity.Property(e => e.PlugTorque7)
                    .HasColumnName("plugTorque7")
                    .HasColumnType("decimal(4, 2)");

                entity.Property(e => e.PlugTorque8)
                    .HasColumnName("plugTorque8")
                    .HasColumnType("decimal(4, 2)");

                entity.Property(e => e.PlugTorque9)
                    .HasColumnName("plugTorque9")
                    .HasColumnType("decimal(4, 2)");

                entity.Property(e => e.TestRecordId).HasColumnName("testRecordId");

                entity.HasOne(d => d.TestRecord)
                    .WithMany(p => p.EngHealth)
                    .HasForeignKey(d => d.TestRecordId)
                    .OnDelete(DeleteBehavior.ClientSetNull)
                    .HasConstraintName("FK__engHealth__testRecord");
            });

            modelBuilder.Entity<EngType>(entity =>
            {
                entity.ToTable("engType");

                entity.Property(e => e.EngTypeId).HasColumnName("engTypeId");

                entity.Property(e => e.EngType1)
                    .HasColumnName("engType")
                    .HasMaxLength(20)
                    .IsUnicode(false);
            });

            modelBuilder.Entity<FuelType>(entity =>
            {
                entity.ToTable("fuelType");

                entity.Property(e => e.FuelTypeId).HasColumnName("fuelTypeId");

                entity.Property(e => e.Carbon)
                    .HasColumnName("carbon")
                    .HasColumnType("decimal(4, 2)");

                entity.Property(e => e.CetaneNo)
                    .HasColumnName("cetaneNo")
                    .HasColumnType("decimal(4, 2)");

                entity.Property(e => e.Cfpp)
                    .HasColumnName("cfpp")
                    .HasColumnType("decimal(4, 2)");

                entity.Property(e => e.Density)
                    .HasColumnName("density")
                    .HasColumnType("decimal(4, 4)");

                entity.Property(e => e.E100)
                    .HasColumnName("e100")
                    .HasColumnType("decimal(4, 1)");

                entity.Property(e => e.E150)
                    .HasColumnName("e150")
                    .HasColumnType("decimal(4, 1)");

                entity.Property(e => e.E180)
                    .HasColumnName("e180")
                    .HasColumnType("decimal(4, 1)");

                entity.Property(e => e.E70)
                    .HasColumnName("e70")
                    .HasColumnType("decimal(4, 1)");

                entity.Property(e => e.Ethanol)
                    .HasColumnName("ethanol")
                    .HasColumnType("decimal(4, 1)");

                entity.Property(e => e.FameContent)
                    .HasColumnName("fameContent")
                    .HasColumnType("decimal(4, 2)");

                entity.Property(e => e.Fbp)
                    .HasColumnName("fbp")
                    .HasColumnType("decimal(4, 1)");

                entity.Property(e => e.FuelBlendNo)
                    .IsRequired()
                    .HasColumnName("fuelBlendNo")
                    .IsUnicode(false);

                entity.Property(e => e.FuelType1)
                    .IsRequired()
                    .HasColumnName("fuelType")
                    .IsUnicode(false);

                entity.Property(e => e.FuelTypeUpdated)
                    .HasColumnName("fuelTypeUpdated")
                    .HasColumnType("smalldatetime")
                    .HasDefaultValueSql("(getdate())");

                entity.Property(e => e.GrossCalVal)
                    .HasColumnName("grossCalVal")
                    .HasColumnType("decimal(4, 2)");

                entity.Property(e => e.Hydrogen)
                    .HasColumnName("hydrogen")
                    .HasColumnType("decimal(4, 2)");

                entity.Property(e => e.Ibp)
                    .HasColumnName("ibp")
                    .HasColumnType("decimal(4, 1)");

                entity.Property(e => e.Mon)
                    .HasColumnName("mon")
                    .HasColumnType("decimal(4, 1)");

                entity.Property(e => e.NetCalVal)
                    .HasColumnName("netCalVal")
                    .HasColumnType("decimal(4, 2)");

                entity.Property(e => e.Oxygen)
                    .HasColumnName("oxygen")
                    .HasColumnType("decimal(4, 2)");

                entity.Property(e => e.PdfBytes).HasColumnName("pdfBytes");

                entity.Property(e => e.PdfName)
                    .HasColumnName("pdfName")
                    .IsUnicode(false);

                entity.Property(e => e.Residue)
                    .HasColumnName("residue")
                    .HasColumnType("decimal(4, 1)");

                entity.Property(e => e.Ron)
                    .HasColumnName("ron")
                    .HasColumnType("decimal(4, 1)");

                entity.Property(e => e.Sulfur)
                    .HasColumnName("sulfur")
                    .HasColumnType("decimal(4, 1)");

                entity.Property(e => e.TankTypeId).HasColumnName("tankTypeId");

                entity.Property(e => e.VolEvap10)
                    .HasColumnName("volEvap10")
                    .HasColumnType("decimal(4, 1)");

                entity.Property(e => e.VolEvap20)
                    .HasColumnName("volEvap20")
                    .HasColumnType("decimal(4, 1)");

                entity.Property(e => e.VolEvap30)
                    .HasColumnName("volEvap30")
                    .HasColumnType("decimal(4, 1)");

                entity.Property(e => e.VolEvap40)
                    .HasColumnName("volEvap40")
                    .HasColumnType("decimal(4, 1)");

                entity.Property(e => e.VolEvap50)
                    .HasColumnName("volEvap50")
                    .HasColumnType("decimal(4, 1)");

                entity.Property(e => e.VolEvap60)
                    .HasColumnName("volEvap60")
                    .HasColumnType("decimal(4, 1)");

                entity.Property(e => e.VolEvap70)
                    .HasColumnName("volEvap70")
                    .HasColumnType("decimal(4, 1)");

                entity.Property(e => e.VolEvap80)
                    .HasColumnName("volEvap80")
                    .HasColumnType("decimal(4, 1)");

                entity.Property(e => e.VolEvap90)
                    .HasColumnName("volEvap90")
                    .HasColumnType("decimal(4, 1)");

                entity.HasOne(d => d.TankType)
                    .WithMany(p => p.FuelType)
                    .HasForeignKey(d => d.TankTypeId)
                    .OnDelete(DeleteBehavior.ClientSetNull)
                    .HasConstraintName("FK__fuelType__tankType");
            });

            modelBuilder.Entity<Head>(entity =>
            {
                entity.ToTable("head");

                entity.Property(e => e.HeadId).HasColumnName("headId");

                entity.Property(e => e.HeadAdded)
                    .HasColumnName("headAdded")
                    .HasColumnType("smalldatetime")
                    .HasDefaultValueSql("(getdate())");

                entity.Property(e => e.HeadSn)
                    .HasColumnName("headSn")
                    .HasMaxLength(50)
                    .IsUnicode(false);

                entity.Property(e => e.HeadTypeId).HasColumnName("headTypeId");

                entity.HasOne(d => d.HeadType)
                    .WithMany(p => p.Head)
                    .HasForeignKey(d => d.HeadTypeId)
                    .HasConstraintName("FK_head_headType");
            });

            modelBuilder.Entity<HeadConfig>(entity =>
            {
                entity.ToTable("headConfig");

                entity.Property(e => e.HeadConfigId).HasColumnName("headConfigId");

                entity.Property(e => e.EngId).HasColumnName("engId");

                entity.Property(e => e.HeadConfigUpdated)
                    .HasColumnName("headConfigUpdated")
                    .HasColumnType("smalldatetime")
                    .HasDefaultValueSql("(getdate())");

                entity.Property(e => e.HeadId1).HasColumnName("headId1");

                entity.Property(e => e.HeadId2).HasColumnName("headId2");

                entity.Property(e => e.HeadId3).HasColumnName("headId3");

                entity.Property(e => e.HeadId4).HasColumnName("headId4");

                entity.Property(e => e.HeadLoc1)
                    .HasColumnName("headLoc1")
                    .HasMaxLength(50)
                    .IsUnicode(false);

                entity.Property(e => e.HeadLoc2)
                    .HasColumnName("headLoc2")
                    .HasMaxLength(50)
                    .IsUnicode(false);

                entity.Property(e => e.HeadLoc3)
                    .HasColumnName("headLoc3")
                    .HasMaxLength(50)
                    .IsUnicode(false);

                entity.Property(e => e.HeadLoc4)
                    .HasColumnName("headLoc4")
                    .HasMaxLength(50)
                    .IsUnicode(false);

                entity.HasOne(d => d.Eng)
                    .WithMany(p => p.HeadConfig)
                    .HasForeignKey(d => d.EngId)
                    .OnDelete(DeleteBehavior.ClientSetNull)
                    .HasConstraintName("FK_headConfig_eng");

                entity.HasOne(d => d.HeadId1Navigation)
                    .WithMany(p => p.HeadConfigHeadId1Navigation)
                    .HasForeignKey(d => d.HeadId1)
                    .HasConstraintName("FK_headConfig_head");

                entity.HasOne(d => d.HeadId2Navigation)
                    .WithMany(p => p.HeadConfigHeadId2Navigation)
                    .HasForeignKey(d => d.HeadId2)
                    .HasConstraintName("FK_headConfig_head1");

                entity.HasOne(d => d.HeadId3Navigation)
                    .WithMany(p => p.HeadConfigHeadId3Navigation)
                    .HasForeignKey(d => d.HeadId3)
                    .HasConstraintName("FK_headConfig_head2");

                entity.HasOne(d => d.HeadId4Navigation)
                    .WithMany(p => p.HeadConfigHeadId4Navigation)
                    .HasForeignKey(d => d.HeadId4)
                    .HasConstraintName("FK_headConfig_head3");
            });

            modelBuilder.Entity<HeadMeas>(entity =>
            {
                entity.ToTable("headMeas");

                entity.Property(e => e.HeadMeasId).HasColumnName("headMeasId");

                entity.Property(e => e.ChamberVol1)
                    .HasColumnName("chamberVol1")
                    .HasColumnType("decimal(6, 2)");

                entity.Property(e => e.ChamberVol10)
                    .HasColumnName("chamberVol10")
                    .HasColumnType("decimal(6, 2)");

                entity.Property(e => e.ChamberVol11)
                    .HasColumnName("chamberVol11")
                    .HasColumnType("decimal(6, 2)");

                entity.Property(e => e.ChamberVol12)
                    .HasColumnName("chamberVol12")
                    .HasColumnType("decimal(6, 2)");

                entity.Property(e => e.ChamberVol2)
                    .HasColumnName("chamberVol2")
                    .HasColumnType("decimal(6, 2)");

                entity.Property(e => e.ChamberVol3)
                    .HasColumnName("chamberVol3")
                    .HasColumnType("decimal(6, 2)");

                entity.Property(e => e.ChamberVol4)
                    .HasColumnName("chamberVol4")
                    .HasColumnType("decimal(6, 2)");

                entity.Property(e => e.ChamberVol5)
                    .HasColumnName("chamberVol5")
                    .HasColumnType("decimal(6, 2)");

                entity.Property(e => e.ChamberVol6)
                    .HasColumnName("chamberVol6")
                    .HasColumnType("decimal(6, 2)");

                entity.Property(e => e.ChamberVol7)
                    .HasColumnName("chamberVol7")
                    .HasColumnType("decimal(6, 2)");

                entity.Property(e => e.ChamberVol8)
                    .HasColumnName("chamberVol8")
                    .HasColumnType("decimal(6, 2)");

                entity.Property(e => e.ChamberVol9)
                    .HasColumnName("chamberVol9")
                    .HasColumnType("decimal(6, 2)");

                entity.Property(e => e.HeadId).HasColumnName("headId");

                entity.Property(e => e.HeadMeasAdded)
                    .HasColumnName("headMeasAdded")
                    .HasColumnType("smalldatetime")
                    .HasDefaultValueSql("(getdate())");

                entity.HasOne(d => d.Head)
                    .WithMany(p => p.HeadMeas)
                    .HasForeignKey(d => d.HeadId)
                    .OnDelete(DeleteBehavior.ClientSetNull)
                    .HasConstraintName("FK_headMeas_head");
            });

            modelBuilder.Entity<HeadType>(entity =>
            {
                entity.ToTable("headType");

                entity.Property(e => e.HeadTypeId).HasColumnName("headTypeId");

                entity.Property(e => e.HeadPartNo)
                    .IsRequired()
                    .HasColumnName("headPartNo")
                    .HasMaxLength(50)
                    .IsUnicode(false);

                entity.Property(e => e.HeadTypeDesc)
                    .HasColumnName("headTypeDesc")
                    .HasMaxLength(50)
                    .IsUnicode(false);

                entity.Property(e => e.ManufacturerId).HasColumnName("manufacturerId");

                entity.HasOne(d => d.Manufacturer)
                    .WithMany(p => p.HeadType)
                    .HasForeignKey(d => d.ManufacturerId)
                    .OnDelete(DeleteBehavior.ClientSetNull)
                    .HasConstraintName("FK_headType_manufacturer");
            });

            modelBuilder.Entity<Inj>(entity =>
            {
                entity.ToTable("inj");

                entity.Property(e => e.InjId).HasColumnName("injId");

                entity.Property(e => e.InjAdded)
                    .HasColumnName("injAdded")
                    .HasColumnType("smalldatetime")
                    .HasDefaultValueSql("(getdate())");

                entity.Property(e => e.InjSn)
                    .IsRequired()
                    .HasColumnName("injSn")
                    .HasMaxLength(50)
                    .IsUnicode(false);

                entity.Property(e => e.InjTypeId).HasColumnName("injTypeId");

                entity.HasOne(d => d.InjType)
                    .WithMany(p => p.Inj)
                    .HasForeignKey(d => d.InjTypeId)
                    .OnDelete(DeleteBehavior.ClientSetNull)
                    .HasConstraintName("FK_inj_injType");
            });

            modelBuilder.Entity<InjConfig>(entity =>
            {
                entity.ToTable("injConfig");

                entity.Property(e => e.InjConfigId).HasColumnName("injConfigId");

                entity.Property(e => e.EngId).HasColumnName("engId");

                entity.Property(e => e.InjConfigUpdated)
                    .HasColumnName("injConfigUpdated")
                    .HasColumnType("smalldatetime")
                    .HasDefaultValueSql("(getdate())");

                entity.Property(e => e.InjId1).HasColumnName("injId1");

                entity.Property(e => e.InjId10).HasColumnName("injId10");

                entity.Property(e => e.InjId11).HasColumnName("injId11");

                entity.Property(e => e.InjId12).HasColumnName("injId12");

                entity.Property(e => e.InjId13).HasColumnName("injId13");

                entity.Property(e => e.InjId14).HasColumnName("injId14");

                entity.Property(e => e.InjId15).HasColumnName("injId15");

                entity.Property(e => e.InjId16).HasColumnName("injId16");

                entity.Property(e => e.InjId17).HasColumnName("injId17");

                entity.Property(e => e.InjId18).HasColumnName("injId18");

                entity.Property(e => e.InjId19).HasColumnName("injId19");

                entity.Property(e => e.InjId2).HasColumnName("injId2");

                entity.Property(e => e.InjId20).HasColumnName("injId20");

                entity.Property(e => e.InjId21).HasColumnName("injId21");

                entity.Property(e => e.InjId22).HasColumnName("injId22");

                entity.Property(e => e.InjId23).HasColumnName("injId23");

                entity.Property(e => e.InjId24).HasColumnName("injId24");

                entity.Property(e => e.InjId3).HasColumnName("injId3");

                entity.Property(e => e.InjId4).HasColumnName("injId4");

                entity.Property(e => e.InjId5).HasColumnName("injId5");

                entity.Property(e => e.InjId6).HasColumnName("injId6");

                entity.Property(e => e.InjId7).HasColumnName("injId7");

                entity.Property(e => e.InjId8).HasColumnName("injId8");

                entity.Property(e => e.InjId9).HasColumnName("injId9");

                entity.Property(e => e.InjLoc1)
                    .IsRequired()
                    .HasColumnName("injLoc1")
                    .HasMaxLength(50)
                    .IsUnicode(false);

                entity.Property(e => e.InjLoc10)
                    .HasColumnName("injLoc10")
                    .HasMaxLength(50)
                    .IsUnicode(false);

                entity.Property(e => e.InjLoc11)
                    .HasColumnName("injLoc11")
                    .HasMaxLength(50)
                    .IsUnicode(false);

                entity.Property(e => e.InjLoc12)
                    .HasColumnName("injLoc12")
                    .HasMaxLength(50)
                    .IsUnicode(false);

                entity.Property(e => e.InjLoc13)
                    .HasColumnName("injLoc13")
                    .HasMaxLength(50)
                    .IsUnicode(false);

                entity.Property(e => e.InjLoc14)
                    .HasColumnName("injLoc14")
                    .HasMaxLength(50)
                    .IsUnicode(false);

                entity.Property(e => e.InjLoc15)
                    .HasColumnName("injLoc15")
                    .HasMaxLength(50)
                    .IsUnicode(false);

                entity.Property(e => e.InjLoc16)
                    .HasColumnName("injLoc16")
                    .HasMaxLength(50)
                    .IsUnicode(false);

                entity.Property(e => e.InjLoc17)
                    .HasColumnName("injLoc17")
                    .HasMaxLength(50)
                    .IsUnicode(false);

                entity.Property(e => e.InjLoc18)
                    .HasColumnName("injLoc18")
                    .HasMaxLength(50)
                    .IsUnicode(false);

                entity.Property(e => e.InjLoc19)
                    .HasColumnName("injLoc19")
                    .HasMaxLength(50)
                    .IsUnicode(false);

                entity.Property(e => e.InjLoc2)
                    .HasColumnName("injLoc2")
                    .HasMaxLength(50)
                    .IsUnicode(false);

                entity.Property(e => e.InjLoc20)
                    .HasColumnName("injLoc20")
                    .HasMaxLength(50)
                    .IsUnicode(false);

                entity.Property(e => e.InjLoc21)
                    .HasColumnName("injLoc21")
                    .HasMaxLength(50)
                    .IsUnicode(false);

                entity.Property(e => e.InjLoc22)
                    .HasColumnName("injLoc22")
                    .HasMaxLength(50)
                    .IsUnicode(false);

                entity.Property(e => e.InjLoc23)
                    .HasColumnName("injLoc23")
                    .HasMaxLength(50)
                    .IsUnicode(false);

                entity.Property(e => e.InjLoc24)
                    .HasColumnName("injLoc24")
                    .HasMaxLength(50)
                    .IsUnicode(false);

                entity.Property(e => e.InjLoc3)
                    .HasColumnName("injLoc3")
                    .HasMaxLength(50)
                    .IsUnicode(false);

                entity.Property(e => e.InjLoc4)
                    .HasColumnName("injLoc4")
                    .HasMaxLength(50)
                    .IsUnicode(false);

                entity.Property(e => e.InjLoc5)
                    .HasColumnName("injLoc5")
                    .HasMaxLength(50)
                    .IsUnicode(false);

                entity.Property(e => e.InjLoc6)
                    .HasColumnName("injLoc6")
                    .HasMaxLength(50)
                    .IsUnicode(false);

                entity.Property(e => e.InjLoc7)
                    .HasColumnName("injLoc7")
                    .HasMaxLength(50)
                    .IsUnicode(false);

                entity.Property(e => e.InjLoc8)
                    .HasColumnName("injLoc8")
                    .HasMaxLength(50)
                    .IsUnicode(false);

                entity.Property(e => e.InjLoc9)
                    .HasColumnName("injLoc9")
                    .HasMaxLength(50)
                    .IsUnicode(false);

                entity.HasOne(d => d.Eng)
                    .WithMany(p => p.InjConfig)
                    .HasForeignKey(d => d.EngId)
                    .OnDelete(DeleteBehavior.ClientSetNull)
                    .HasConstraintName("FK_injConfig_eng");

                entity.HasOne(d => d.InjId1Navigation)
                    .WithMany(p => p.InjConfigInjId1Navigation)
                    .HasForeignKey(d => d.InjId1)
                    .OnDelete(DeleteBehavior.ClientSetNull)
                    .HasConstraintName("FK_injConfig_inj");

                entity.HasOne(d => d.InjId10Navigation)
                    .WithMany(p => p.InjConfigInjId10Navigation)
                    .HasForeignKey(d => d.InjId10)
                    .HasConstraintName("FK_injConfig_inj9");

                entity.HasOne(d => d.InjId11Navigation)
                    .WithMany(p => p.InjConfigInjId11Navigation)
                    .HasForeignKey(d => d.InjId11)
                    .HasConstraintName("FK_injConfig_inj10");

                entity.HasOne(d => d.InjId12Navigation)
                    .WithMany(p => p.InjConfigInjId12Navigation)
                    .HasForeignKey(d => d.InjId12)
                    .HasConstraintName("FK_injConfig_inj11");

                entity.HasOne(d => d.InjId2Navigation)
                    .WithMany(p => p.InjConfigInjId2Navigation)
                    .HasForeignKey(d => d.InjId2)
                    .HasConstraintName("FK_injConfig_inj1");

                entity.HasOne(d => d.InjId3Navigation)
                    .WithMany(p => p.InjConfigInjId3Navigation)
                    .HasForeignKey(d => d.InjId3)
                    .HasConstraintName("FK_injConfig_inj2");

                entity.HasOne(d => d.InjId4Navigation)
                    .WithMany(p => p.InjConfigInjId4Navigation)
                    .HasForeignKey(d => d.InjId4)
                    .HasConstraintName("FK_injConfig_inj3");

                entity.HasOne(d => d.InjId5Navigation)
                    .WithMany(p => p.InjConfigInjId5Navigation)
                    .HasForeignKey(d => d.InjId5)
                    .HasConstraintName("FK_injConfig_inj4");

                entity.HasOne(d => d.InjId6Navigation)
                    .WithMany(p => p.InjConfigInjId6Navigation)
                    .HasForeignKey(d => d.InjId6)
                    .HasConstraintName("FK_injConfig_inj5");

                entity.HasOne(d => d.InjId7Navigation)
                    .WithMany(p => p.InjConfigInjId7Navigation)
                    .HasForeignKey(d => d.InjId7)
                    .HasConstraintName("FK_injConfig_inj6");

                entity.HasOne(d => d.InjId8Navigation)
                    .WithMany(p => p.InjConfigInjId8Navigation)
                    .HasForeignKey(d => d.InjId8)
                    .HasConstraintName("FK_injConfig_inj7");

                entity.HasOne(d => d.InjId9Navigation)
                    .WithMany(p => p.InjConfigInjId9Navigation)
                    .HasForeignKey(d => d.InjId9)
                    .HasConstraintName("FK_injConfig_inj8");
            });

            modelBuilder.Entity<InjType>(entity =>
            {
                entity.ToTable("injType");

                entity.Property(e => e.InjTypeId).HasColumnName("injTypeId");

                entity.Property(e => e.InjPartNo)
                    .IsRequired()
                    .HasColumnName("injPartNo")
                    .HasMaxLength(50)
                    .IsUnicode(false);

                entity.Property(e => e.InjType1)
                    .IsRequired()
                    .HasColumnName("injType")
                    .HasMaxLength(50)
                    .IsUnicode(false);

                entity.Property(e => e.ManufacturerId).HasColumnName("manufacturerId");

                entity.Property(e => e.MaxPress)
                    .HasColumnName("maxPress")
                    .HasColumnType("decimal(8, 2)");

                entity.Property(e => e.NozzelCnt).HasColumnName("nozzelCnt");

                entity.Property(e => e.QStatRefPress)
                    .HasColumnName("qStatRefPress")
                    .HasColumnType("decimal(8, 2)");

                entity.HasOne(d => d.Manufacturer)
                    .WithMany(p => p.InjType)
                    .HasForeignKey(d => d.ManufacturerId)
                    .OnDelete(DeleteBehavior.ClientSetNull)
                    .HasConstraintName("FK_injType_manufacturer");
            });

            modelBuilder.Entity<LiveData>(entity =>
            {
                entity.ToTable("liveData");

                entity.Property(e => e.LiveDataId).HasColumnName("liveDataId");

                entity.Property(e => e.BattChargerAmp)
                    .HasColumnName("BattCharger_Amp")
                    .HasColumnType("decimal(18, 4)")
                    .HasDefaultValueSql("((0))");

                entity.Property(e => e.BattVolt)
                    .HasColumnName("Batt_Volt")
                    .HasColumnType("decimal(18, 4)")
                    .HasDefaultValueSql("((0))");

                entity.Property(e => e.BatteryChargerDemand)
                    .HasColumnType("decimal(18, 4)")
                    .HasDefaultValueSql("((0))");

                entity.Property(e => e.CacCltFlow)
                    .HasColumnName("CAC_CltFlow")
                    .HasColumnType("decimal(18, 4)")
                    .HasDefaultValueSql("((0))");

                entity.Property(e => e.Cat01Afrplausibility)
                    .HasColumnName("Cat01_AFRplausibility")
                    .HasColumnType("decimal(18, 4)")
                    .HasDefaultValueSql("((0))");

                entity.Property(e => e.CellAirPressObs)
                    .HasColumnName("Cell_AirPressObs")
                    .HasColumnType("decimal(18, 4)")
                    .HasDefaultValueSql("((0))");

                entity.Property(e => e.CellAirTemp)
                    .HasColumnName("Cell_AirTemp")
                    .HasColumnType("decimal(18, 4)")
                    .HasDefaultValueSql("((0))");

                entity.Property(e => e.CellAirTempDemand)
                    .HasColumnName("Cell_AirTempDemand")
                    .HasColumnType("decimal(18, 4)")
                    .HasDefaultValueSql("((0))");

                entity.Property(e => e.CellAirValveDuty)
                    .HasColumnName("Cell_AirValveDuty")
                    .HasColumnType("decimal(18, 4)")
                    .HasDefaultValueSql("((0))");

                entity.Property(e => e.CellFuelSupplyTemp)
                    .HasColumnName("Cell_FuelSupplyTemp")
                    .HasColumnType("decimal(18, 4)")
                    .HasDefaultValueSql("((0))");

                entity.Property(e => e.ChargeAirCoolingValveDuty)
                    .HasColumnName("ChargeAir_CoolingValveDuty")
                    .HasColumnType("decimal(18, 4)")
                    .HasDefaultValueSql("((0))");

                entity.Property(e => e.CltCoolingValveDuty)
                    .HasColumnName("Clt_CoolingValveDuty")
                    .HasColumnType("decimal(18, 4)")
                    .HasDefaultValueSql("((0))");

                entity.Property(e => e.DebugColumn)
                    .HasColumnType("decimal(18, 4)")
                    .HasDefaultValueSql("((0))");

                entity.Property(e => e.DynoCltInPress)
                    .HasColumnName("Dyno_CltInPress")
                    .HasColumnType("decimal(18, 4)")
                    .HasDefaultValueSql("((0))");

                entity.Property(e => e.DynoCltInTemp)
                    .HasColumnName("Dyno_CltInTemp")
                    .HasColumnType("decimal(18, 4)")
                    .HasDefaultValueSql("((0))");

                entity.Property(e => e.DynoCltOutPress)
                    .HasColumnName("Dyno_CltOutPress")
                    .HasColumnType("decimal(18, 4)")
                    .HasDefaultValueSql("((0))");

                entity.Property(e => e.DynoCltOutTemp)
                    .HasColumnName("Dyno_CltOutTemp")
                    .HasColumnType("decimal(18, 4)")
                    .HasDefaultValueSql("((0))");

                entity.Property(e => e.DynoSpeedDemand)
                    .HasColumnName("Dyno_SpeedDemand")
                    .HasColumnType("decimal(18, 4)")
                    .HasDefaultValueSql("((0))");

                entity.Property(e => e.DynoTemp1)
                    .HasColumnType("decimal(18, 4)")
                    .HasDefaultValueSql("((0))");

                entity.Property(e => e.DynoTemp2)
                    .HasColumnType("decimal(18, 4)")
                    .HasDefaultValueSql("((0))");

                entity.Property(e => e.DynoTorqueDemand)
                    .HasColumnName("Dyno_TorqueDemand")
                    .HasColumnType("decimal(18, 4)")
                    .HasDefaultValueSql("((0))");

                entity.Property(e => e.EngCltFlow)
                    .HasColumnName("Eng_CltFlow")
                    .HasColumnType("decimal(18, 4)")
                    .HasDefaultValueSql("((0))");

                entity.Property(e => e.EngCltOutPress)
                    .HasColumnName("Eng_CltOutPress")
                    .HasColumnType("decimal(18, 4)")
                    .HasDefaultValueSql("((0))");

                entity.Property(e => e.EngCltOutTemp)
                    .HasColumnName("Eng_CltOutTemp")
                    .HasColumnType("decimal(18, 4)")
                    .HasDefaultValueSql("((0))");

                entity.Property(e => e.EngCltOutTempDemand)
                    .HasColumnName("Eng_CltOutTempDemand")
                    .HasColumnType("decimal(18, 4)")
                    .HasDefaultValueSql("((0))");

                entity.Property(e => e.EngFuelInPress)
                    .HasColumnName("Eng_FuelInPress")
                    .HasColumnType("decimal(18, 4)")
                    .HasDefaultValueSql("((0))");

                entity.Property(e => e.EngGallOilPress)
                    .HasColumnName("EngGall_OilPress")
                    .HasColumnType("decimal(18, 4)")
                    .HasDefaultValueSql("((0))");

                entity.Property(e => e.EngGallOilTemp)
                    .HasColumnName("EngGall_OilTemp")
                    .HasColumnType("decimal(18, 4)")
                    .HasDefaultValueSql("((0))");

                entity.Property(e => e.EngGallOilTempDemand)
                    .HasColumnName("EngGall_OilTempDemand")
                    .HasColumnType("decimal(18, 4)")
                    .HasDefaultValueSql("((0))");

                entity.Property(e => e.EngSpeed)
                    .HasColumnName("Eng_Speed")
                    .HasColumnType("decimal(18, 4)")
                    .HasDefaultValueSql("((0))");

                entity.Property(e => e.EngTorqueObs)
                    .HasColumnName("Eng_TorqueObs")
                    .HasColumnType("decimal(18, 4)")
                    .HasDefaultValueSql("((0))");

                entity.Property(e => e.FastSpeed)
                    .HasColumnName("Fast_Speed")
                    .HasColumnType("decimal(18, 4)")
                    .HasDefaultValueSql("((0))");

                entity.Property(e => e.FeActFuelT)
                    .HasColumnName("FE_ActFuelT")
                    .HasColumnType("decimal(18, 4)")
                    .HasDefaultValueSql("((0))");

                entity.Property(e => e.FeDensityRefT)
                    .HasColumnName("FE_DensityRefT")
                    .HasColumnType("decimal(18, 4)")
                    .HasDefaultValueSql("((0))");

                entity.Property(e => e.FeInstVolFlow)
                    .HasColumnName("FE_InstVolFlow")
                    .HasColumnType("decimal(18, 4)")
                    .HasDefaultValueSql("((0))");

                entity.Property(e => e.FeMovingAv)
                    .HasColumnName("FE_MovingAv")
                    .HasColumnType("decimal(18, 4)")
                    .HasDefaultValueSql("((0))");

                entity.Property(e => e.FeStdDeviation)
                    .HasColumnName("FE_StdDeviation")
                    .HasColumnType("decimal(18, 4)")
                    .HasDefaultValueSql("((0))");

                entity.Property(e => e.FeTotalizerTotMass)
                    .HasColumnName("FE_TotalizerTotMass")
                    .HasColumnType("decimal(18, 4)")
                    .HasDefaultValueSql("((0))");

                entity.Property(e => e.HdTankCltPress)
                    .HasColumnName("HdTank_CltPress")
                    .HasColumnType("decimal(18, 4)")
                    .HasDefaultValueSql("((0))");

                entity.Property(e => e.HdTankCltPressDemand)
                    .HasColumnName("HdTank_CltPressDemand")
                    .HasColumnType("decimal(18, 4)")
                    .HasDefaultValueSql("((0))");

                entity.Property(e => e.KmaFuelFlowMassSd)
                    .HasColumnName("KMA_FuelFlowMassSD")
                    .HasColumnType("decimal(18, 4)")
                    .HasDefaultValueSql("((0))");

                entity.Property(e => e.KmaFuelInTemp)
                    .HasColumnName("KMA_FuelInTemp")
                    .HasColumnType("decimal(18, 4)")
                    .HasDefaultValueSql("((0))");

                entity.Property(e => e.KmaFuelInTempDemand)
                    .HasColumnName("KMA_FuelInTempDemand")
                    .HasColumnType("decimal(18, 4)")
                    .HasDefaultValueSql("((0))");

                entity.Property(e => e.KmaFuelOutTemp)
                    .HasColumnName("KMA_FuelOutTemp")
                    .HasColumnType("decimal(18, 4)")
                    .HasDefaultValueSql("((0))");

                entity.Property(e => e.KmaFuelOutTempDemand)
                    .HasColumnName("KMA_FuelOutTempDemand")
                    .HasColumnType("decimal(18, 4)")
                    .HasDefaultValueSql("((0))");

                entity.Property(e => e.LocationTypeId)
                    .HasColumnName("locationTypeID")
                    .HasDefaultValueSql("((0))");

                entity.Property(e => e.LogNo)
                    .HasColumnType("decimal(18, 4)")
                    .HasDefaultValueSql("((0))");

                entity.Property(e => e.OilCoolingValveDuty)
                    .HasColumnName("Oil_CoolingValveDuty")
                    .HasColumnType("decimal(18, 4)")
                    .HasDefaultValueSql("((0))");

                entity.Property(e => e.OilHeaterDuty)
                    .HasColumnName("Oil_HeaterDuty")
                    .HasColumnType("decimal(18, 4)")
                    .HasDefaultValueSql("((0))");

                entity.Property(e => e.Operator)
                    .HasMaxLength(50)
                    .IsUnicode(false)
                    .HasDefaultValueSql("((0))");

                entity.Property(e => e.PlenAirTemp)
                    .HasColumnName("Plen_AirTemp")
                    .HasColumnType("decimal(18, 4)")
                    .HasDefaultValueSql("((0))");

                entity.Property(e => e.PlenAirTempDemand)
                    .HasColumnName("Plen_AirTempDemand")
                    .HasColumnType("decimal(18, 4)")
                    .HasDefaultValueSql("((0))");

                entity.Property(e => e.PlenAirtempdemandDup1)
                    .HasColumnName("plen_airtempdemand_dup1")
                    .HasColumnType("decimal(18, 4)")
                    .HasDefaultValueSql("((0))");

                entity.Property(e => e.Ptobrg01Temp)
                    .HasColumnName("PTOBrg01_Temp")
                    .HasColumnType("decimal(18, 4)")
                    .HasDefaultValueSql("((0))");

                entity.Property(e => e.Ptobrg02Temp)
                    .HasColumnName("PTOBrg02_Temp")
                    .HasColumnType("decimal(18, 4)")
                    .HasDefaultValueSql("((0))");

                entity.Property(e => e.TestNo)
                    .HasColumnType("decimal(18, 4)")
                    .HasDefaultValueSql("((0))");

                entity.Property(e => e.ThorttleXdemand)
                    .HasColumnName("Thorttle_XDemand")
                    .HasColumnType("decimal(18, 4)")
                    .HasDefaultValueSql("((0))");

                entity.Property(e => e.ThrottleDirectDemand)
                    .HasColumnName("Throttle_DirectDemand")
                    .HasColumnType("decimal(18, 4)")
                    .HasDefaultValueSql("((0))");

                entity.Property(e => e.ThrottleSpeedDemand)
                    .HasColumnName("Throttle_SpeedDemand")
                    .HasColumnType("decimal(18, 4)")
                    .HasDefaultValueSql("((0))");

                entity.Property(e => e.ThrottleTorqueDemand)
                    .HasColumnName("Throttle_TorqueDemand")
                    .HasColumnType("decimal(18, 4)")
                    .HasDefaultValueSql("((0))");

                entity.Property(e => e.Time)
                    .HasColumnType("smalldatetime")
                    .HasDefaultValueSql("((0))");

                entity.Property(e => e.TotalDynoHoursC1)
                    .HasColumnName("Total_Dyno_Hours_C1")
                    .HasColumnType("decimal(18, 4)")
                    .HasDefaultValueSql("((0))");

                entity.Property(e => e.TotalDynoHoursC9)
                    .HasColumnName("Total_Dyno_Hours_C9")
                    .HasColumnType("decimal(18, 4)")
                    .HasDefaultValueSql("((0))");

                entity.Property(e => e.TvdTemp)
                    .HasColumnName("TVD_Temp")
                    .HasColumnType("decimal(18, 4)")
                    .HasDefaultValueSql("((0))");

                entity.HasOne(d => d.LocationType)
                    .WithMany(p => p.LiveData)
                    .HasForeignKey(d => d.LocationTypeId)
                    .HasConstraintName("FK_liveData_locationType");
            });

            modelBuilder.Entity<LocationType>(entity =>
            {
                entity.ToTable("locationType");

                entity.Property(e => e.LocationTypeId).HasColumnName("locationTypeId");

                entity.Property(e => e.LocationType1)
                    .IsRequired()
                    .HasColumnName("locationType")
                    .HasMaxLength(50)
                    .IsUnicode(false);
            });

            modelBuilder.Entity<Manufacturer>(entity =>
            {
                entity.ToTable("manufacturer");

                entity.Property(e => e.ManufacturerId).HasColumnName("manufacturerId");

                entity.Property(e => e.Manufacturer1)
                    .HasColumnName("manufacturer")
                    .HasMaxLength(50)
                    .IsUnicode(false);
            });

            modelBuilder.Entity<NormNames>(entity =>
            {
                entity.HasKey(e => e.NormNameId);

                entity.ToTable("normNames");

                entity.Property(e => e.NormNameId).HasColumnName("normNameId");

                entity.Property(e => e.NormName)
                    .HasColumnName("normName")
                    .HasMaxLength(50)
                    .IsUnicode(false);
            });

            modelBuilder.Entity<Oil>(entity =>
            {
                entity.ToTable("oil");

                entity.Property(e => e.OilId).HasColumnName("oilId");

                entity.Property(e => e.EmployeeId).HasColumnName("employeeId");

                entity.Property(e => e.EngId).HasColumnName("engId");

                entity.Property(e => e.OilAdded)
                    .HasColumnName("oilAdded")
                    .HasColumnType("decimal(4, 2)");

                entity.Property(e => e.OilCellHours)
                    .HasColumnName("oilCellHours")
                    .HasColumnType("decimal(18, 2)");

                entity.Property(e => e.OilRemoved)
                    .HasColumnName("oilRemoved")
                    .HasColumnType("decimal(4, 2)");

                entity.Property(e => e.OilTestNo).HasColumnName("oilTestNo");

                entity.Property(e => e.OilTypeId).HasColumnName("oilTypeId");

                entity.Property(e => e.OilUpdated)
                    .HasColumnName("oilUpdated")
                    .HasColumnType("smalldatetime")
                    .HasDefaultValueSql("(getdate())");

                entity.Property(e => e.TestRecordId).HasColumnName("testRecordId");

                entity.HasOne(d => d.Employee)
                    .WithMany(p => p.Oil)
                    .HasForeignKey(d => d.EmployeeId)
                    .HasConstraintName("FK__oil__employeeId__55AC415D");

                entity.HasOne(d => d.Eng)
                    .WithMany(p => p.Oil)
                    .HasForeignKey(d => d.EngId)
                    .OnDelete(DeleteBehavior.ClientSetNull)
                    .HasConstraintName("FK__oil__eng");

                entity.HasOne(d => d.OilType)
                    .WithMany(p => p.Oil)
                    .HasForeignKey(d => d.OilTypeId)
                    .OnDelete(DeleteBehavior.ClientSetNull)
                    .HasConstraintName("FK__oil__oilType");

                entity.HasOne(d => d.TestRecord)
                    .WithMany(p => p.Oil)
                    .HasForeignKey(d => d.TestRecordId)
                    .HasConstraintName("FK__oil__testRecord");
            });

            modelBuilder.Entity<OilMeas>(entity =>
            {
                entity.ToTable("oilMeas");

                entity.Property(e => e.OilMeasId).HasColumnName("oilMeasId");

                entity.Property(e => e.Ag).HasColumnType("decimal(10, 5)");

                entity.Property(e => e.Al).HasColumnType("decimal(10, 5)");

                entity.Property(e => e.B).HasColumnType("decimal(10, 5)");

                entity.Property(e => e.Ba).HasColumnType("decimal(10, 5)");

                entity.Property(e => e.C).HasColumnType("decimal(10, 5)");

                entity.Property(e => e.Ca).HasColumnType("decimal(10, 5)");

                entity.Property(e => e.Cr).HasColumnType("decimal(10, 5)");

                entity.Property(e => e.Cu).HasColumnType("decimal(10, 5)");

                entity.Property(e => e.EmployeeId).HasColumnName("employeeId");

                entity.Property(e => e.Fe).HasColumnType("decimal(10, 5)");

                entity.Property(e => e.H).HasColumnType("decimal(10, 5)");

                entity.Property(e => e.K).HasColumnType("decimal(10, 5)");

                entity.Property(e => e.Li).HasColumnType("decimal(10, 5)");

                entity.Property(e => e.Mg).HasColumnType("decimal(10, 5)");

                entity.Property(e => e.Mn).HasColumnType("decimal(10, 5)");

                entity.Property(e => e.Mo).HasColumnType("decimal(10, 5)");

                entity.Property(e => e.Na).HasColumnType("decimal(10, 5)");

                entity.Property(e => e.Ni).HasColumnType("decimal(10, 5)");

                entity.Property(e => e.OilId).HasColumnName("oilId");

                entity.Property(e => e.OilMeasCellHours)
                    .HasColumnName("oilMeasCellHours")
                    .HasColumnType("decimal(18, 2)");

                entity.Property(e => e.OilMeasNo).HasColumnName("oilMeasNo");

                entity.Property(e => e.OilMeasTestNo).HasColumnName("oilMeasTestNo");

                entity.Property(e => e.OilMeasTimeTaken)
                    .HasColumnName("oilMeasTimeTaken")
                    .HasColumnType("decimal(4, 1)");

                entity.Property(e => e.OilMeasType)
                    .IsRequired()
                    .HasColumnName("oilMeasType")
                    .HasMaxLength(50)
                    .IsUnicode(false);

                entity.Property(e => e.OilMeasUpdated)
                    .HasColumnName("oilMeasUpdated")
                    .HasColumnType("smalldatetime")
                    .HasDefaultValueSql("(getdate())");

                entity.Property(e => e.P).HasColumnType("decimal(10, 5)");

                entity.Property(e => e.Pb).HasColumnType("decimal(10, 5)");

                entity.Property(e => e.Sb)
                    .HasColumnName("SB")
                    .HasColumnType("decimal(10, 5)");

                entity.Property(e => e.Si).HasColumnType("decimal(10, 5)");

                entity.Property(e => e.Sn).HasColumnType("decimal(10, 5)");

                entity.Property(e => e.TestRecordId).HasColumnName("testRecordId");

                entity.Property(e => e.Ti).HasColumnType("decimal(10, 5)");

                entity.Property(e => e.V).HasColumnType("decimal(10, 5)");

                entity.Property(e => e.Zn).HasColumnType("decimal(10, 5)");

                entity.HasOne(d => d.Employee)
                    .WithMany(p => p.OilMeas)
                    .HasForeignKey(d => d.EmployeeId)
                    .OnDelete(DeleteBehavior.ClientSetNull)
                    .HasConstraintName("FK__oilMeas__employe__3FBD003E");

                entity.HasOne(d => d.Oil)
                    .WithMany(p => p.OilMeas)
                    .HasForeignKey(d => d.OilId)
                    .OnDelete(DeleteBehavior.ClientSetNull)
                    .HasConstraintName("FK_oilMeas_oil");

                entity.HasOne(d => d.TestRecord)
                    .WithMany(p => p.OilMeas)
                    .HasForeignKey(d => d.TestRecordId)
                    .OnDelete(DeleteBehavior.ClientSetNull)
                    .HasConstraintName("FK__oilMeas__testRecord");
            });

            modelBuilder.Entity<OilType>(entity =>
            {
                entity.ToTable("oilType");

                entity.Property(e => e.OilTypeId).HasColumnName("oilTypeId");

                entity.Property(e => e.DataSheet).HasColumnName("dataSheet");

                entity.Property(e => e.DataSheetName)
                    .HasColumnName("dataSheetName")
                    .IsUnicode(false);

                entity.Property(e => e.OilGrade)
                    .HasColumnName("oilGrade")
                    .HasMaxLength(50)
                    .IsUnicode(false);

                entity.Property(e => e.OilManufacturer)
                    .HasColumnName("oilManufacturer")
                    .HasMaxLength(50)
                    .IsUnicode(false);

                entity.Property(e => e.OilRange)
                    .HasColumnName("oilRange")
                    .HasMaxLength(50)
                    .IsUnicode(false);
            });

            modelBuilder.Entity<Piston>(entity =>
            {
                entity.ToTable("piston");

                entity.Property(e => e.PistonId).HasColumnName("pistonId");

                entity.Property(e => e.PistonAdded)
                    .HasColumnName("pistonAdded")
                    .HasColumnType("smalldatetime")
                    .HasDefaultValueSql("(getdate())");

                entity.Property(e => e.PistonSn)
                    .HasColumnName("pistonSn")
                    .HasMaxLength(50)
                    .IsUnicode(false);

                entity.Property(e => e.PistonTypeId).HasColumnName("pistonTypeId");

                entity.HasOne(d => d.PistonType)
                    .WithMany(p => p.Piston)
                    .HasForeignKey(d => d.PistonTypeId)
                    .HasConstraintName("FK_piston_pistonType");
            });

            modelBuilder.Entity<PistonConfig>(entity =>
            {
                entity.ToTable("pistonConfig");

                entity.Property(e => e.PistonConfigId).HasColumnName("pistonConfigId");

                entity.Property(e => e.EngId).HasColumnName("engId");

                entity.Property(e => e.PistonConfigUpdated)
                    .HasColumnName("pistonConfigUpdated")
                    .HasColumnType("smalldatetime")
                    .HasDefaultValueSql("(getdate())");

                entity.Property(e => e.PistonId1).HasColumnName("pistonId1");

                entity.Property(e => e.PistonId10).HasColumnName("pistonId10");

                entity.Property(e => e.PistonId11).HasColumnName("pistonId11");

                entity.Property(e => e.PistonId12).HasColumnName("pistonId12");

                entity.Property(e => e.PistonId2).HasColumnName("pistonId2");

                entity.Property(e => e.PistonId3).HasColumnName("pistonId3");

                entity.Property(e => e.PistonId4).HasColumnName("pistonId4");

                entity.Property(e => e.PistonId5).HasColumnName("pistonId5");

                entity.Property(e => e.PistonId6).HasColumnName("pistonId6");

                entity.Property(e => e.PistonId7).HasColumnName("pistonId7");

                entity.Property(e => e.PistonId8).HasColumnName("pistonId8");

                entity.Property(e => e.PistonId9).HasColumnName("pistonId9");

                entity.Property(e => e.PistonLoc1)
                    .HasColumnName("pistonLoc1")
                    .HasMaxLength(50)
                    .IsUnicode(false);

                entity.Property(e => e.PistonLoc10)
                    .HasColumnName("pistonLoc10")
                    .HasMaxLength(50)
                    .IsUnicode(false);

                entity.Property(e => e.PistonLoc11)
                    .HasColumnName("pistonLoc11")
                    .HasMaxLength(50)
                    .IsUnicode(false);

                entity.Property(e => e.PistonLoc12)
                    .HasColumnName("pistonLoc12")
                    .HasMaxLength(50)
                    .IsUnicode(false);

                entity.Property(e => e.PistonLoc2)
                    .HasColumnName("pistonLoc2")
                    .HasMaxLength(50)
                    .IsUnicode(false);

                entity.Property(e => e.PistonLoc3)
                    .HasColumnName("pistonLoc3")
                    .HasMaxLength(50)
                    .IsUnicode(false);

                entity.Property(e => e.PistonLoc4)
                    .HasColumnName("pistonLoc4")
                    .HasMaxLength(50)
                    .IsUnicode(false);

                entity.Property(e => e.PistonLoc5)
                    .HasColumnName("pistonLoc5")
                    .HasMaxLength(50)
                    .IsUnicode(false);

                entity.Property(e => e.PistonLoc6)
                    .HasColumnName("pistonLoc6")
                    .HasMaxLength(50)
                    .IsUnicode(false);

                entity.Property(e => e.PistonLoc7)
                    .HasColumnName("pistonLoc7")
                    .HasMaxLength(50)
                    .IsUnicode(false);

                entity.Property(e => e.PistonLoc8)
                    .HasColumnName("pistonLoc8")
                    .HasMaxLength(50)
                    .IsUnicode(false);

                entity.Property(e => e.PistonLoc9)
                    .HasColumnName("pistonLoc9")
                    .HasMaxLength(50)
                    .IsUnicode(false);

                entity.HasOne(d => d.Eng)
                    .WithMany(p => p.PistonConfig)
                    .HasForeignKey(d => d.EngId)
                    .OnDelete(DeleteBehavior.ClientSetNull)
                    .HasConstraintName("FK_pistonConfig_eng");

                entity.HasOne(d => d.PistonId1Navigation)
                    .WithMany(p => p.PistonConfigPistonId1Navigation)
                    .HasForeignKey(d => d.PistonId1)
                    .HasConstraintName("FK_pistonConfig_piston");

                entity.HasOne(d => d.PistonId10Navigation)
                    .WithMany(p => p.PistonConfigPistonId10Navigation)
                    .HasForeignKey(d => d.PistonId10)
                    .HasConstraintName("FK_pistonConfig_piston9");

                entity.HasOne(d => d.PistonId11Navigation)
                    .WithMany(p => p.PistonConfigPistonId11Navigation)
                    .HasForeignKey(d => d.PistonId11)
                    .HasConstraintName("FK_pistonConfig_piston10");

                entity.HasOne(d => d.PistonId12Navigation)
                    .WithMany(p => p.PistonConfigPistonId12Navigation)
                    .HasForeignKey(d => d.PistonId12)
                    .HasConstraintName("FK_pistonConfig_piston11");

                entity.HasOne(d => d.PistonId2Navigation)
                    .WithMany(p => p.PistonConfigPistonId2Navigation)
                    .HasForeignKey(d => d.PistonId2)
                    .HasConstraintName("FK_pistonConfig_piston1");

                entity.HasOne(d => d.PistonId3Navigation)
                    .WithMany(p => p.PistonConfigPistonId3Navigation)
                    .HasForeignKey(d => d.PistonId3)
                    .HasConstraintName("FK_pistonConfig_piston2");

                entity.HasOne(d => d.PistonId4Navigation)
                    .WithMany(p => p.PistonConfigPistonId4Navigation)
                    .HasForeignKey(d => d.PistonId4)
                    .HasConstraintName("FK_pistonConfig_piston3");

                entity.HasOne(d => d.PistonId5Navigation)
                    .WithMany(p => p.PistonConfigPistonId5Navigation)
                    .HasForeignKey(d => d.PistonId5)
                    .HasConstraintName("FK_pistonConfig_piston4");

                entity.HasOne(d => d.PistonId6Navigation)
                    .WithMany(p => p.PistonConfigPistonId6Navigation)
                    .HasForeignKey(d => d.PistonId6)
                    .HasConstraintName("FK_pistonConfig_piston5");

                entity.HasOne(d => d.PistonId7Navigation)
                    .WithMany(p => p.PistonConfigPistonId7Navigation)
                    .HasForeignKey(d => d.PistonId7)
                    .HasConstraintName("FK_pistonConfig_piston6");

                entity.HasOne(d => d.PistonId8Navigation)
                    .WithMany(p => p.PistonConfigPistonId8Navigation)
                    .HasForeignKey(d => d.PistonId8)
                    .HasConstraintName("FK_pistonConfig_piston7");

                entity.HasOne(d => d.PistonId9Navigation)
                    .WithMany(p => p.PistonConfigPistonId9Navigation)
                    .HasForeignKey(d => d.PistonId9)
                    .HasConstraintName("FK_pistonConfig_piston8");
            });

            modelBuilder.Entity<PistonMeas>(entity =>
            {
                entity.ToTable("pistonMeas");

                entity.Property(e => e.PistonMeasId).HasColumnName("pistonMeasId");

                entity.Property(e => e.ButtGap)
                    .HasColumnName("buttGap")
                    .HasColumnType("decimal(6, 2)");

                entity.Property(e => e.CreviceVol)
                    .HasColumnName("creviceVol")
                    .HasColumnType("decimal(6, 2)");

                entity.Property(e => e.CylNum).HasColumnName("cylNum");

                entity.Property(e => e.CylVol)
                    .HasColumnName("cylVol")
                    .HasColumnType("decimal(6, 3)");

                entity.Property(e => e.PistonId).HasColumnName("pistonId");

                entity.Property(e => e.PistonMeasured)
                    .HasColumnName("pistonMeasured")
                    .HasColumnType("smalldatetime")
                    .HasDefaultValueSql("(getdate())");

                entity.Property(e => e.RingGap)
                    .HasColumnName("ringGap")
                    .HasColumnType("decimal(6, 3)");

                entity.HasOne(d => d.Piston)
                    .WithMany(p => p.PistonMeas)
                    .HasForeignKey(d => d.PistonId)
                    .OnDelete(DeleteBehavior.ClientSetNull)
                    .HasConstraintName("FK_pistonMeas_piston");
            });

            modelBuilder.Entity<PistonType>(entity =>
            {
                entity.ToTable("pistonType");

                entity.Property(e => e.PistonTypeId).HasColumnName("pistonTypeId");

                entity.Property(e => e.ManufacturerId).HasColumnName("manufacturerId");

                entity.Property(e => e.PistonPartNo)
                    .IsRequired()
                    .HasColumnName("pistonPartNo")
                    .HasMaxLength(50)
                    .IsUnicode(false);

                entity.Property(e => e.PistonTypeDesc)
                    .HasColumnName("pistonTypeDesc")
                    .HasMaxLength(50)
                    .IsUnicode(false);

                entity.HasOne(d => d.Manufacturer)
                    .WithMany(p => p.PistonType)
                    .HasForeignKey(d => d.ManufacturerId)
                    .OnDelete(DeleteBehavior.ClientSetNull)
                    .HasConstraintName("FK__pistonType__manufacturer");
            });

            modelBuilder.Entity<Project>(entity =>
            {
                entity.ToTable("project");

                entity.Property(e => e.ProjectId).HasColumnName("projectId");

                entity.Property(e => e.Customer)
                    .IsRequired()
                    .HasColumnName("customer")
                    .HasMaxLength(50)
                    .IsUnicode(false);

                entity.Property(e => e.EngineType)
                    .HasColumnName("engineType")
                    .HasMaxLength(50)
                    .IsUnicode(false);

                entity.Property(e => e.ProjectCode)
                    .IsRequired()
                    .HasColumnName("projectCode")
                    .HasMaxLength(50)
                    .IsUnicode(false);

                entity.Property(e => e.ProjectStartDate)
                    .HasColumnName("projectStartDate")
                    .HasColumnType("smalldatetime");
            });

            modelBuilder.Entity<ServiceMessage>(entity =>
            {
                entity.ToTable("serviceMessage");

                entity.Property(e => e.ServiceMessageId).HasColumnName("serviceMessageId");

                entity.Property(e => e.EmployeeId).HasColumnName("employeeId");

                entity.Property(e => e.ServiceMessage1)
                    .IsRequired()
                    .HasColumnName("serviceMessage")
                    .IsUnicode(false);

                entity.Property(e => e.ServiceMessageTitle)
                    .IsRequired()
                    .HasColumnName("serviceMessageTitle")
                    .IsUnicode(false);

                entity.Property(e => e.ServiceMessageUpdated)
                    .HasColumnName("serviceMessageUpdated")
                    .HasColumnType("smalldatetime")
                    .HasDefaultValueSql("(getdate())");

                entity.HasOne(d => d.Employee)
                    .WithMany(p => p.ServiceMessage)
                    .HasForeignKey(d => d.EmployeeId)
                    .OnDelete(DeleteBehavior.ClientSetNull)
                    .HasConstraintName("FK__serviceMe__emplo__5E41875E");
            });

            modelBuilder.Entity<Tank>(entity =>
            {
                entity.ToTable("tank");

                entity.Property(e => e.TankId).HasColumnName("tankId");

                entity.Property(e => e.FuelUpdated)
                    .HasColumnName("fuelUpdated")
                    .HasColumnType("smalldatetime")
                    .HasDefaultValueSql("(getdate())");

                entity.Property(e => e.LocationTypeId).HasColumnName("locationTypeId");

                entity.Property(e => e.TankTypeId).HasColumnName("tankTypeId");

                entity.HasOne(d => d.LocationType)
                    .WithMany(p => p.Tank)
                    .HasForeignKey(d => d.LocationTypeId)
                    .OnDelete(DeleteBehavior.ClientSetNull)
                    .HasConstraintName("FK_tank_locationType");

                entity.HasOne(d => d.TankType)
                    .WithMany(p => p.Tank)
                    .HasForeignKey(d => d.TankTypeId)
                    .HasConstraintName("FK_tank_tankType");
            });

            modelBuilder.Entity<TankMeas>(entity =>
            {
                entity.HasKey(e => e.SampleId)
                    .HasName("PK_fuelMeas_1");

                entity.ToTable("tankMeas");

                entity.Property(e => e.SampleId).HasColumnName("sampleId");

                entity.Property(e => e.Carbon).HasColumnName("carbon");

                entity.Property(e => e.Density).HasColumnName("density");

                entity.Property(e => e.DropDate)
                    .HasColumnName("dropDate")
                    .HasColumnType("smalldatetime");

                entity.Property(e => e.Ethanol).HasMaxLength(255);

                entity.Property(e => e.FinalBoilingPoint).HasColumnName("finalBoilingPoint");

                entity.Property(e => e.GrossCalValue).HasColumnName("grossCalValue");

                entity.Property(e => e.Hydrogen).HasColumnName("hydrogen");

                entity.Property(e => e.InitialBoilingPoint).HasColumnName("initialBoilingPoint");

                entity.Property(e => e.Loss).HasColumnName("loss");

                entity.Property(e => e.Mon).HasColumnName("mon");

                entity.Property(e => e.NetCalValue).HasColumnName("netCalValue");

                entity.Property(e => e.Nitrogen).HasMaxLength(255);

                entity.Property(e => e.NominalGrade)
                    .HasColumnName("nominalGrade")
                    .HasMaxLength(255);

                entity.Property(e => e.OxySubcontracted).HasColumnName("oxySubcontracted");

                entity.Property(e => e.Recovery).HasColumnName("recovery");

                entity.Property(e => e.Residue).HasColumnName("residue");

                entity.Property(e => e.Ron).HasColumnName("ron");

                entity.Property(e => e.SampleDate)
                    .HasColumnName("sampleDate")
                    .HasColumnType("smalldatetime");

                entity.Property(e => e.SulphurContent)
                    .HasColumnName("sulphurContent")
                    .HasMaxLength(255);

                entity.Property(e => e.TankTypeId).HasColumnName("tankTypeId");

                entity.Property(e => e.VapEvapPercent100Deg).HasColumnName("vapEvapPercent100Deg");

                entity.Property(e => e.VapEvapPercent150Deg).HasColumnName("vapEvapPercent150Deg");

                entity.Property(e => e.VapEvapPercent180Deg)
                    .HasColumnName("vapEvapPercent180Deg")
                    .HasMaxLength(255);

                entity.Property(e => e.VapEvapPercent70Deg).HasColumnName("vapEvapPercent70Deg");

                entity.Property(e => e.VapRecTemp10).HasColumnName("vapRecTemp10");

                entity.Property(e => e.VapRecTemp20).HasColumnName("vapRecTemp20");

                entity.Property(e => e.VapRecTemp30).HasColumnName("vapRecTemp30");

                entity.Property(e => e.VapRecTemp40).HasColumnName("vapRecTemp40");

                entity.Property(e => e.VapRecTemp50).HasColumnName("vapRecTemp50");

                entity.Property(e => e.VapRecTemp60).HasColumnName("vapRecTemp60");

                entity.Property(e => e.VapRecTemp70).HasColumnName("vapRecTemp70");

                entity.Property(e => e.VapRecTemp80).HasColumnName("vapRecTemp80");

                entity.Property(e => e.VapRecTemp90).HasColumnName("vapRecTemp90");

                entity.HasOne(d => d.TankType)
                    .WithMany(p => p.TankMeas)
                    .HasForeignKey(d => d.TankTypeId)
                    .OnDelete(DeleteBehavior.ClientSetNull)
                    .HasConstraintName("FK_fuelMeas_tankType");
            });

            modelBuilder.Entity<TankType>(entity =>
            {
                entity.ToTable("tankType");

                entity.Property(e => e.TankTypeId).HasColumnName("tankTypeId");

                entity.Property(e => e.TankType1)
                    .IsRequired()
                    .HasColumnName("tankType")
                    .HasMaxLength(10)
                    .IsUnicode(false);
            });

            modelBuilder.Entity<TestRecord>(entity =>
            {
                entity.ToTable("testRecord");

                entity.Property(e => e.TestRecordId).HasColumnName("testRecordId");

                entity.Property(e => e.CellHours)
                    .HasColumnName("cellHours")
                    .HasColumnType("decimal(18, 2)");

                entity.Property(e => e.EmployeeId).HasColumnName("employeeId");

                entity.Property(e => e.EmsCalibration)
                    .HasColumnName("emsCalibration")
                    .IsUnicode(false);

                entity.Property(e => e.EngId).HasColumnName("engId");

                entity.Property(e => e.TestNo).HasColumnName("testNo");

                entity.Property(e => e.TestRecordDesc)
                    .IsRequired()
                    .HasColumnName("testRecordDesc")
                    .IsUnicode(false);

                entity.Property(e => e.TestRecordUpdated)
                    .HasColumnName("testRecordUpdated")
                    .HasColumnType("smalldatetime")
                    .HasDefaultValueSql("(getdate())");

                entity.Property(e => e.TestTitle)
                    .IsRequired()
                    .HasColumnName("testTitle")
                    .IsUnicode(false);

                entity.Property(e => e.WisNo).HasColumnName("wisNo");

                entity.HasOne(d => d.Employee)
                    .WithMany(p => p.TestRecord)
                    .HasForeignKey(d => d.EmployeeId)
                    .OnDelete(DeleteBehavior.ClientSetNull)
                    .HasConstraintName("FK__testRecor__emplo__3EC8DC05");

                entity.HasOne(d => d.Eng)
                    .WithMany(p => p.TestRecord)
                    .HasForeignKey(d => d.EngId)
                    .OnDelete(DeleteBehavior.ClientSetNull)
                    .HasConstraintName("FK_testRecord_eng");
            });

            modelBuilder.Entity<TurbConfig>(entity =>
            {
                entity.ToTable("turbConfig");

                entity.Property(e => e.TurbConfigId).HasColumnName("turbConfigId");

                entity.Property(e => e.EngId).HasColumnName("engId");

                entity.Property(e => e.TurbConfigUpdated)
                    .HasColumnName("turbConfigUpdated")
                    .HasColumnType("smalldatetime")
                    .HasDefaultValueSql("(getdate())");

                entity.Property(e => e.TurbId1).HasColumnName("turbId1");

                entity.Property(e => e.TurbId2).HasColumnName("turbId2");

                entity.Property(e => e.TurbId3).HasColumnName("turbId3");

                entity.Property(e => e.TurbId4).HasColumnName("turbId4");

                entity.Property(e => e.TurbLoc1)
                    .HasColumnName("turbLoc1")
                    .HasMaxLength(50)
                    .IsUnicode(false);

                entity.Property(e => e.TurbLoc2)
                    .HasColumnName("turbLoc2")
                    .HasMaxLength(50)
                    .IsUnicode(false);

                entity.Property(e => e.TurbLoc3)
                    .HasColumnName("turbLoc3")
                    .HasMaxLength(50)
                    .IsUnicode(false);

                entity.Property(e => e.TurbLoc4)
                    .HasColumnName("turbLoc4")
                    .HasMaxLength(50)
                    .IsUnicode(false);

                entity.HasOne(d => d.Eng)
                    .WithMany(p => p.TurbConfig)
                    .HasForeignKey(d => d.EngId)
                    .OnDelete(DeleteBehavior.ClientSetNull)
                    .HasConstraintName("FK_turbConfig_eng");

                entity.HasOne(d => d.TurbId1Navigation)
                    .WithMany(p => p.TurbConfigTurbId1Navigation)
                    .HasForeignKey(d => d.TurbId1)
                    .OnDelete(DeleteBehavior.ClientSetNull)
                    .HasConstraintName("FK__turbConfig__turbo4");

                entity.HasOne(d => d.TurbId2Navigation)
                    .WithMany(p => p.TurbConfigTurbId2Navigation)
                    .HasForeignKey(d => d.TurbId2)
                    .HasConstraintName("FK__turbConfig__turbo1");

                entity.HasOne(d => d.TurbId3Navigation)
                    .WithMany(p => p.TurbConfigTurbId3Navigation)
                    .HasForeignKey(d => d.TurbId3)
                    .HasConstraintName("FK__turbConfig__turbo3");

                entity.HasOne(d => d.TurbId4Navigation)
                    .WithMany(p => p.TurbConfigTurbId4Navigation)
                    .HasForeignKey(d => d.TurbId4)
                    .HasConstraintName("FK__turbConfig__turbo2");
            });

            modelBuilder.Entity<TurbType>(entity =>
            {
                entity.ToTable("turbType");

                entity.Property(e => e.TurbTypeId).HasColumnName("turbTypeId");

                entity.Property(e => e.BoostingTypeId).HasColumnName("boostingTypeId");

                entity.Property(e => e.CustomerPn)
                    .HasColumnName("customerPn")
                    .HasMaxLength(50)
                    .IsUnicode(false);

                entity.Property(e => e.ManufacturerId).HasColumnName("manufacturerId");

                entity.Property(e => e.ManufacturerPn)
                    .HasColumnName("manufacturerPn")
                    .HasMaxLength(50)
                    .IsUnicode(false);

                entity.HasOne(d => d.BoostingType)
                    .WithMany(p => p.TurbType)
                    .HasForeignKey(d => d.BoostingTypeId)
                    .HasConstraintName("FK_turbType_boostingType");

                entity.HasOne(d => d.Manufacturer)
                    .WithMany(p => p.TurbType)
                    .HasForeignKey(d => d.ManufacturerId)
                    .HasConstraintName("FK_turbType_manufacturer");
            });

            modelBuilder.Entity<Turbo>(entity =>
            {
                entity.HasKey(e => e.TurbId);

                entity.ToTable("turbo");

                entity.Property(e => e.TurbId).HasColumnName("turbId");

                entity.Property(e => e.CompMap).HasColumnName("compMap");

                entity.Property(e => e.TurbAdded)
                    .HasColumnName("turbAdded")
                    .HasColumnType("smalldatetime")
                    .HasDefaultValueSql("(getdate())");

                entity.Property(e => e.TurbSn)
                    .HasColumnName("turbSn")
                    .HasMaxLength(50)
                    .IsUnicode(false);

                entity.Property(e => e.TurbTypeId).HasColumnName("turbTypeId");

                entity.HasOne(d => d.TurbType)
                    .WithMany(p => p.Turbo)
                    .HasForeignKey(d => d.TurbTypeId)
                    .HasConstraintName("FK_turbo_turbType");
            });

            modelBuilder.Entity<Wis>(entity =>
            {
                entity.ToTable("wis");

                entity.Property(e => e.WisId).HasColumnName("wisId");

                entity.Property(e => e.EmployeeId).HasColumnName("employeeId");

                entity.Property(e => e.WisGlobName1).HasColumnName("wisGlobName1");

                entity.Property(e => e.WisGlobName10).HasColumnName("wisGlobName10");

                entity.Property(e => e.WisGlobName11).HasColumnName("wisGlobName11");

                entity.Property(e => e.WisGlobName12).HasColumnName("wisGlobName12");

                entity.Property(e => e.WisGlobName13).HasColumnName("wisGlobName13");

                entity.Property(e => e.WisGlobName14).HasColumnName("wisGlobName14");

                entity.Property(e => e.WisGlobName15).HasColumnName("wisGlobName15");

                entity.Property(e => e.WisGlobName16).HasColumnName("wisGlobName16");

                entity.Property(e => e.WisGlobName17).HasColumnName("wisGlobName17");

                entity.Property(e => e.WisGlobName18).HasColumnName("wisGlobName18");

                entity.Property(e => e.WisGlobName19).HasColumnName("wisGlobName19");

                entity.Property(e => e.WisGlobName2).HasColumnName("wisGlobName2");

                entity.Property(e => e.WisGlobName20).HasColumnName("wisGlobName20");

                entity.Property(e => e.WisGlobName3).HasColumnName("wisGlobName3");

                entity.Property(e => e.WisGlobName4).HasColumnName("wisGlobName4");

                entity.Property(e => e.WisGlobName5).HasColumnName("wisGlobName5");

                entity.Property(e => e.WisGlobName6).HasColumnName("wisGlobName6");

                entity.Property(e => e.WisGlobName7).HasColumnName("wisGlobName7");

                entity.Property(e => e.WisGlobName8).HasColumnName("wisGlobName8");

                entity.Property(e => e.WisGlobName9).HasColumnName("wisGlobName9");

                entity.Property(e => e.WisLocName1).HasColumnName("wisLocName1");

                entity.Property(e => e.WisLocName10).HasColumnName("wisLocName10");

                entity.Property(e => e.WisLocName11).HasColumnName("wisLocName11");

                entity.Property(e => e.WisLocName12).HasColumnName("wisLocName12");

                entity.Property(e => e.WisLocName13).HasColumnName("wisLocName13");

                entity.Property(e => e.WisLocName14).HasColumnName("wisLocName14");

                entity.Property(e => e.WisLocName15).HasColumnName("wisLocName15");

                entity.Property(e => e.WisLocName16).HasColumnName("wisLocName16");

                entity.Property(e => e.WisLocName17).HasColumnName("wisLocName17");

                entity.Property(e => e.WisLocName18).HasColumnName("wisLocName18");

                entity.Property(e => e.WisLocName19).HasColumnName("wisLocName19");

                entity.Property(e => e.WisLocName2).HasColumnName("wisLocName2");

                entity.Property(e => e.WisLocName20).HasColumnName("wisLocName20");

                entity.Property(e => e.WisLocName3).HasColumnName("wisLocName3");

                entity.Property(e => e.WisLocName4).HasColumnName("wisLocName4");

                entity.Property(e => e.WisLocName5).HasColumnName("wisLocName5");

                entity.Property(e => e.WisLocName6).HasColumnName("wisLocName6");

                entity.Property(e => e.WisLocName7).HasColumnName("wisLocName7");

                entity.Property(e => e.WisLocName8).HasColumnName("wisLocName8");

                entity.Property(e => e.WisLocName9).HasColumnName("wisLocName9");
            });

            modelBuilder.Entity<WisLocal>(entity =>
            {
                entity.ToTable("wisLocal");

                entity.Property(e => e.WisLocalId).HasColumnName("wisLocalId");

                entity.Property(e => e.WisId).HasColumnName("wisId");

                entity.Property(e => e.WisLocVar1)
                    .HasColumnName("wisLocVar1")
                    .HasColumnType("decimal(18, 4)");

                entity.Property(e => e.WisLocVar10)
                    .HasColumnName("wisLocVar10")
                    .HasColumnType("decimal(18, 4)");

                entity.Property(e => e.WisLocVar11)
                    .HasColumnName("wisLocVar11")
                    .HasColumnType("decimal(18, 4)");

                entity.Property(e => e.WisLocVar12)
                    .HasColumnName("wisLocVar12")
                    .HasColumnType("decimal(18, 4)");

                entity.Property(e => e.WisLocVar13)
                    .HasColumnName("wisLocVar13")
                    .HasColumnType("decimal(18, 4)");

                entity.Property(e => e.WisLocVar14)
                    .HasColumnName("wisLocVar14")
                    .HasColumnType("decimal(18, 4)");

                entity.Property(e => e.WisLocVar15)
                    .HasColumnName("wisLocVar15")
                    .HasColumnType("decimal(18, 4)");

                entity.Property(e => e.WisLocVar16)
                    .HasColumnName("wisLocVar16")
                    .HasColumnType("decimal(18, 4)");

                entity.Property(e => e.WisLocVar17)
                    .HasColumnName("wisLocVar17")
                    .HasColumnType("decimal(18, 4)");

                entity.Property(e => e.WisLocVar18)
                    .HasColumnName("wisLocVar18")
                    .HasColumnType("decimal(18, 4)");

                entity.Property(e => e.WisLocVar19)
                    .HasColumnName("wisLocVar19")
                    .HasColumnType("decimal(18, 4)");

                entity.Property(e => e.WisLocVar2)
                    .HasColumnName("wisLocVar2")
                    .HasColumnType("decimal(18, 4)");

                entity.Property(e => e.WisLocVar20)
                    .HasColumnName("wisLocVar20")
                    .HasColumnType("decimal(18, 4)");

                entity.Property(e => e.WisLocVar3)
                    .HasColumnName("wisLocVar3")
                    .HasColumnType("decimal(18, 4)");

                entity.Property(e => e.WisLocVar4)
                    .HasColumnName("wisLocVar4")
                    .HasColumnType("decimal(18, 4)");

                entity.Property(e => e.WisLocVar5)
                    .HasColumnName("wisLocVar5")
                    .HasColumnType("decimal(18, 4)");

                entity.Property(e => e.WisLocVar6)
                    .HasColumnName("wisLocVar6")
                    .HasColumnType("decimal(18, 4)");

                entity.Property(e => e.WisLocVar7)
                    .HasColumnName("wisLocVar7")
                    .HasColumnType("decimal(18, 4)");

                entity.Property(e => e.WisLocVar8)
                    .HasColumnName("wisLocVar8")
                    .HasColumnType("decimal(18, 4)");

                entity.Property(e => e.WisLocVar9)
                    .HasColumnName("wisLocVar9")
                    .HasColumnType("decimal(18, 4)");

                entity.Property(e => e.WisLogNo).HasColumnName("wisLogNo");

                entity.Property(e => e.WisLogValid)
                    .IsRequired()
                    .HasColumnName("wisLogValid")
                    .HasMaxLength(10)
                    .IsUnicode(false);

                entity.Property(e => e.WisTestNo).HasColumnName("wisTestNo");
            });
        }
    }
}
