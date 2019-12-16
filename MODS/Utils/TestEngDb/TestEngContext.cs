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
        public virtual DbSet<AveFile> AveFile { get; set; }
        public virtual DbSet<BoostingType> BoostingType { get; set; }
        public virtual DbSet<Cam> Cam { get; set; }
        public virtual DbSet<CamConfig> CamConfig { get; set; }
        public virtual DbSet<CamType> CamType { get; set; }
        public virtual DbSet<CellActivity> CellActivity { get; set; }
        public virtual DbSet<CellChangeChannels> CellChangeChannels { get; set; }
        public virtual DbSet<CellChangePid> CellChangePid { get; set; }
        public virtual DbSet<CellChangeType> CellChangeType { get; set; }
        public virtual DbSet<CellChangelog> CellChangelog { get; set; }
        public virtual DbSet<CellChangelogV3> CellChangelogV3 { get; set; }
        public virtual DbSet<CellComponent> CellComponent { get; set; }
        public virtual DbSet<CellItem> CellItem { get; set; }
        public virtual DbSet<CellWorkType> CellWorkType { get; set; }
        public virtual DbSet<ChannelCompatibility> ChannelCompatibility { get; set; }
        public virtual DbSet<ChannelNames> ChannelNames { get; set; }
        public virtual DbSet<ChannelTypes> ChannelTypes { get; set; }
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
        public virtual DbSet<LiveData1> LiveData1 { get; set; }
        public virtual DbSet<LiveDataChannelNames> LiveDataChannelNames { get; set; }
        public virtual DbSet<LocationType> LocationType { get; set; }
        public virtual DbSet<Manufacturer> Manufacturer { get; set; }
        public virtual DbSet<MetaData> MetaData { get; set; }
        public virtual DbSet<NormNames> NormNames { get; set; }
        public virtual DbSet<Oil> Oil { get; set; }
        public virtual DbSet<OilMeas> OilMeas { get; set; }
        public virtual DbSet<OilSample> OilSample { get; set; }
        public virtual DbSet<OilSampleElements> OilSampleElements { get; set; }
        public virtual DbSet<OilType> OilType { get; set; }
        public virtual DbSet<Pid> Pid { get; set; }
        public virtual DbSet<PidSwitch> PidSwitch { get; set; }
        public virtual DbSet<Piston> Piston { get; set; }
        public virtual DbSet<PistonConfig> PistonConfig { get; set; }
        public virtual DbSet<PistonMeas> PistonMeas { get; set; }
        public virtual DbSet<PistonType> PistonType { get; set; }
        public virtual DbSet<Project> Project { get; set; }
        public virtual DbSet<ServiceMessage> ServiceMessage { get; set; }
        public virtual DbSet<Services> Services { get; set; }
        public virtual DbSet<Tank> Tank { get; set; }
        public virtual DbSet<TankMeas> TankMeas { get; set; }
        public virtual DbSet<TankType> TankType { get; set; }
        public virtual DbSet<TestRecord> TestRecord { get; set; }
        public virtual DbSet<TurbConfig> TurbConfig { get; set; }
        public virtual DbSet<TurbType> TurbType { get; set; }
        public virtual DbSet<Turbo> Turbo { get; set; }
        public virtual DbSet<Wis> Wis { get; set; }
        public virtual DbSet<WisLocal> WisLocal { get; set; }
        public virtual DbSet<WorkType> WorkType { get; set; }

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
            modelBuilder.HasAnnotation("ProductVersion", "2.2.6-servicing-10079");

            modelBuilder.Entity<AveData>(entity =>
            {
                entity.ToTable("aveData");

                entity.Property(e => e.AveDataId)
                    .HasColumnName("aveDataId")
                    .ValueGeneratedNever();

                entity.Property(e => e.AveData1)
                    .HasColumnName("aveData")
                    .HasColumnType("decimal(18, 4)");

                entity.Property(e => e.AveDate)
                    .HasColumnName("aveDate")
                    .HasColumnType("date");

                entity.Property(e => e.AveFileId).HasColumnName("aveFileId");

                entity.Property(e => e.AveTime).HasColumnName("aveTime");

                entity.Property(e => e.ChannelNameId).HasColumnName("channelNameId");

                entity.HasOne(d => d.AveFile)
                    .WithMany(p => p.AveData)
                    .HasForeignKey(d => d.AveFileId)
                    .OnDelete(DeleteBehavior.ClientSetNull)
                    .HasConstraintName("FK_aveData_aveFile");
            });

            modelBuilder.Entity<AveFile>(entity =>
            {
                entity.ToTable("aveFile");

                entity.Property(e => e.AveFileId).HasColumnName("aveFileId");

                entity.Property(e => e.AveFileName)
                    .IsRequired()
                    .HasColumnName("aveFileName")
                    .IsUnicode(false);

                entity.Property(e => e.AveFileTime)
                    .HasColumnName("aveFileTime")
                    .HasColumnType("smalldatetime");

                entity.Property(e => e.LocationTypeId).HasColumnName("locationTypeId");

                entity.Property(e => e.Md5Hash)
                    .IsRequired()
                    .HasColumnName("md5Hash")
                    .HasMaxLength(50)
                    .IsUnicode(false);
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

            modelBuilder.Entity<CellActivity>(entity =>
            {
                entity.ToTable("cellActivity");

                entity.Property(e => e.CellActivityId).HasColumnName("cellActivityId");

                entity.Property(e => e.CellActivity1)
                    .IsRequired()
                    .HasColumnName("cellActivity")
                    .HasMaxLength(50);
            });

            modelBuilder.Entity<CellChangeChannels>(entity =>
            {
                entity.ToTable("cellChangeChannels");

                entity.Property(e => e.CellChangeChannelsId).HasColumnName("cellChangeChannelsId");

                entity.Property(e => e.ChannelCompatibilityId).HasColumnName("channelCompatibilityId");

                entity.Property(e => e.ChannelNameId).HasColumnName("channelNameId");

                entity.Property(e => e.ChannelNumber).HasColumnName("channelNumber");

                entity.Property(e => e.ChannelTypesId).HasColumnName("channelTypesId");

                entity.Property(e => e.NormNameId).HasColumnName("normNameId");

                entity.Property(e => e.Updated)
                    .HasColumnName("updated")
                    .HasColumnType("smalldatetime");

                entity.HasOne(d => d.ChannelCompatibility)
                    .WithMany(p => p.CellChangeChannels)
                    .HasForeignKey(d => d.ChannelCompatibilityId)
                    .HasConstraintName("FK_channels_channelCompatibility");

                entity.HasOne(d => d.ChannelName)
                    .WithMany(p => p.CellChangeChannels)
                    .HasForeignKey(d => d.ChannelNameId)
                    .HasConstraintName("FK_cellChangeChannels_channelNames");

                entity.HasOne(d => d.ChannelTypes)
                    .WithMany(p => p.CellChangeChannels)
                    .HasForeignKey(d => d.ChannelTypesId)
                    .HasConstraintName("FK_channels_channelTypes");

                entity.HasOne(d => d.NormName)
                    .WithMany(p => p.CellChangeChannels)
                    .HasForeignKey(d => d.NormNameId)
                    .HasConstraintName("FK_cellChangeChannels_normNames");
            });

            modelBuilder.Entity<CellChangePid>(entity =>
            {
                entity.ToTable("cellChangePID");

                entity.Property(e => e.CellChangePidid).HasColumnName("cellChangePIDId");

                entity.Property(e => e.Derivative)
                    .HasColumnName("derivative")
                    .HasColumnType("decimal(18, 5)");

                entity.Property(e => e.DerivativeT)
                    .HasColumnName("derivativeT")
                    .HasColumnType("decimal(18, 5)");

                entity.Property(e => e.Integral)
                    .HasColumnName("integral")
                    .HasColumnType("decimal(18, 5)");

                entity.Property(e => e.PidDswitchId).HasColumnName("pidDSwitchId");

                entity.Property(e => e.PidPswitchId).HasColumnName("pidPSwitchId");

                entity.Property(e => e.Proportional)
                    .HasColumnName("proportional")
                    .HasColumnType("decimal(18, 5)");

                entity.Property(e => e.XMax1)
                    .HasColumnName("xMax1")
                    .HasColumnType("decimal(18, 5)");

                entity.Property(e => e.XMax2)
                    .HasColumnName("xMax2")
                    .HasColumnType("decimal(18, 5)");

                entity.Property(e => e.XMin1)
                    .HasColumnName("xMin1")
                    .HasColumnType("decimal(18, 5)");

                entity.Property(e => e.XMin2)
                    .HasColumnName("xMin2")
                    .HasColumnType("decimal(18, 5)");

                entity.Property(e => e.YMax1)
                    .HasColumnName("yMax1")
                    .HasColumnType("decimal(18, 5)");

                entity.Property(e => e.YMax2)
                    .HasColumnName("yMax2")
                    .HasColumnType("decimal(18, 5)");

                entity.Property(e => e.YMin1)
                    .HasColumnName("yMin1")
                    .HasColumnType("decimal(18, 5)");

                entity.Property(e => e.YMin2)
                    .HasColumnName("yMin2")
                    .HasColumnType("decimal(18, 5)");

                entity.HasOne(d => d.PidDswitch)
                    .WithMany(p => p.CellChangePidPidDswitch)
                    .HasForeignKey(d => d.PidDswitchId)
                    .HasConstraintName("FK_cellChangePID_pidSwitch1");

                entity.HasOne(d => d.PidPswitch)
                    .WithMany(p => p.CellChangePidPidPswitch)
                    .HasForeignKey(d => d.PidPswitchId)
                    .HasConstraintName("FK_cellChangePID_pidSwitch");
            });

            modelBuilder.Entity<CellChangeType>(entity =>
            {
                entity.ToTable("cellChangeType");

                entity.Property(e => e.CellChangeTypeId).HasColumnName("cellChangeTypeId");

                entity.Property(e => e.CellChangeType1)
                    .IsRequired()
                    .HasColumnName("cellChangeType")
                    .HasMaxLength(30);
            });

            modelBuilder.Entity<CellChangelog>(entity =>
            {
                entity.ToTable("cellChangelog");

                entity.Property(e => e.CellChangelogId).HasColumnName("cellChangelogId");

                entity.Property(e => e.CellActivityId).HasColumnName("cellActivityId");

                entity.Property(e => e.CellChangeChannelsId).HasColumnName("cellChangeChannelsId");

                entity.Property(e => e.CellChangePidid).HasColumnName("cellChangePIDId");

                entity.Property(e => e.CellComponentId).HasColumnName("cellComponentId");

                entity.Property(e => e.CellWorkTypeId).HasColumnName("cellWorkTypeId");

                entity.Property(e => e.Description).HasColumnName("description");

                entity.Property(e => e.EmployeeId).HasColumnName("employeeId");

                entity.Property(e => e.LocationTypeId).HasColumnName("locationTypeId");

                entity.Property(e => e.Time)
                    .HasColumnName("time")
                    .HasColumnType("smalldatetime");

                entity.HasOne(d => d.CellActivity)
                    .WithMany(p => p.CellChangelog)
                    .HasForeignKey(d => d.CellActivityId)
                    .HasConstraintName("FK_cellChangelog_cellActivity");

                entity.HasOne(d => d.CellChangePid)
                    .WithMany(p => p.CellChangelog)
                    .HasForeignKey(d => d.CellChangePidid)
                    .HasConstraintName("FK_cellChangelog_pid");

                entity.HasOne(d => d.CellComponent)
                    .WithMany(p => p.CellChangelog)
                    .HasForeignKey(d => d.CellComponentId)
                    .HasConstraintName("FK_cellChangelog_cellItem");

                entity.HasOne(d => d.CellWorkType)
                    .WithMany(p => p.CellChangelog)
                    .HasForeignKey(d => d.CellWorkTypeId)
                    .HasConstraintName("FK_cellChangelog_workType");

                entity.HasOne(d => d.Employee)
                    .WithMany(p => p.CellChangelog)
                    .HasForeignKey(d => d.EmployeeId)
                    .HasConstraintName("FK_cellChangelog_employees");

                entity.HasOne(d => d.LocationType)
                    .WithMany(p => p.CellChangelog)
                    .HasForeignKey(d => d.LocationTypeId)
                    .HasConstraintName("FK_cellChangelog_locationType");
            });

            modelBuilder.Entity<CellChangelogV3>(entity =>
            {
                entity.HasKey(e => e.CellChangelogId)
                    .HasName("PK_cellChangelogv3");

                entity.ToTable("cellChangelog_v3");

                entity.Property(e => e.CellChangelogId).HasColumnName("cellChangelogId");

                entity.Property(e => e.CellActivityId).HasColumnName("cellActivityId");

                entity.Property(e => e.CellChangeChannelsId).HasColumnName("cellChangeChannelsId");

                entity.Property(e => e.CellChangePidid).HasColumnName("cellChangePIDId");

                entity.Property(e => e.CellComponentId).HasColumnName("cellComponentId");

                entity.Property(e => e.CellWorkTypeId).HasColumnName("cellWorkTypeId");

                entity.Property(e => e.Description).HasColumnName("description");

                entity.Property(e => e.EmployeeId).HasColumnName("employeeId");

                entity.Property(e => e.LocationTypeId).HasColumnName("locationTypeId");

                entity.Property(e => e.Time)
                    .HasColumnName("time")
                    .HasColumnType("smalldatetime");

                entity.HasOne(d => d.CellActivity)
                    .WithMany(p => p.CellChangelogV3)
                    .HasForeignKey(d => d.CellActivityId)
                    .HasConstraintName("FK_cellChangelog_v3_cellActivity");

                entity.HasOne(d => d.CellChangeChannels)
                    .WithMany(p => p.CellChangelogV3)
                    .HasForeignKey(d => d.CellChangeChannelsId)
                    .HasConstraintName("FK_cellChangelog_v3_cellChangeChannels");

                entity.HasOne(d => d.CellChangePid)
                    .WithMany(p => p.CellChangelogV3)
                    .HasForeignKey(d => d.CellChangePidid)
                    .HasConstraintName("FK_cellChangelog_v3_cellChangePID");

                entity.HasOne(d => d.CellComponent)
                    .WithMany(p => p.CellChangelogV3)
                    .HasForeignKey(d => d.CellComponentId)
                    .HasConstraintName("FK_cellChangelog_v3_cellComponent");

                entity.HasOne(d => d.CellWorkType)
                    .WithMany(p => p.CellChangelogV3)
                    .HasForeignKey(d => d.CellWorkTypeId)
                    .HasConstraintName("FK_cellChangelog_v3_cellWorkType");

                entity.HasOne(d => d.CellWorkTypeNavigation)
                    .WithMany(p => p.CellChangelogV3)
                    .HasForeignKey(d => d.CellWorkTypeId)
                    .HasConstraintName("FK_cellChangelog_v3_workType");

                entity.HasOne(d => d.Employee)
                    .WithMany(p => p.CellChangelogV3)
                    .HasForeignKey(d => d.EmployeeId)
                    .HasConstraintName("FK_cellChangelog_v3_employees");

                entity.HasOne(d => d.LocationType)
                    .WithMany(p => p.CellChangelogV3)
                    .HasForeignKey(d => d.LocationTypeId)
                    .HasConstraintName("FK_cellChangelog_v3_locationType");
            });

            modelBuilder.Entity<CellComponent>(entity =>
            {
                entity.ToTable("cellComponent");

                entity.Property(e => e.CellComponentId).HasColumnName("cellComponentId");

                entity.Property(e => e.CellComponent1)
                    .IsRequired()
                    .HasColumnName("cellComponent")
                    .HasMaxLength(50);

                entity.Property(e => e.CellWorkTypeId).HasColumnName("cellWorkTypeId");
            });

            modelBuilder.Entity<CellItem>(entity =>
            {
                entity.ToTable("cellItem");

                entity.Property(e => e.CellItemId).HasColumnName("cellItemId");

                entity.Property(e => e.CellItem1)
                    .IsRequired()
                    .HasColumnName("cellItem")
                    .HasMaxLength(50);

                entity.Property(e => e.WorkTypeId).HasColumnName("workTypeId");

                entity.HasOne(d => d.WorkType)
                    .WithMany(p => p.CellItem)
                    .HasForeignKey(d => d.WorkTypeId)
                    .OnDelete(DeleteBehavior.ClientSetNull)
                    .HasConstraintName("FK_cellItem_workType");
            });

            modelBuilder.Entity<CellWorkType>(entity =>
            {
                entity.ToTable("cellWorkType");

                entity.Property(e => e.CellWorkTypeId).HasColumnName("cellWorkTypeId");

                entity.Property(e => e.CellWorkType1)
                    .IsRequired()
                    .HasColumnName("cellWorkType")
                    .HasMaxLength(50);
            });

            modelBuilder.Entity<ChannelCompatibility>(entity =>
            {
                entity.ToTable("channelCompatibility");

                entity.Property(e => e.ChannelCompatibilityId).HasColumnName("channelCompatibilityId");

                entity.Property(e => e.IsCadet).HasColumnName("isCadet");

                entity.Property(e => e.IsDsg).HasColumnName("isDSG");

                entity.Property(e => e.IsPuma).HasColumnName("isPUMA");
            });

            modelBuilder.Entity<ChannelNames>(entity =>
            {
                entity.HasKey(e => e.ChannelNameId);

                entity.ToTable("channelNames");

                entity.Property(e => e.ChannelNameId).HasColumnName("channelNameId");

                entity.Property(e => e.ChannelName)
                    .IsRequired()
                    .HasColumnName("channelName")
                    .HasMaxLength(50)
                    .IsUnicode(false);

                entity.Property(e => e.Updated)
                    .HasColumnName("updated")
                    .HasColumnType("smalldatetime");
            });

            modelBuilder.Entity<ChannelTypes>(entity =>
            {
                entity.ToTable("channelTypes");

                entity.HasIndex(e => e.ChannelTypes1)
                    .HasName("UQ__channelT__A263381CC67FE518")
                    .IsUnique();

                entity.Property(e => e.ChannelTypesId).HasColumnName("channelTypesId");

                entity.Property(e => e.ChannelTypes1)
                    .IsRequired()
                    .HasColumnName("channelTypes")
                    .HasMaxLength(30);

                entity.Property(e => e.InputOutput).HasColumnName("inputOutput");
            });

            modelBuilder.Entity<Coolant>(entity =>
            {
                entity.ToTable("coolant");

                entity.Property(e => e.CoolantId).HasColumnName("coolantId");

                entity.Property(e => e.CoolantQuantity)
                    .HasColumnName("coolantQuantity")
                    .HasColumnType("decimal(6, 2)");

                entity.Property(e => e.CoolantTypeId).HasColumnName("coolantTypeId");

                entity.Property(e => e.CoolantUpdated)
                    .HasColumnName("coolantUpdated")
                    .HasColumnType("smalldatetime")
                    .HasDefaultValueSql("(getdate())");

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

                entity.Property(e => e.DynoServiced)
                    .HasColumnName("dynoServiced")
                    .HasColumnType("smalldatetime");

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
                    .HasDefaultValueSql("(dateadd(day,(1),getdate()))");

                entity.Property(e => e.Hash)
                    .IsRequired()
                    .HasColumnName("hash")
                    .HasMaxLength(64)
                    .IsUnicode(false);

                entity.HasOne(d => d.Employee)
                    .WithMany(p => p.EmployeePasswordResets)
                    .HasForeignKey(d => d.EmployeeId)
                    .OnDelete(DeleteBehavior.ClientSetNull)
                    .HasConstraintName("FK__employeePasswordResets_employees");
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
                    .HasMaxLength(64);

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
                    .IsRequired()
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

                entity.Property(e => e.AfrStoich)
                    .HasColumnName("afrStoich")
                    .HasColumnType("decimal(4, 2)");

                entity.Property(e => e.AfrStoichOxy)
                    .HasColumnName("afrStoichOxy")
                    .HasColumnType("decimal(4, 2)");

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

                entity.Property(e => e.HcRatio)
                    .HasColumnName("hcRatio")
                    .HasColumnType("decimal(4, 3)");

                entity.Property(e => e.Hpluscpluso)
                    .HasColumnName("hpluscpluso")
                    .HasColumnType("decimal(5, 2)");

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

                entity.Property(e => e.OcRatio)
                    .HasColumnName("ocRatio")
                    .HasColumnType("decimal(6, 5)");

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

                entity.Property(e => e.DynoBrgFtTemp)
                    .HasColumnName("DynoBrgFt_Temp")
                    .HasColumnType("decimal(18, 4)");

                entity.Property(e => e.DynoBrgRrTemp)
                    .HasColumnName("DynoBrgRr_Temp")
                    .HasColumnType("decimal(18, 4)");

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

            modelBuilder.Entity<LiveData1>(entity =>
            {
                entity.HasKey(e => e.LiveDataId);

                entity.ToTable("liveData1");

                entity.HasIndex(e => e.LiveDataChannelId)
                    .HasName("live_data_names");

                entity.HasIndex(e => e.LocationTypeId)
                    .HasName("live_data");

                entity.HasIndex(e => e.Time)
                    .HasName("live_data_time");

                entity.Property(e => e.LiveDataId).HasColumnName("liveDataId");

                entity.Property(e => e.ChannelValue).HasColumnType("decimal(18, 4)");

                entity.Property(e => e.LiveDataChannelId).HasColumnName("liveDataChannelId");

                entity.Property(e => e.LocationTypeId).HasColumnName("locationTypeId");

                entity.Property(e => e.Time).HasColumnType("smalldatetime");

                entity.HasOne(d => d.LiveDataChannel)
                    .WithMany(p => p.LiveData1)
                    .HasForeignKey(d => d.LiveDataChannelId)
                    .HasConstraintName("FK_liveData1_liveDataChannelNames");

                entity.HasOne(d => d.LocationType)
                    .WithMany(p => p.LiveData1)
                    .HasForeignKey(d => d.LocationTypeId)
                    .HasConstraintName("FK_liveData1_locationType");
            });

            modelBuilder.Entity<LiveDataChannelNames>(entity =>
            {
                entity.HasKey(e => e.LiveDataChannelId)
                    .HasName("PK_liveDataChannelNames_1");

                entity.ToTable("liveDataChannelNames");

                entity.Property(e => e.LiveDataChannelId).HasColumnName("liveDataChannelId");

                entity.Property(e => e.LiveDataChannelName)
                    .HasColumnName("liveDataChannelName")
                    .HasMaxLength(50)
                    .IsUnicode(false);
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

            modelBuilder.Entity<MetaData>(entity =>
            {
                entity.ToTable("_metaData");

                entity.Property(e => e.MetaDataId).HasColumnName("metaDataId");

                entity.Property(e => e.Proj1).HasMaxLength(50);

                entity.Property(e => e.Proj10).HasMaxLength(50);

                entity.Property(e => e.Proj11).HasMaxLength(50);

                entity.Property(e => e.Proj12).HasMaxLength(50);

                entity.Property(e => e.Proj2).HasMaxLength(50);

                entity.Property(e => e.Proj3).HasMaxLength(50);

                entity.Property(e => e.Proj4).HasMaxLength(50);

                entity.Property(e => e.Proj5).HasMaxLength(50);

                entity.Property(e => e.Proj6).HasMaxLength(50);

                entity.Property(e => e.Proj7).HasMaxLength(50);

                entity.Property(e => e.Proj8).HasMaxLength(50);

                entity.Property(e => e.Proj9).HasMaxLength(50);

                entity.Property(e => e.Size1).HasColumnType("decimal(18, 4)");

                entity.Property(e => e.Size10).HasColumnType("decimal(18, 4)");

                entity.Property(e => e.Size11).HasColumnType("decimal(18, 4)");

                entity.Property(e => e.Size12).HasColumnType("decimal(18, 4)");

                entity.Property(e => e.Size2).HasColumnType("decimal(18, 4)");

                entity.Property(e => e.Size3).HasColumnType("decimal(18, 4)");

                entity.Property(e => e.Size4).HasColumnType("decimal(18, 4)");

                entity.Property(e => e.Size5).HasColumnType("decimal(18, 4)");

                entity.Property(e => e.Size6).HasColumnType("decimal(18, 4)");

                entity.Property(e => e.Size7).HasColumnType("decimal(18, 4)");

                entity.Property(e => e.Size8).HasColumnType("decimal(18, 4)");

                entity.Property(e => e.Size9).HasColumnType("decimal(18, 4)");
            });

            modelBuilder.Entity<NormNames>(entity =>
            {
                entity.HasKey(e => e.NormNameId)
                    .HasName("PK_normNames_1");

                entity.ToTable("normNames");

                entity.Property(e => e.NormNameId).HasColumnName("normNameId");

                entity.Property(e => e.NormName)
                    .IsRequired()
                    .HasColumnName("normName")
                    .HasMaxLength(50)
                    .IsUnicode(false);

                entity.Property(e => e.Updated)
                    .HasColumnName("updated")
                    .HasColumnType("smalldatetime");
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
                    .HasConstraintName("FK__oil__employee");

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

                entity.Property(e => e.EmployeeId).HasColumnName("employeeId");

                entity.Property(e => e.OilBottleCode)
                    .IsRequired()
                    .HasColumnName("oilBottleCode")
                    .HasMaxLength(50)
                    .IsUnicode(false);

                entity.Property(e => e.OilId).HasColumnName("oilId");

                entity.Property(e => e.OilMeasCellHours)
                    .HasColumnName("oilMeasCellHours")
                    .HasColumnType("decimal(18, 2)");

                entity.Property(e => e.OilMeasTestNo).HasColumnName("oilMeasTestNo");

                entity.Property(e => e.OilMeasType)
                    .IsRequired()
                    .HasColumnName("oilMeasType")
                    .HasMaxLength(50)
                    .IsUnicode(false);

                entity.Property(e => e.OilSampleAnalysed)
                    .HasColumnName("oilSampleAnalysed")
                    .HasColumnType("smalldatetime");

                entity.Property(e => e.OilSampleTaken)
                    .HasColumnName("oilSampleTaken")
                    .HasColumnType("smalldatetime")
                    .HasDefaultValueSql("(getdate())");

                entity.Property(e => e.TestRecordId).HasColumnName("testRecordId");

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

            modelBuilder.Entity<OilSample>(entity =>
            {
                entity.Property(e => e.OilSampleId).HasColumnName("OilSampleID");

                entity.Property(e => e.ElementsId).HasColumnName("ElementsID");

                entity.Property(e => e.OilMeasId).HasColumnName("oilMeasId");

                entity.Property(e => e.OilsampleValue).HasColumnType("decimal(18, 5)");

                entity.HasOne(d => d.Elements)
                    .WithMany(p => p.OilSample)
                    .HasForeignKey(d => d.ElementsId)
                    .OnDelete(DeleteBehavior.ClientSetNull)
                    .HasConstraintName("FK_OilSample_OilSampleElements");

                entity.HasOne(d => d.OilMeas)
                    .WithMany(p => p.OilSample)
                    .HasForeignKey(d => d.OilMeasId)
                    .OnDelete(DeleteBehavior.ClientSetNull)
                    .HasConstraintName("FK_OilSample_oilMeas");
            });

            modelBuilder.Entity<OilSampleElements>(entity =>
            {
                entity.HasKey(e => e.ElementsId)
                    .HasName("PK_Elements");

                entity.Property(e => e.ElementsId).HasColumnName("ElementsID");

                entity.Property(e => e.ElementsName)
                    .IsRequired()
                    .HasMaxLength(10);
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

            modelBuilder.Entity<Pid>(entity =>
            {
                entity.ToTable("pid");

                entity.Property(e => e.PidId).HasColumnName("pidId");

                entity.Property(e => e.Derivative)
                    .HasColumnName("derivative")
                    .HasColumnType("decimal(18, 5)");

                entity.Property(e => e.DerivativeT)
                    .HasColumnName("derivativeT")
                    .HasColumnType("decimal(18, 5)");

                entity.Property(e => e.Integral)
                    .HasColumnName("integral")
                    .HasColumnType("decimal(18, 5)");

                entity.Property(e => e.PidDswitchId).HasColumnName("pidDSwitchId");

                entity.Property(e => e.PidPswitchId).HasColumnName("pidPSwitchId");

                entity.Property(e => e.Proportional)
                    .HasColumnName("proportional")
                    .HasColumnType("decimal(18, 5)");

                entity.Property(e => e.XMax1)
                    .HasColumnName("xMax1")
                    .HasColumnType("decimal(18, 5)");

                entity.Property(e => e.XMax2)
                    .HasColumnName("xMax2")
                    .HasColumnType("decimal(18, 5)");

                entity.Property(e => e.XMin1)
                    .HasColumnName("xMin1")
                    .HasColumnType("decimal(18, 5)");

                entity.Property(e => e.XMin2)
                    .HasColumnName("xMin2")
                    .HasColumnType("decimal(18, 5)");

                entity.Property(e => e.YMax1)
                    .HasColumnName("yMax1")
                    .HasColumnType("decimal(18, 5)");

                entity.Property(e => e.YMax2)
                    .HasColumnName("yMax2")
                    .HasColumnType("decimal(18, 5)");

                entity.Property(e => e.YMin1)
                    .HasColumnName("yMin1")
                    .HasColumnType("decimal(18, 5)");

                entity.Property(e => e.YMin2)
                    .HasColumnName("yMin2")
                    .HasColumnType("decimal(18, 5)");

                entity.HasOne(d => d.PidDswitch)
                    .WithMany(p => p.PidPidDswitch)
                    .HasForeignKey(d => d.PidDswitchId)
                    .HasConstraintName("FK_pid_pidSwitch1");

                entity.HasOne(d => d.PidPswitch)
                    .WithMany(p => p.PidPidPswitch)
                    .HasForeignKey(d => d.PidPswitchId)
                    .HasConstraintName("FK_pid_pidSwitch");
            });

            modelBuilder.Entity<PidSwitch>(entity =>
            {
                entity.ToTable("pidSwitch");

                entity.Property(e => e.PidSwitchId).HasColumnName("pidSwitchId");

                entity.Property(e => e.PidSwitch1)
                    .IsRequired()
                    .HasColumnName("pidSwitch")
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

            modelBuilder.Entity<Services>(entity =>
            {
                entity.Property(e => e.ServicesId).HasColumnName("ServicesID");

                entity.Property(e => e.ServicesLastErrorMessage).IsUnicode(false);

                entity.Property(e => e.ServicesLastErrorTime).HasColumnType("smalldatetime");

                entity.Property(e => e.ServicesLastMessage).IsUnicode(false);

                entity.Property(e => e.ServicesLastMessageTime).HasColumnType("smalldatetime");

                entity.Property(e => e.ServicesLastUpdated).HasColumnType("smalldatetime");

                entity.Property(e => e.ServicesName)
                    .HasMaxLength(50)
                    .IsUnicode(false);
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

            modelBuilder.Entity<WorkType>(entity =>
            {
                entity.ToTable("workType");

                entity.Property(e => e.WorkTypeId).HasColumnName("workTypeId");

                entity.Property(e => e.WorkType1)
                    .IsRequired()
                    .HasColumnName("workType")
                    .HasMaxLength(50);
            });
        }
    }
}
