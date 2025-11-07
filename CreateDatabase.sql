CREATE TABLE [_metaData] (
    [metaDataId] int NOT NULL IDENTITY,
    [Size1] decimal(18,4) NULL,
    [Size2] decimal(18,4) NULL,
    [Size3] decimal(18,4) NULL,
    [Size4] decimal(18,4) NULL,
    [Size5] decimal(18,4) NULL,
    [Size6] decimal(18,4) NULL,
    [Size7] decimal(18,4) NULL,
    [Size8] decimal(18,4) NULL,
    [Size9] decimal(18,4) NULL,
    [Size10] decimal(18,4) NULL,
    [Size11] decimal(18,4) NULL,
    [Size12] decimal(18,4) NULL,
    [Proj1] nvarchar(50) NOT NULL,
    [Proj2] nvarchar(50) NOT NULL,
    [Proj3] nvarchar(50) NOT NULL,
    [Proj4] nvarchar(50) NOT NULL,
    [Proj5] nvarchar(50) NOT NULL,
    [Proj6] nvarchar(50) NOT NULL,
    [Proj7] nvarchar(50) NOT NULL,
    [Proj8] nvarchar(50) NOT NULL,
    [Proj9] nvarchar(50) NOT NULL,
    [Proj10] nvarchar(50) NOT NULL,
    [Proj11] nvarchar(50) NOT NULL,
    [Proj12] nvarchar(50) NOT NULL,
    CONSTRAINT [PK__metaData] PRIMARY KEY ([metaDataId])
);
GO


CREATE TABLE [aveDataChannelNames] (
    [aveDataChannelId] int NOT NULL IDENTITY,
    [aveDataChannelName] varchar(50) NOT NULL,
    [aveDataChannelName1] varchar(50) NOT NULL,
    [aveDataChannelName2] varchar(50) NOT NULL,
    [aveDataIsMeta] bit NULL,
    CONSTRAINT [PK_aveDataChannelNames] PRIMARY KEY ([aveDataChannelId])
);
GO


CREATE TABLE [aveFile] (
    [aveFileId] int NOT NULL IDENTITY,
    [locationTypeId] int NOT NULL,
    [md5Hash] varchar(50) NOT NULL,
    [aveFileTime] smalldatetime NOT NULL,
    [aveFileName] varchar(max) NOT NULL,
    CONSTRAINT [PK_aveFile] PRIMARY KEY ([aveFileId])
);
GO


CREATE TABLE [boostingType] (
    [boostingTypeId] int NOT NULL IDENTITY,
    [boostingType] varchar(50) NOT NULL,
    CONSTRAINT [PK_boostingType] PRIMARY KEY ([boostingTypeId])
);
GO


CREATE TABLE [camType] (
    [camTypeId] int NOT NULL IDENTITY,
    [camDuration] decimal(5,1) NULL,
    [camMaxLift] decimal(4,2) NULL,
    [camProfile] varbinary(max) NOT NULL,
    [camProfileName] varchar(max) NOT NULL,
    [camType] varchar(20) NOT NULL,
    [camPartNo] varchar(50) NOT NULL,
    [camTypeDesc] varchar(50) NOT NULL,
    CONSTRAINT [PK_camType] PRIMARY KEY ([camTypeId])
);
GO


CREATE TABLE [cellActivity] (
    [cellActivityId] int NOT NULL IDENTITY,
    [cellActivity] nvarchar(50) NOT NULL,
    CONSTRAINT [PK_cellActivity] PRIMARY KEY ([cellActivityId])
);
GO


CREATE TABLE [cellChangeType] (
    [cellChangeTypeId] int NOT NULL IDENTITY,
    [cellChangeType] nvarchar(30) NOT NULL,
    CONSTRAINT [PK_cellChangeType] PRIMARY KEY ([cellChangeTypeId])
);
GO


CREATE TABLE [cellComponent] (
    [cellComponentId] int NOT NULL IDENTITY,
    [cellComponent] nvarchar(50) NOT NULL,
    [cellWorkTypeId] int NOT NULL,
    CONSTRAINT [PK_cellComponent] PRIMARY KEY ([cellComponentId])
);
GO


CREATE TABLE [cellWorkType] (
    [cellWorkTypeId] int NOT NULL IDENTITY,
    [cellWorkType] nvarchar(50) NOT NULL,
    CONSTRAINT [PK_cellWorkType] PRIMARY KEY ([cellWorkTypeId])
);
GO


CREATE TABLE [channelCategory] (
    [channelCategoryId] int NOT NULL IDENTITY,
    [channelCategory] nvarchar(50) NOT NULL,
    CONSTRAINT [PK_channelCategory] PRIMARY KEY ([channelCategoryId])
);
GO


CREATE TABLE [channelCompatibility] (
    [channelCompatibilityId] int NOT NULL IDENTITY,
    [isPUMA] smallint NOT NULL,
    [isCadet] smallint NOT NULL,
    [isDSG] smallint NOT NULL,
    CONSTRAINT [PK_channelCompatibility] PRIMARY KEY ([channelCompatibilityId])
);
GO


CREATE TABLE [channelNames] (
    [channelNameId] int NOT NULL IDENTITY,
    [channelName] varchar(50) NOT NULL,
    [updated] smalldatetime NOT NULL,
    CONSTRAINT [PK_channelNames] PRIMARY KEY ([channelNameId])
);
GO


CREATE TABLE [channelTypes] (
    [channelTypesId] int NOT NULL IDENTITY,
    [channelTypes] nvarchar(30) NOT NULL,
    [inputOutput] smallint NULL,
    CONSTRAINT [PK_channelTypes] PRIMARY KEY ([channelTypesId])
);
GO


CREATE TABLE [coolantType] (
    [coolantTypeId] int NOT NULL IDENTITY,
    [coolantType] varchar(50) NOT NULL,
    [coolantRatio] varchar(50) NOT NULL,
    [productCode] varchar(50) NOT NULL,
    CONSTRAINT [PK_coolantType] PRIMARY KEY ([coolantTypeId])
);
GO


CREATE TABLE [dynoTypeId] (
    [dynoTypeId] int NOT NULL IDENTITY,
    [dynoSn] varchar(50) NOT NULL,
    [dynoManufacturer] varchar(50) NOT NULL,
    [dynoModel] varchar(50) NOT NULL,
    [dynoType] varchar(50) NOT NULL,
    [dynoMaxPower] int NOT NULL,
    [dynoMaxPowerSpeed] int NOT NULL,
    [dynoMaxSpeed] int NOT NULL,
    CONSTRAINT [PK_dynoTypeId] PRIMARY KEY ([dynoTypeId])
);
GO


CREATE TABLE [employeeAccessLevel] (
    [accessLevelId] int NOT NULL IDENTITY,
    [accessLevel] varchar(max) NOT NULL,
    CONSTRAINT [PK_employeeAccessLevel] PRIMARY KEY ([accessLevelId])
);
GO


CREATE TABLE [engType] (
    [engTypeId] int NOT NULL IDENTITY,
    [engType] varchar(20) NOT NULL,
    CONSTRAINT [PK_engType] PRIMARY KEY ([engTypeId])
);
GO


CREATE TABLE [fuelTankChannels] (
    [fuelTankChannelsId] int NOT NULL IDENTITY,
    [fuelTankChannelsName] varchar(50) NOT NULL,
    CONSTRAINT [PK_fuelTankChannels] PRIMARY KEY ([fuelTankChannelsId])
);
GO


CREATE TABLE [liveDataCell1] (
    [liveDataId] int NOT NULL IDENTITY,
    [Time] smalldatetime NULL,
    [TestNo] int NULL,
    [LogNo] int NULL,
    [EngId] int NULL,
    [liveDataChannelId] int NULL,
    [ChannelValue] decimal(18,4) NULL,
    CONSTRAINT [PK_liveDataCell1] PRIMARY KEY ([liveDataId])
);
GO


CREATE TABLE [liveDataChannelNames] (
    [liveDataChannelId] int NOT NULL IDENTITY,
    [liveDataChannelName] varchar(50) NOT NULL,
    CONSTRAINT [PK_liveDataChannelNames_1] PRIMARY KEY ([liveDataChannelId])
);
GO


CREATE TABLE [locationType] (
    [locationTypeId] int NOT NULL IDENTITY,
    [locationType] varchar(50) NOT NULL,
    CONSTRAINT [PK_locationType] PRIMARY KEY ([locationTypeId])
);
GO


CREATE TABLE [manufacturer] (
    [manufacturerId] int NOT NULL IDENTITY,
    [manufacturer] varchar(50) NOT NULL,
    CONSTRAINT [PK_manufacturer] PRIMARY KEY ([manufacturerId])
);
GO


CREATE TABLE [normNames] (
    [normNameId] int NOT NULL IDENTITY,
    [normName] varchar(50) NOT NULL,
    [updated] smalldatetime NULL,
    CONSTRAINT [PK_normNames_1] PRIMARY KEY ([normNameId])
);
GO


CREATE TABLE [OilSampleElements] (
    [ElementsID] int NOT NULL IDENTITY,
    [ElementsName] nvarchar(10) NOT NULL,
    CONSTRAINT [PK_Elements] PRIMARY KEY ([ElementsID])
);
GO


CREATE TABLE [oilType] (
    [oilTypeId] int NOT NULL IDENTITY,
    [oilManufacturer] varchar(50) NOT NULL,
    [oilRange] varchar(50) NOT NULL,
    [oilGrade] varchar(50) NOT NULL,
    [dataSheet] varbinary(max) NOT NULL,
    [dataSheetName] varchar(max) NOT NULL,
    CONSTRAINT [PK_oilType] PRIMARY KEY ([oilTypeId])
);
GO


CREATE TABLE [pidSwitch] (
    [pidSwitchId] int NOT NULL IDENTITY,
    [pidSwitch] varchar(50) NOT NULL,
    CONSTRAINT [PK_pidSwitch] PRIMARY KEY ([pidSwitchId])
);
GO


CREATE TABLE [project] (
    [projectId] int NOT NULL IDENTITY,
    [projectCode] varchar(50) NOT NULL,
    [customer] varchar(50) NOT NULL,
    [projectStartDate] smalldatetime NOT NULL,
    [engineType] varchar(50) NOT NULL,
    CONSTRAINT [PK_project] PRIMARY KEY ([projectId])
);
GO


CREATE TABLE [Services] (
    [ServicesID] int NOT NULL IDENTITY,
    [ServicesName] varchar(50) NOT NULL,
    [ServicesLastMessageTime] smalldatetime NULL,
    [ServicesLastMessage] varchar(max) NOT NULL,
    [ServicesLastErrorTime] smalldatetime NULL,
    [ServicesLastErrorMessage] varchar(max) NOT NULL,
    [ServicesLastUpdated] smalldatetime NULL,
    CONSTRAINT [PK_Services] PRIMARY KEY ([ServicesID])
);
GO


CREATE TABLE [tankType] (
    [tankTypeId] int NOT NULL IDENTITY,
    [tankType] varchar(10) NOT NULL,
    CONSTRAINT [PK_tankType] PRIMARY KEY ([tankTypeId])
);
GO


CREATE TABLE [wis] (
    [wisId] int NOT NULL IDENTITY,
    [wisDiscription] nvarchar(max) NOT NULL,
    CONSTRAINT [PK_wis] PRIMARY KEY ([wisId])
);
GO


CREATE TABLE [wisVariation] (
    [wisVariationId] int NOT NULL IDENTITY,
    [channelNameId] int NOT NULL,
    [wisId] int NOT NULL,
    [channelValue] numeric(18,6) NOT NULL,
    [channelGlobalLocal] int NOT NULL,
    CONSTRAINT [PK_wisVariation] PRIMARY KEY ([wisVariationId])
);
GO


CREATE TABLE [workType] (
    [workTypeId] int NOT NULL IDENTITY,
    [workType] nvarchar(50) NOT NULL,
    CONSTRAINT [PK_workType] PRIMARY KEY ([workTypeId])
);
GO


CREATE TABLE [aveData] (
    [aveDataId] int NOT NULL,
    [channelNameId] int NOT NULL,
    [aveFileId] int NOT NULL,
    [aveData] decimal(18,4) NOT NULL,
    [aveDate] date NOT NULL,
    [aveTime] time NOT NULL,
    CONSTRAINT [PK_aveData] PRIMARY KEY ([aveDataId]),
    CONSTRAINT [FK_aveData_aveFile] FOREIGN KEY ([aveFileId]) REFERENCES [aveFile] ([aveFileId])
);
GO


CREATE TABLE [cam] (
    [camId] int NOT NULL IDENTITY,
    [camSn] varchar(50) NOT NULL,
    [camTypeId] int NOT NULL,
    [camAdded] smalldatetime NOT NULL DEFAULT ((getdate())),
    CONSTRAINT [PK_cam] PRIMARY KEY ([camId]),
    CONSTRAINT [FK_cam_camType] FOREIGN KEY ([camTypeId]) REFERENCES [camType] ([camTypeId])
);
GO


CREATE TABLE [dyno] (
    [dynoId] int NOT NULL IDENTITY,
    [dynoTypeId] int NOT NULL,
    [dynoUpdated] smalldatetime NOT NULL DEFAULT ((getdate())),
    [locationTypeId] int NOT NULL,
    [dynoServiced] smalldatetime NULL,
    CONSTRAINT [PK_dyno] PRIMARY KEY ([dynoId]),
    CONSTRAINT [FK_dyno_dynoTypeId] FOREIGN KEY ([dynoTypeId]) REFERENCES [dynoTypeId] ([dynoTypeId])
);
GO


CREATE TABLE [liveData] (
    [liveDataId] int NOT NULL IDENTITY,
    [Time] smalldatetime NULL DEFAULT (((0))),
    [locationTypeID] int NULL DEFAULT (((0))),
    [TestNo] decimal(18,4) NULL DEFAULT (((0))),
    [LogNo] decimal(18,4) NULL DEFAULT (((0))),
    [Throttle_DirectDemand] decimal(18,4) NULL DEFAULT (((0))),
    [Dyno_SpeedDemand] decimal(18,4) NULL DEFAULT (((0))),
    [Dyno_TorqueDemand] decimal(18,4) NULL DEFAULT (((0))),
    [Throttle_TorqueDemand] decimal(18,4) NULL DEFAULT (((0))),
    [Thorttle_XDemand] decimal(18,4) NULL DEFAULT (((0))),
    [Fast_Speed] decimal(18,4) NULL DEFAULT (((0))),
    [Eng_Speed] decimal(18,4) NULL DEFAULT (((0))),
    [Eng_TorqueObs] decimal(18,4) NULL DEFAULT (((0))),
    [FE_StdDeviation] decimal(18,4) NULL DEFAULT (((0))),
    [FE_ActFuelT] decimal(18,4) NULL DEFAULT (((0))),
    [FE_InstVolFlow] decimal(18,4) NULL DEFAULT (((0))),
    [FE_MovingAv] decimal(18,4) NULL DEFAULT (((0))),
    [FE_TotalizerTotMass] decimal(18,4) NULL DEFAULT (((0))),
    [FE_DensityRefT] decimal(18,4) NULL DEFAULT (((0))),
    [Eng_FuelInPress] decimal(18,4) NULL DEFAULT (((0))),
    [Cell_FuelSupplyTemp] decimal(18,4) NULL DEFAULT (((0))),
    [Plen_AirTempDemand] decimal(18,4) NULL DEFAULT (((0))),
    [Plen_AirTemp] decimal(18,4) NULL DEFAULT (((0))),
    [EngGall_OilPress] decimal(18,4) NULL DEFAULT (((0))),
    [EngGall_OilTemp] decimal(18,4) NULL DEFAULT (((0))),
    [EngGall_OilTempDemand] decimal(18,4) NULL DEFAULT (((0))),
    [Oil_CoolingValveDuty] decimal(18,4) NULL DEFAULT (((0))),
    [Oil_HeaterDuty] decimal(18,4) NULL DEFAULT (((0))),
    [Eng_CltOutTemp] decimal(18,4) NULL DEFAULT (((0))),
    [Eng_CltFlow] decimal(18,4) NULL DEFAULT (((0))),
    [Eng_CltOutTempDemand] decimal(18,4) NULL DEFAULT (((0))),
    [HdTank_CltPressDemand] decimal(18,4) NULL DEFAULT (((0))),
    [HdTank_CltPress] decimal(18,4) NULL DEFAULT (((0))),
    [Clt_CoolingValveDuty] decimal(18,4) NULL DEFAULT (((0))),
    [Dyno_CltOutTemp] decimal(18,4) NULL DEFAULT (((0))),
    [Dyno_CltOutPress] decimal(18,4) NULL DEFAULT (((0))),
    [Dyno_CltInPress] decimal(18,4) NULL DEFAULT (((0))),
    [DynoTemp1] decimal(18,4) NULL DEFAULT (((0))),
    [DynoTemp2] decimal(18,4) NULL DEFAULT (((0))),
    [Total_Dyno_Hours_C9] decimal(18,4) NULL DEFAULT (((0))),
    [Total_Dyno_Hours_C1] decimal(18,4) NULL DEFAULT (((0))),
    [BatteryChargerDemand] decimal(18,4) NULL DEFAULT (((0))),
    [Batt_Volt] decimal(18,4) NULL DEFAULT (((0))),
    [BattCharger_Amp] decimal(18,4) NULL DEFAULT (((0))),
    [Cell_AirTemp] decimal(18,4) NULL DEFAULT (((0))),
    [Cell_AirTempDemand] decimal(18,4) NULL DEFAULT (((0))),
    [Cell_AirValveDuty] decimal(18,4) NULL DEFAULT (((0))),
    [CAC_CltFlow] decimal(18,4) NULL DEFAULT (((0))),
    [Cat01_AFRplausibility] decimal(18,4) NULL DEFAULT (((0))),
    [Cell_AirPressObs] decimal(18,4) NULL DEFAULT (((0))),
    [ChargeAir_CoolingValveDuty] decimal(18,4) NULL DEFAULT (((0))),
    [Dyno_CltInTemp] decimal(18,4) NULL DEFAULT (((0))),
    [Eng_CltOutPress] decimal(18,4) NULL DEFAULT (((0))),
    [KMA_FuelFlowMassSD] decimal(18,4) NULL DEFAULT (((0))),
    [KMA_FuelInTemp] decimal(18,4) NULL DEFAULT (((0))),
    [KMA_FuelInTempDemand] decimal(18,4) NULL DEFAULT (((0))),
    [KMA_FuelOutTemp] decimal(18,4) NULL DEFAULT (((0))),
    [KMA_FuelOutTempDemand] decimal(18,4) NULL DEFAULT (((0))),
    [Operator] varchar(50) NOT NULL DEFAULT (((0))),
    [PTOBrg01_Temp] decimal(18,4) NULL DEFAULT (((0))),
    [PTOBrg02_Temp] decimal(18,4) NULL DEFAULT (((0))),
    [TVD_Temp] decimal(18,4) NULL DEFAULT (((0))),
    [Throttle_SpeedDemand] decimal(18,4) NULL DEFAULT (((0))),
    [DebugColumn] decimal(18,4) NULL DEFAULT (((0))),
    [plen_airtempdemand_dup1] decimal(18,4) NULL DEFAULT (((0))),
    [DynoBrgFt_Temp] decimal(18,4) NULL,
    [DynoBrgRr_Temp] decimal(18,4) NULL,
    CONSTRAINT [PK_liveData] PRIMARY KEY ([liveDataId]),
    CONSTRAINT [FK_liveData_locationType] FOREIGN KEY ([locationTypeID]) REFERENCES [locationType] ([locationTypeId])
);
GO


CREATE TABLE [liveData1] (
    [liveDataId] int NOT NULL IDENTITY,
    [Time] smalldatetime NULL,
    [locationTypeId] int NULL,
    [TestNo] int NULL,
    [LogNo] int NULL,
    [liveDataChannelId] int NULL,
    [ChannelValue] decimal(18,4) NULL,
    CONSTRAINT [PK_liveData1] PRIMARY KEY ([liveDataId]),
    CONSTRAINT [FK_liveData1_liveDataChannelNames] FOREIGN KEY ([liveDataChannelId]) REFERENCES [liveDataChannelNames] ([liveDataChannelId]),
    CONSTRAINT [FK_liveData1_locationType] FOREIGN KEY ([locationTypeId]) REFERENCES [locationType] ([locationTypeId])
);
GO


CREATE TABLE [headType] (
    [headTypeId] int NOT NULL IDENTITY,
    [headPartNo] varchar(50) NOT NULL,
    [manufacturerId] int NOT NULL,
    [headTypeDesc] varchar(50) NOT NULL,
    CONSTRAINT [PK_headType] PRIMARY KEY ([headTypeId]),
    CONSTRAINT [FK_headType_manufacturer] FOREIGN KEY ([manufacturerId]) REFERENCES [manufacturer] ([manufacturerId])
);
GO


CREATE TABLE [injType] (
    [injTypeId] int NOT NULL IDENTITY,
    [injType] varchar(50) NOT NULL,
    [manufacturerId] int NOT NULL,
    [injPartNo] varchar(50) NOT NULL,
    [nozzelCnt] int NULL,
    [qStatRefPress] decimal(8,2) NULL,
    [maxPress] decimal(8,2) NULL,
    CONSTRAINT [PK_injType] PRIMARY KEY ([injTypeId]),
    CONSTRAINT [FK_injType_manufacturer] FOREIGN KEY ([manufacturerId]) REFERENCES [manufacturer] ([manufacturerId])
);
GO


CREATE TABLE [pistonType] (
    [pistonTypeId] int NOT NULL IDENTITY,
    [pistonPartNo] varchar(50) NOT NULL,
    [manufacturerId] int NOT NULL,
    [pistonTypeDesc] varchar(50) NOT NULL,
    CONSTRAINT [PK_pistonType] PRIMARY KEY ([pistonTypeId]),
    CONSTRAINT [FK__pistonType__manufacturer] FOREIGN KEY ([manufacturerId]) REFERENCES [manufacturer] ([manufacturerId])
);
GO


CREATE TABLE [turbType] (
    [turbTypeId] int NOT NULL IDENTITY,
    [manufacturerId] int NULL,
    [manufacturerPn] varchar(50) NOT NULL,
    [customerPn] varchar(50) NOT NULL,
    [boostingTypeId] int NULL,
    CONSTRAINT [PK_turbType] PRIMARY KEY ([turbTypeId]),
    CONSTRAINT [FK_turbType_boostingType] FOREIGN KEY ([boostingTypeId]) REFERENCES [boostingType] ([boostingTypeId]),
    CONSTRAINT [FK_turbType_manufacturer] FOREIGN KEY ([manufacturerId]) REFERENCES [manufacturer] ([manufacturerId])
);
GO


CREATE TABLE [cellChangeChannels] (
    [cellChangeChannelsId] int NOT NULL IDENTITY,
    [channelNumber] int NULL,
    [channelTypesId] int NULL,
    [channelCompatibilityId] int NULL,
    [channelNameId] int NULL,
    [normNameId] int NULL,
    [updated] smalldatetime NULL,
    CONSTRAINT [PK_cellChangeChannels] PRIMARY KEY ([cellChangeChannelsId]),
    CONSTRAINT [FK_cellChangeChannels_channelNames] FOREIGN KEY ([channelNameId]) REFERENCES [channelNames] ([channelNameId]),
    CONSTRAINT [FK_cellChangeChannels_normNames] FOREIGN KEY ([normNameId]) REFERENCES [normNames] ([normNameId]),
    CONSTRAINT [FK_channels_channelCompatibility] FOREIGN KEY ([channelCompatibilityId]) REFERENCES [channelCompatibility] ([channelCompatibilityId]),
    CONSTRAINT [FK_channels_channelTypes] FOREIGN KEY ([channelTypesId]) REFERENCES [channelTypes] ([channelTypesId])
);
GO


CREATE TABLE [cellChangePID] (
    [cellChangePIDId] int NOT NULL IDENTITY,
    [proportional] decimal(18,5) NULL,
    [integral] decimal(18,5) NULL,
    [derivative] decimal(18,5) NULL,
    [derivativeT] decimal(18,5) NULL,
    [xMin1] decimal(18,5) NULL,
    [xMax1] decimal(18,5) NULL,
    [yMin1] decimal(18,5) NULL,
    [yMax1] decimal(18,5) NULL,
    [xMin2] decimal(18,5) NULL,
    [xMax2] decimal(18,5) NULL,
    [yMin2] decimal(18,5) NULL,
    [yMax2] decimal(18,5) NULL,
    [pidPSwitchId] int NULL,
    [pidDSwitchId] int NULL,
    CONSTRAINT [PK_cellChangePID] PRIMARY KEY ([cellChangePIDId]),
    CONSTRAINT [FK_cellChangePID_pidSwitch] FOREIGN KEY ([pidPSwitchId]) REFERENCES [pidSwitch] ([pidSwitchId]),
    CONSTRAINT [FK_cellChangePID_pidSwitch1] FOREIGN KEY ([pidDSwitchId]) REFERENCES [pidSwitch] ([pidSwitchId])
);
GO


CREATE TABLE [pid] (
    [pidId] int NOT NULL IDENTITY,
    [proportional] decimal(18,5) NULL,
    [integral] decimal(18,5) NULL,
    [derivative] decimal(18,5) NULL,
    [derivativeT] decimal(18,5) NULL,
    [xMin1] decimal(18,5) NULL,
    [xMax1] decimal(18,5) NULL,
    [yMin1] decimal(18,5) NULL,
    [yMax1] decimal(18,5) NULL,
    [xMin2] decimal(18,5) NULL,
    [xMax2] decimal(18,5) NULL,
    [yMin2] decimal(18,5) NULL,
    [yMax2] decimal(18,5) NULL,
    [pidPSwitchId] int NULL,
    [pidDSwitchId] int NULL,
    CONSTRAINT [PK_pid] PRIMARY KEY ([pidId]),
    CONSTRAINT [FK_pid_pidSwitch] FOREIGN KEY ([pidPSwitchId]) REFERENCES [pidSwitch] ([pidSwitchId]),
    CONSTRAINT [FK_pid_pidSwitch1] FOREIGN KEY ([pidDSwitchId]) REFERENCES [pidSwitch] ([pidSwitchId])
);
GO


CREATE TABLE [employees] (
    [employeeId] int NOT NULL IDENTITY,
    [lastName] varchar(20) NOT NULL,
    [firstName] varchar(20) NOT NULL,
    [userName] varchar(20) NOT NULL,
    [title] varchar(50) NOT NULL,
    [internalEmail] varchar(max) NOT NULL,
    [internalNumber] int NULL,
    [accessLevelId] int NULL,
    [passwordEncrypted] varbinary(64) NOT NULL,
    [projectId] int NULL,
    CONSTRAINT [PK_employees] PRIMARY KEY ([employeeId]),
    CONSTRAINT [FK_employees_project] FOREIGN KEY ([projectId]) REFERENCES [project] ([projectId])
);
GO


CREATE TABLE [fuelTankLevels] (
    [fuelTankLevelsId] int NOT NULL IDENTITY,
    [tankTypeId] int NULL,
    [fuelTankDate] smalldatetime NULL,
    [fuelTankChannelsId] int NULL,
    [fuelTankValue] decimal(8,3) NULL,
    CONSTRAINT [PK_fuelTankLevels] PRIMARY KEY ([fuelTankLevelsId]),
    CONSTRAINT [FK_fuelTankLevels_fuelTankChannels] FOREIGN KEY ([fuelTankChannelsId]) REFERENCES [fuelTankChannels] ([fuelTankChannelsId]),
    CONSTRAINT [FK_fuelTankLevels_tankType] FOREIGN KEY ([tankTypeId]) REFERENCES [tankType] ([tankTypeId])
);
GO


CREATE TABLE [fuelType] (
    [fuelTypeId] int NOT NULL IDENTITY,
    [fuelType] varchar(max) NOT NULL,
    [fuelBlendNo] varchar(max) NOT NULL,
    [fuelTypeUpdated] smalldatetime NOT NULL DEFAULT ((getdate())),
    [pdfName] varchar(max) NOT NULL,
    [pdfBytes] varbinary(max) NOT NULL,
    [tankTypeId] int NOT NULL,
    [ron] decimal(4,1) NULL,
    [mon] decimal(4,1) NULL,
    [density] decimal(4,4) NULL,
    [sulfur] decimal(4,1) NULL,
    [ethanol] decimal(4,1) NULL,
    [carbon] decimal(4,2) NULL,
    [hydrogen] decimal(4,2) NULL,
    [oxygen] decimal(4,2) NULL,
    [grossCalVal] decimal(4,2) NULL,
    [netCalVal] decimal(4,2) NULL,
    [e70] decimal(4,1) NULL,
    [e100] decimal(4,1) NULL,
    [e150] decimal(4,1) NULL,
    [e180] decimal(4,1) NULL,
    [ibp] decimal(4,1) NULL,
    [volEvap10] decimal(4,1) NULL,
    [volEvap20] decimal(4,1) NULL,
    [volEvap30] decimal(4,1) NULL,
    [volEvap40] decimal(4,1) NULL,
    [volEvap50] decimal(4,1) NULL,
    [volEvap60] decimal(4,1) NULL,
    [volEvap70] decimal(4,1) NULL,
    [volEvap80] decimal(4,1) NULL,
    [volEvap90] decimal(4,1) NULL,
    [fbp] decimal(4,1) NULL,
    [residue] decimal(4,1) NULL,
    [cetaneNo] decimal(4,2) NULL,
    [cfpp] decimal(4,2) NULL,
    [fameContent] decimal(4,2) NULL,
    [afrStoich] decimal(4,2) NULL,
    [afrStoichOxy] decimal(4,2) NULL,
    [hcRatio] decimal(4,3) NULL,
    [ocRatio] decimal(6,5) NULL,
    [hpluscpluso] decimal(5,2) NULL,
    CONSTRAINT [PK_fuelType] PRIMARY KEY ([fuelTypeId]),
    CONSTRAINT [FK__fuelType__tankType] FOREIGN KEY ([tankTypeId]) REFERENCES [tankType] ([tankTypeId])
);
GO


CREATE TABLE [tank] (
    [tankId] int NOT NULL IDENTITY,
    [locationTypeId] int NOT NULL,
    [fuelUpdated] smalldatetime NOT NULL DEFAULT ((getdate())),
    [tankTypeId] int NULL,
    CONSTRAINT [PK_tank] PRIMARY KEY ([tankId]),
    CONSTRAINT [FK_tank_locationType] FOREIGN KEY ([locationTypeId]) REFERENCES [locationType] ([locationTypeId]),
    CONSTRAINT [FK_tank_tankType] FOREIGN KEY ([tankTypeId]) REFERENCES [tankType] ([tankTypeId])
);
GO


CREATE TABLE [tankMeas] (
    [sampleId] int NOT NULL IDENTITY,
    [tankTypeId] int NOT NULL,
    [nominalGrade] nvarchar(255) NOT NULL,
    [dropDate] smalldatetime NULL,
    [sampleDate] smalldatetime NULL,
    [ron] float NULL,
    [mon] float NULL,
    [carbon] float NULL,
    [hydrogen] float NULL,
    [density] float NULL,
    [initialBoilingPoint] float NULL,
    [vapRecTemp10] float NULL,
    [vapRecTemp20] float NULL,
    [vapRecTemp30] float NULL,
    [vapRecTemp40] float NULL,
    [vapRecTemp50] float NULL,
    [vapRecTemp60] float NULL,
    [vapRecTemp70] float NULL,
    [vapRecTemp80] float NULL,
    [vapRecTemp90] float NULL,
    [finalBoilingPoint] float NULL,
    [vapEvapPercent70Deg] float NULL,
    [vapEvapPercent100Deg] float NULL,
    [vapEvapPercent150Deg] float NULL,
    [vapEvapPercent180Deg] nvarchar(255) NOT NULL,
    [recovery] float NULL,
    [residue] float NULL,
    [loss] float NULL,
    [oxySubcontracted] float NULL,
    [Nitrogen] nvarchar(255) NOT NULL,
    [Ethanol] nvarchar(255) NOT NULL,
    [netCalValue] float NULL,
    [grossCalValue] float NULL,
    [sulphurContent] nvarchar(255) NOT NULL,
    CONSTRAINT [PK_fuelMeas_1] PRIMARY KEY ([sampleId]),
    CONSTRAINT [FK_fuelMeas_tankType] FOREIGN KEY ([tankTypeId]) REFERENCES [tankType] ([tankTypeId])
);
GO


CREATE TABLE [cellItem] (
    [cellItemId] int NOT NULL IDENTITY,
    [cellItem] nvarchar(50) NOT NULL,
    [workTypeId] int NOT NULL,
    CONSTRAINT [PK_cellItem] PRIMARY KEY ([cellItemId]),
    CONSTRAINT [FK_cellItem_workType] FOREIGN KEY ([workTypeId]) REFERENCES [workType] ([workTypeId])
);
GO


CREATE TABLE [head] (
    [headId] int NOT NULL IDENTITY,
    [headSn] varchar(50) NOT NULL,
    [headAdded] smalldatetime NOT NULL DEFAULT ((getdate())),
    [headTypeId] int NULL,
    CONSTRAINT [PK_head] PRIMARY KEY ([headId]),
    CONSTRAINT [FK_head_headType] FOREIGN KEY ([headTypeId]) REFERENCES [headType] ([headTypeId])
);
GO


CREATE TABLE [inj] (
    [injId] int NOT NULL IDENTITY,
    [injSn] varchar(50) NOT NULL,
    [injTypeId] int NOT NULL,
    [injAdded] smalldatetime NOT NULL DEFAULT ((getdate())),
    CONSTRAINT [PK_inj] PRIMARY KEY ([injId]),
    CONSTRAINT [FK_inj_injType] FOREIGN KEY ([injTypeId]) REFERENCES [injType] ([injTypeId])
);
GO


CREATE TABLE [piston] (
    [pistonId] int NOT NULL IDENTITY,
    [pistonSn] varchar(50) NOT NULL,
    [pistonAdded] smalldatetime NOT NULL DEFAULT ((getdate())),
    [pistonTypeId] int NULL,
    CONSTRAINT [PK_piston] PRIMARY KEY ([pistonId]),
    CONSTRAINT [FK_piston_pistonType] FOREIGN KEY ([pistonTypeId]) REFERENCES [pistonType] ([pistonTypeId])
);
GO


CREATE TABLE [turbo] (
    [turbId] int NOT NULL IDENTITY,
    [turbSn] varchar(50) NOT NULL,
    [compMap] varbinary(max) NOT NULL,
    [turbAdded] smalldatetime NOT NULL DEFAULT ((getdate())),
    [turbTypeId] int NULL,
    CONSTRAINT [PK_turbo] PRIMARY KEY ([turbId]),
    CONSTRAINT [FK_turbo_turbType] FOREIGN KEY ([turbTypeId]) REFERENCES [turbType] ([turbTypeId])
);
GO


CREATE TABLE [cellChangelog_v3] (
    [cellChangelogId] int NOT NULL IDENTITY,
    [locationTypeId] int NULL,
    [employeeId] int NULL,
    [cellWorkTypeId] int NULL,
    [cellComponentId] int NULL,
    [cellActivityId] int NULL,
    [description] nvarchar(max) NOT NULL,
    [cellChangePIDId] int NULL,
    [cellChangeChannelsId] int NULL,
    [time] smalldatetime NULL,
    CONSTRAINT [PK_cellChangelogv3] PRIMARY KEY ([cellChangelogId]),
    CONSTRAINT [FK_cellChangelog_v3_cellActivity] FOREIGN KEY ([cellActivityId]) REFERENCES [cellActivity] ([cellActivityId]),
    CONSTRAINT [FK_cellChangelog_v3_cellChangeChannels] FOREIGN KEY ([cellChangeChannelsId]) REFERENCES [cellChangeChannels] ([cellChangeChannelsId]),
    CONSTRAINT [FK_cellChangelog_v3_cellChangePID] FOREIGN KEY ([cellChangePIDId]) REFERENCES [cellChangePID] ([cellChangePIDId]),
    CONSTRAINT [FK_cellChangelog_v3_cellComponent] FOREIGN KEY ([cellComponentId]) REFERENCES [cellComponent] ([cellComponentId]),
    CONSTRAINT [FK_cellChangelog_v3_cellWorkType] FOREIGN KEY ([cellWorkTypeId]) REFERENCES [cellWorkType] ([cellWorkTypeId]),
    CONSTRAINT [FK_cellChangelog_v3_employees] FOREIGN KEY ([employeeId]) REFERENCES [employees] ([employeeId]),
    CONSTRAINT [FK_cellChangelog_v3_locationType] FOREIGN KEY ([locationTypeId]) REFERENCES [locationType] ([locationTypeId]),
    CONSTRAINT [FK_cellChangelog_v3_workType] FOREIGN KEY ([cellWorkTypeId]) REFERENCES [workType] ([workTypeId])
);
GO


CREATE TABLE [employeePasswordResets] (
    [resetId] int NOT NULL IDENTITY,
    [employeeId] int NOT NULL,
    [hash] varchar(64) NOT NULL,
    [expiry] smalldatetime NOT NULL DEFAULT ((dateadd(day,(1),getdate()))),
    CONSTRAINT [PK_employeePasswordResets] PRIMARY KEY ([resetId]),
    CONSTRAINT [FK__employeePasswordResets_employees] FOREIGN KEY ([employeeId]) REFERENCES [employees] ([employeeId])
);
GO


CREATE TABLE [eng] (
    [engId] int NOT NULL IDENTITY,
    [locationTypeId] int NOT NULL,
    [engNumb] varchar(max) NOT NULL,
    [engDesc] varchar(max) NOT NULL,
    [projectId] int NOT NULL,
    [engTypeId] int NOT NULL,
    [capacity] decimal(7,1) NOT NULL,
    [cylNo] int NOT NULL,
    [employeeId] int NOT NULL,
    [engUpdated] smalldatetime NOT NULL DEFAULT ((getdate())),
    [engEdited] varchar(max) NOT NULL,
    [bore] decimal(6,2) NOT NULL,
    [stroke] decimal(6,2) NOT NULL,
    [crankOffset] decimal(6,2) NOT NULL,
    [rodLength] decimal(6,2) NOT NULL,
    [cr] decimal(6,2) NULL,
    [crankThrow] decimal(6,2) NULL,
    [pinOffset] decimal(6,2) NULL,
    CONSTRAINT [PK_eng] PRIMARY KEY ([engId]),
    CONSTRAINT [FK__eng__employee] FOREIGN KEY ([employeeId]) REFERENCES [employees] ([employeeId]),
    CONSTRAINT [FK_eng_engType] FOREIGN KEY ([engTypeId]) REFERENCES [engType] ([engTypeId]),
    CONSTRAINT [FK_eng_locationType] FOREIGN KEY ([locationTypeId]) REFERENCES [locationType] ([locationTypeId]),
    CONSTRAINT [FK_eng_project] FOREIGN KEY ([projectId]) REFERENCES [project] ([projectId])
);
GO


CREATE TABLE [serviceMessage] (
    [serviceMessageId] int NOT NULL IDENTITY,
    [serviceMessageTitle] varchar(max) NOT NULL,
    [serviceMessage] varchar(max) NOT NULL,
    [serviceMessageUpdated] smalldatetime NOT NULL DEFAULT ((getdate())),
    [employeeId] int NOT NULL,
    CONSTRAINT [PK_serviceMessage] PRIMARY KEY ([serviceMessageId]),
    CONSTRAINT [FK__serviceMe__emplo__5E41875E] FOREIGN KEY ([employeeId]) REFERENCES [employees] ([employeeId])
);
GO


CREATE TABLE [cellChangelog] (
    [cellChangelogId] int NOT NULL IDENTITY,
    [locationTypeId] int NULL,
    [employeeId] int NULL,
    [cellWorkTypeId] int NULL,
    [cellComponentId] int NULL,
    [cellActivityId] int NULL,
    [description] nvarchar(max) NOT NULL,
    [cellChangePIDId] int NULL,
    [cellChangeChannelsId] int NULL,
    [time] smalldatetime NULL,
    CONSTRAINT [PK_cellChangelog] PRIMARY KEY ([cellChangelogId]),
    CONSTRAINT [FK_cellChangelog_cellActivity] FOREIGN KEY ([cellActivityId]) REFERENCES [cellActivity] ([cellActivityId]),
    CONSTRAINT [FK_cellChangelog_cellItem] FOREIGN KEY ([cellComponentId]) REFERENCES [cellItem] ([cellItemId]),
    CONSTRAINT [FK_cellChangelog_employees] FOREIGN KEY ([employeeId]) REFERENCES [employees] ([employeeId]),
    CONSTRAINT [FK_cellChangelog_locationType] FOREIGN KEY ([locationTypeId]) REFERENCES [locationType] ([locationTypeId]),
    CONSTRAINT [FK_cellChangelog_pid] FOREIGN KEY ([cellChangePIDId]) REFERENCES [pid] ([pidId]),
    CONSTRAINT [FK_cellChangelog_workType] FOREIGN KEY ([cellWorkTypeId]) REFERENCES [workType] ([workTypeId])
);
GO


CREATE TABLE [headMeas] (
    [headMeasId] int NOT NULL IDENTITY,
    [headId] int NOT NULL,
    [chamberVol1] decimal(6,2) NOT NULL,
    [chamberVol2] decimal(6,2) NULL,
    [chamberVol3] decimal(6,2) NULL,
    [chamberVol4] decimal(6,2) NULL,
    [chamberVol5] decimal(6,2) NULL,
    [chamberVol6] decimal(6,2) NULL,
    [chamberVol7] decimal(6,2) NULL,
    [chamberVol8] decimal(6,2) NULL,
    [chamberVol9] decimal(6,2) NULL,
    [chamberVol10] decimal(6,2) NULL,
    [chamberVol11] decimal(6,2) NULL,
    [chamberVol12] decimal(6,2) NULL,
    [headMeasAdded] smalldatetime NOT NULL DEFAULT ((getdate())),
    CONSTRAINT [PK_headMeas] PRIMARY KEY ([headMeasId]),
    CONSTRAINT [FK_headMeas_head] FOREIGN KEY ([headId]) REFERENCES [head] ([headId])
);
GO


CREATE TABLE [pistonMeas] (
    [pistonMeasId] int NOT NULL IDENTITY,
    [pistonId] int NOT NULL,
    [creviceVol] decimal(6,2) NOT NULL,
    [buttGap] decimal(6,2) NOT NULL,
    [cylVol] decimal(6,3) NOT NULL,
    [ringGap] decimal(6,3) NOT NULL,
    [cylNum] int NOT NULL,
    [pistonMeasured] smalldatetime NOT NULL DEFAULT ((getdate())),
    CONSTRAINT [PK_pistonMeas] PRIMARY KEY ([pistonMeasId]),
    CONSTRAINT [FK_pistonMeas_piston] FOREIGN KEY ([pistonId]) REFERENCES [piston] ([pistonId])
);
GO


CREATE TABLE [camConfig] (
    [camConfigId] int NOT NULL IDENTITY,
    [engId] int NOT NULL,
    [camId1] int NULL,
    [camLoc1] varchar(50) NOT NULL,
    [mop1] decimal(4,1) NULL,
    [camId2] int NULL,
    [camLoc2] varchar(50) NOT NULL,
    [mop2] decimal(4,1) NULL,
    [camId3] int NULL,
    [camLoc3] varchar(50) NOT NULL,
    [mop3] decimal(4,1) NULL,
    [camId4] int NULL,
    [camLoc4] varchar(50) NOT NULL,
    [mop4] decimal(4,1) NULL,
    [camConfigUpdated] smalldatetime NOT NULL DEFAULT ((getdate())),
    CONSTRAINT [PK_camConfig] PRIMARY KEY ([camConfigId]),
    CONSTRAINT [FK_camConfig_cam] FOREIGN KEY ([camId1]) REFERENCES [cam] ([camId]),
    CONSTRAINT [FK_camConfig_cam1] FOREIGN KEY ([camId2]) REFERENCES [cam] ([camId]),
    CONSTRAINT [FK_camConfig_cam2] FOREIGN KEY ([camId3]) REFERENCES [cam] ([camId]),
    CONSTRAINT [FK_camConfig_cam3] FOREIGN KEY ([camId4]) REFERENCES [cam] ([camId]),
    CONSTRAINT [FK_camConfig_eng] FOREIGN KEY ([engId]) REFERENCES [eng] ([engId])
);
GO


CREATE TABLE [coolant] (
    [coolantId] int NOT NULL IDENTITY,
    [engId] int NOT NULL,
    [coolantQuantity] decimal(6,2) NULL,
    [coolantTypeId] int NOT NULL,
    [coolantUpdated] smalldatetime NOT NULL DEFAULT ((getdate())),
    CONSTRAINT [PK_coolant] PRIMARY KEY ([coolantId]),
    CONSTRAINT [FK_coolant_coolantType] FOREIGN KEY ([coolantTypeId]) REFERENCES [coolantType] ([coolantTypeId]),
    CONSTRAINT [FK_coolant_eng] FOREIGN KEY ([engId]) REFERENCES [eng] ([engId])
);
GO


CREATE TABLE [headConfig] (
    [headConfigId] int NOT NULL IDENTITY,
    [engId] int NOT NULL,
    [headId1] int NULL,
    [headLoc1] varchar(50) NOT NULL,
    [headId2] int NULL,
    [headLoc2] varchar(50) NOT NULL,
    [headId3] int NULL,
    [headLoc3] varchar(50) NOT NULL,
    [headId4] int NULL,
    [headLoc4] varchar(50) NOT NULL,
    [headConfigUpdated] smalldatetime NOT NULL DEFAULT ((getdate())),
    CONSTRAINT [PK_headConfig] PRIMARY KEY ([headConfigId]),
    CONSTRAINT [FK_headConfig_eng] FOREIGN KEY ([engId]) REFERENCES [eng] ([engId]),
    CONSTRAINT [FK_headConfig_head] FOREIGN KEY ([headId1]) REFERENCES [head] ([headId]),
    CONSTRAINT [FK_headConfig_head1] FOREIGN KEY ([headId2]) REFERENCES [head] ([headId]),
    CONSTRAINT [FK_headConfig_head2] FOREIGN KEY ([headId3]) REFERENCES [head] ([headId]),
    CONSTRAINT [FK_headConfig_head3] FOREIGN KEY ([headId4]) REFERENCES [head] ([headId])
);
GO


CREATE TABLE [injConfig] (
    [injConfigId] int NOT NULL IDENTITY,
    [engId] int NOT NULL,
    [injId1] int NOT NULL,
    [injLoc1] varchar(50) NOT NULL,
    [injId2] int NULL,
    [injLoc2] varchar(50) NOT NULL,
    [injId3] int NULL,
    [injLoc3] varchar(50) NOT NULL,
    [injId4] int NULL,
    [injLoc4] varchar(50) NOT NULL,
    [injId5] int NULL,
    [injLoc5] varchar(50) NOT NULL,
    [injId6] int NULL,
    [injLoc6] varchar(50) NOT NULL,
    [injId7] int NULL,
    [injLoc7] varchar(50) NOT NULL,
    [injId8] int NULL,
    [injLoc8] varchar(50) NOT NULL,
    [injId9] int NULL,
    [injLoc9] varchar(50) NOT NULL,
    [injId10] int NULL,
    [injLoc10] varchar(50) NOT NULL,
    [injId11] int NULL,
    [injLoc11] varchar(50) NOT NULL,
    [injId12] int NULL,
    [injLoc12] varchar(50) NOT NULL,
    [injId13] int NULL,
    [injLoc13] varchar(50) NOT NULL,
    [injId14] int NULL,
    [injLoc14] varchar(50) NOT NULL,
    [injId15] int NULL,
    [injLoc15] varchar(50) NOT NULL,
    [injId16] int NULL,
    [injLoc16] varchar(50) NOT NULL,
    [injId17] int NULL,
    [injLoc17] varchar(50) NOT NULL,
    [injId18] int NULL,
    [injLoc18] varchar(50) NOT NULL,
    [injId19] int NULL,
    [injLoc19] varchar(50) NOT NULL,
    [injId20] int NULL,
    [injLoc20] varchar(50) NOT NULL,
    [injId21] int NULL,
    [injLoc21] varchar(50) NOT NULL,
    [injId22] int NULL,
    [injLoc22] varchar(50) NOT NULL,
    [injId23] int NULL,
    [injLoc23] varchar(50) NOT NULL,
    [injId24] int NULL,
    [injLoc24] varchar(50) NOT NULL,
    [injConfigUpdated] smalldatetime NOT NULL DEFAULT ((getdate())),
    CONSTRAINT [PK_injConfig] PRIMARY KEY ([injConfigId]),
    CONSTRAINT [FK_injConfig_eng] FOREIGN KEY ([engId]) REFERENCES [eng] ([engId]),
    CONSTRAINT [FK_injConfig_inj] FOREIGN KEY ([injId1]) REFERENCES [inj] ([injId]),
    CONSTRAINT [FK_injConfig_inj1] FOREIGN KEY ([injId2]) REFERENCES [inj] ([injId]),
    CONSTRAINT [FK_injConfig_inj10] FOREIGN KEY ([injId11]) REFERENCES [inj] ([injId]),
    CONSTRAINT [FK_injConfig_inj11] FOREIGN KEY ([injId12]) REFERENCES [inj] ([injId]),
    CONSTRAINT [FK_injConfig_inj2] FOREIGN KEY ([injId3]) REFERENCES [inj] ([injId]),
    CONSTRAINT [FK_injConfig_inj3] FOREIGN KEY ([injId4]) REFERENCES [inj] ([injId]),
    CONSTRAINT [FK_injConfig_inj4] FOREIGN KEY ([injId5]) REFERENCES [inj] ([injId]),
    CONSTRAINT [FK_injConfig_inj5] FOREIGN KEY ([injId6]) REFERENCES [inj] ([injId]),
    CONSTRAINT [FK_injConfig_inj6] FOREIGN KEY ([injId7]) REFERENCES [inj] ([injId]),
    CONSTRAINT [FK_injConfig_inj7] FOREIGN KEY ([injId8]) REFERENCES [inj] ([injId]),
    CONSTRAINT [FK_injConfig_inj8] FOREIGN KEY ([injId9]) REFERENCES [inj] ([injId]),
    CONSTRAINT [FK_injConfig_inj9] FOREIGN KEY ([injId10]) REFERENCES [inj] ([injId])
);
GO


CREATE TABLE [pistonConfig] (
    [pistonConfigId] int NOT NULL IDENTITY,
    [engId] int NOT NULL,
    [pistonId1] int NULL,
    [pistonLoc1] varchar(50) NOT NULL,
    [pistonId2] int NULL,
    [pistonLoc2] varchar(50) NOT NULL,
    [pistonId3] int NULL,
    [pistonLoc3] varchar(50) NOT NULL,
    [pistonId4] int NULL,
    [pistonLoc4] varchar(50) NOT NULL,
    [pistonId5] int NULL,
    [pistonLoc5] varchar(50) NOT NULL,
    [pistonId6] int NULL,
    [pistonLoc6] varchar(50) NOT NULL,
    [pistonId7] int NULL,
    [pistonLoc7] varchar(50) NOT NULL,
    [pistonId8] int NULL,
    [pistonLoc8] varchar(50) NOT NULL,
    [pistonId9] int NULL,
    [pistonLoc9] varchar(50) NOT NULL,
    [pistonId10] int NULL,
    [pistonLoc10] varchar(50) NOT NULL,
    [pistonId11] int NULL,
    [pistonLoc11] varchar(50) NOT NULL,
    [pistonId12] int NULL,
    [pistonLoc12] varchar(50) NOT NULL,
    [pistonConfigUpdated] smalldatetime NOT NULL DEFAULT ((getdate())),
    CONSTRAINT [PK_pistonConfig] PRIMARY KEY ([pistonConfigId]),
    CONSTRAINT [FK_pistonConfig_eng] FOREIGN KEY ([engId]) REFERENCES [eng] ([engId]),
    CONSTRAINT [FK_pistonConfig_piston] FOREIGN KEY ([pistonId1]) REFERENCES [piston] ([pistonId]),
    CONSTRAINT [FK_pistonConfig_piston1] FOREIGN KEY ([pistonId2]) REFERENCES [piston] ([pistonId]),
    CONSTRAINT [FK_pistonConfig_piston10] FOREIGN KEY ([pistonId11]) REFERENCES [piston] ([pistonId]),
    CONSTRAINT [FK_pistonConfig_piston11] FOREIGN KEY ([pistonId12]) REFERENCES [piston] ([pistonId]),
    CONSTRAINT [FK_pistonConfig_piston2] FOREIGN KEY ([pistonId3]) REFERENCES [piston] ([pistonId]),
    CONSTRAINT [FK_pistonConfig_piston3] FOREIGN KEY ([pistonId4]) REFERENCES [piston] ([pistonId]),
    CONSTRAINT [FK_pistonConfig_piston4] FOREIGN KEY ([pistonId5]) REFERENCES [piston] ([pistonId]),
    CONSTRAINT [FK_pistonConfig_piston5] FOREIGN KEY ([pistonId6]) REFERENCES [piston] ([pistonId]),
    CONSTRAINT [FK_pistonConfig_piston6] FOREIGN KEY ([pistonId7]) REFERENCES [piston] ([pistonId]),
    CONSTRAINT [FK_pistonConfig_piston7] FOREIGN KEY ([pistonId8]) REFERENCES [piston] ([pistonId]),
    CONSTRAINT [FK_pistonConfig_piston8] FOREIGN KEY ([pistonId9]) REFERENCES [piston] ([pistonId]),
    CONSTRAINT [FK_pistonConfig_piston9] FOREIGN KEY ([pistonId10]) REFERENCES [piston] ([pistonId])
);
GO


CREATE TABLE [testRecord] (
    [testRecordId] int NOT NULL IDENTITY,
    [engId] int NOT NULL,
    [testTitle] varchar(max) NOT NULL,
    [testNo] int NOT NULL,
    [wisNo] int NOT NULL,
    [testRecordDesc] varchar(max) NOT NULL,
    [testRecordUpdated] smalldatetime NOT NULL DEFAULT ((getdate())),
    [employeeId] int NOT NULL,
    [cellHours] decimal(18,2) NOT NULL,
    [emsCalibration] varchar(max) NOT NULL,
    CONSTRAINT [PK_testRecord] PRIMARY KEY ([testRecordId]),
    CONSTRAINT [FK__testRecor__emplo__3EC8DC05] FOREIGN KEY ([employeeId]) REFERENCES [employees] ([employeeId]),
    CONSTRAINT [FK_testRecord_eng] FOREIGN KEY ([engId]) REFERENCES [eng] ([engId])
);
GO


CREATE TABLE [turbConfig] (
    [turbConfigId] int NOT NULL IDENTITY,
    [engId] int NOT NULL,
    [turbId1] int NULL,
    [turbLoc1] varchar(50) NOT NULL,
    [turbId2] int NULL,
    [turbLoc2] varchar(50) NOT NULL,
    [turbId3] int NULL,
    [turbLoc3] varchar(50) NOT NULL,
    [turbId4] int NULL,
    [turbLoc4] varchar(50) NOT NULL,
    [turbConfigUpdated] smalldatetime NOT NULL DEFAULT ((getdate())),
    CONSTRAINT [PK_turbConfig] PRIMARY KEY ([turbConfigId]),
    CONSTRAINT [FK__turbConfig__turbo1] FOREIGN KEY ([turbId2]) REFERENCES [turbo] ([turbId]),
    CONSTRAINT [FK__turbConfig__turbo2] FOREIGN KEY ([turbId4]) REFERENCES [turbo] ([turbId]),
    CONSTRAINT [FK__turbConfig__turbo3] FOREIGN KEY ([turbId3]) REFERENCES [turbo] ([turbId]),
    CONSTRAINT [FK__turbConfig__turbo4] FOREIGN KEY ([turbId1]) REFERENCES [turbo] ([turbId]),
    CONSTRAINT [FK_turbConfig_eng] FOREIGN KEY ([engId]) REFERENCES [eng] ([engId])
);
GO


CREATE TABLE [engHealth] (
    [engHealthId] int NOT NULL IDENTITY,
    [testRecordId] int NOT NULL,
    [engHealthDesc] varchar(max) NOT NULL,
    [engHealthTestNo] int NOT NULL,
    [engHealthUpdated] smalldatetime NOT NULL DEFAULT ((getdate())),
    [plugCond1] varchar(max) NOT NULL,
    [plugCond2] varchar(max) NOT NULL,
    [plugCond3] varchar(max) NOT NULL,
    [plugCond4] varchar(max) NOT NULL,
    [plugCond5] varchar(max) NOT NULL,
    [plugCond6] varchar(max) NOT NULL,
    [plugCond7] varchar(max) NOT NULL,
    [plugCond8] varchar(max) NOT NULL,
    [plugCond9] varchar(max) NOT NULL,
    [plugCond10] varchar(max) NOT NULL,
    [plugCond11] varchar(max) NOT NULL,
    [plugCond12] varchar(max) NOT NULL,
    [compressCyl1] decimal(4,1) NULL,
    [compressCyl2] decimal(4,1) NULL,
    [compressCyl3] decimal(4,1) NULL,
    [compressCyl4] decimal(4,1) NULL,
    [compressCyl5] decimal(4,1) NULL,
    [compressCyl6] decimal(4,1) NULL,
    [compressCyl7] decimal(4,1) NULL,
    [compressCyl8] decimal(4,1) NULL,
    [compressCyl9] decimal(4,1) NULL,
    [compressCyl10] decimal(4,1) NULL,
    [compressCyl11] decimal(4,1) NULL,
    [compressCyl12] decimal(4,1) NULL,
    [leakCyl1] decimal(4,1) NULL,
    [leakCyl2] decimal(4,1) NULL,
    [leakCyl3] decimal(4,1) NULL,
    [leakCyl4] decimal(4,1) NULL,
    [leakCyl5] decimal(4,1) NULL,
    [leakCyl6] decimal(4,1) NULL,
    [leakCyl7] decimal(4,1) NULL,
    [leakCyl8] decimal(4,1) NULL,
    [leakCyl9] decimal(4,1) NULL,
    [leakCyl10] decimal(4,1) NULL,
    [leakCyl11] decimal(4,1) NULL,
    [leakCyl12] decimal(4,1) NULL,
    [plugGap1] decimal(4,2) NULL,
    [plugGap2] decimal(4,2) NULL,
    [plugGap3] decimal(4,2) NULL,
    [plugGap4] decimal(4,2) NULL,
    [plugGap5] decimal(4,2) NULL,
    [plugGap6] decimal(4,2) NULL,
    [plugGap7] decimal(4,2) NULL,
    [plugGap8] decimal(4,2) NULL,
    [plugGap9] decimal(4,2) NULL,
    [plugGap10] decimal(4,2) NULL,
    [plugGap11] decimal(4,2) NULL,
    [plugGap12] decimal(4,2) NULL,
    [plugTorque1] decimal(4,2) NULL,
    [plugTorque2] decimal(4,2) NULL,
    [plugTorque3] decimal(4,2) NULL,
    [plugTorque4] decimal(4,2) NULL,
    [plugTorque5] decimal(4,2) NULL,
    [plugTorque6] decimal(4,2) NULL,
    [plugTorque7] decimal(4,2) NULL,
    [plugTorque8] decimal(4,2) NULL,
    [plugTorque9] decimal(4,2) NULL,
    [plugTorque10] decimal(4,2) NULL,
    [plugTorque11] decimal(4,2) NULL,
    [plugTorque12] decimal(4,2) NULL,
    CONSTRAINT [PK_engHealth] PRIMARY KEY ([engHealthId]),
    CONSTRAINT [FK__engHealth__testRecord] FOREIGN KEY ([testRecordId]) REFERENCES [testRecord] ([testRecordId])
);
GO


CREATE TABLE [oil] (
    [oilId] int NOT NULL IDENTITY,
    [engId] int NOT NULL,
    [oilUpdated] smalldatetime NOT NULL DEFAULT ((getdate())),
    [oilAdded] decimal(4,2) NULL,
    [oilRemoved] decimal(4,2) NULL,
    [oilTypeId] int NOT NULL,
    [employeeId] int NULL,
    [oilTestNo] int NULL,
    [oilCellHours] decimal(18,2) NULL,
    [testRecordId] int NULL,
    CONSTRAINT [PK_oil] PRIMARY KEY ([oilId]),
    CONSTRAINT [FK__oil__employee] FOREIGN KEY ([employeeId]) REFERENCES [employees] ([employeeId]),
    CONSTRAINT [FK__oil__eng] FOREIGN KEY ([engId]) REFERENCES [eng] ([engId]),
    CONSTRAINT [FK__oil__oilType] FOREIGN KEY ([oilTypeId]) REFERENCES [oilType] ([oilTypeId]),
    CONSTRAINT [FK__oil__testRecord] FOREIGN KEY ([testRecordId]) REFERENCES [testRecord] ([testRecordId])
);
GO


CREATE TABLE [oilMeas] (
    [oilMeasId] int NOT NULL IDENTITY,
    [oilId] int NOT NULL,
    [oilSampleTaken] smalldatetime NOT NULL DEFAULT ((getdate())),
    [oilMeasType] varchar(50) NOT NULL,
    [oilBottleCode] varchar(50) NOT NULL,
    [oilSampleAnalysed] smalldatetime NULL,
    [oilMeasCellHours] decimal(18,2) NOT NULL,
    [oilMeasTestNo] int NOT NULL,
    [employeeId] int NOT NULL,
    [testRecordId] int NOT NULL,
    CONSTRAINT [PK_oilMeas] PRIMARY KEY ([oilMeasId]),
    CONSTRAINT [FK__oilMeas__testRecord] FOREIGN KEY ([testRecordId]) REFERENCES [testRecord] ([testRecordId]),
    CONSTRAINT [FK_oilMeas_oil] FOREIGN KEY ([oilId]) REFERENCES [oil] ([oilId])
);
GO


CREATE TABLE [OilSample] (
    [OilSampleID] int NOT NULL IDENTITY,
    [oilMeasId] int NOT NULL,
    [ElementsID] int NOT NULL,
    [OilsampleValue] decimal(18,5) NOT NULL,
    CONSTRAINT [PK_OilSample] PRIMARY KEY ([OilSampleID]),
    CONSTRAINT [FK_OilSample_OilSampleElements] FOREIGN KEY ([ElementsID]) REFERENCES [OilSampleElements] ([ElementsID]),
    CONSTRAINT [FK_OilSample_oilMeas] FOREIGN KEY ([oilMeasId]) REFERENCES [oilMeas] ([oilMeasId])
);
GO


CREATE INDEX [IX_aveData_aveFileId] ON [aveData] ([aveFileId]);
GO


CREATE INDEX [IX_cam_camTypeId] ON [cam] ([camTypeId]);
GO


CREATE INDEX [IX_camConfig_camId1] ON [camConfig] ([camId1]);
GO


CREATE INDEX [IX_camConfig_camId2] ON [camConfig] ([camId2]);
GO


CREATE INDEX [IX_camConfig_camId3] ON [camConfig] ([camId3]);
GO


CREATE INDEX [IX_camConfig_camId4] ON [camConfig] ([camId4]);
GO


CREATE INDEX [IX_camConfig_engId] ON [camConfig] ([engId]);
GO


CREATE INDEX [IX_cellChangeChannels_channelCompatibilityId] ON [cellChangeChannels] ([channelCompatibilityId]);
GO


CREATE INDEX [IX_cellChangeChannels_channelNameId] ON [cellChangeChannels] ([channelNameId]);
GO


CREATE INDEX [IX_cellChangeChannels_channelTypesId] ON [cellChangeChannels] ([channelTypesId]);
GO


CREATE INDEX [IX_cellChangeChannels_normNameId] ON [cellChangeChannels] ([normNameId]);
GO


CREATE INDEX [IX_cellChangelog_cellActivityId] ON [cellChangelog] ([cellActivityId]);
GO


CREATE INDEX [IX_cellChangelog_cellChangePIDId] ON [cellChangelog] ([cellChangePIDId]);
GO


CREATE INDEX [IX_cellChangelog_cellComponentId] ON [cellChangelog] ([cellComponentId]);
GO


CREATE INDEX [IX_cellChangelog_cellWorkTypeId] ON [cellChangelog] ([cellWorkTypeId]);
GO


CREATE INDEX [IX_cellChangelog_employeeId] ON [cellChangelog] ([employeeId]);
GO


CREATE INDEX [IX_cellChangelog_locationTypeId] ON [cellChangelog] ([locationTypeId]);
GO


CREATE INDEX [IX_cellChangelog_v3_cellActivityId] ON [cellChangelog_v3] ([cellActivityId]);
GO


CREATE INDEX [IX_cellChangelog_v3_cellChangeChannelsId] ON [cellChangelog_v3] ([cellChangeChannelsId]);
GO


CREATE INDEX [IX_cellChangelog_v3_cellChangePIDId] ON [cellChangelog_v3] ([cellChangePIDId]);
GO


CREATE INDEX [IX_cellChangelog_v3_cellComponentId] ON [cellChangelog_v3] ([cellComponentId]);
GO


CREATE INDEX [IX_cellChangelog_v3_cellWorkTypeId] ON [cellChangelog_v3] ([cellWorkTypeId]);
GO


CREATE INDEX [IX_cellChangelog_v3_employeeId] ON [cellChangelog_v3] ([employeeId]);
GO


CREATE INDEX [IX_cellChangelog_v3_locationTypeId] ON [cellChangelog_v3] ([locationTypeId]);
GO


CREATE INDEX [IX_cellChangePID_pidDSwitchId] ON [cellChangePID] ([pidDSwitchId]);
GO


CREATE INDEX [IX_cellChangePID_pidPSwitchId] ON [cellChangePID] ([pidPSwitchId]);
GO


CREATE INDEX [IX_cellItem_workTypeId] ON [cellItem] ([workTypeId]);
GO


CREATE UNIQUE INDEX [UQ__channelT__A263381CC67FE518] ON [channelTypes] ([channelTypes]);
GO


CREATE INDEX [IX_coolant_coolantTypeId] ON [coolant] ([coolantTypeId]);
GO


CREATE INDEX [IX_coolant_engId] ON [coolant] ([engId]);
GO


CREATE INDEX [IX_dyno_dynoTypeId] ON [dyno] ([dynoTypeId]);
GO


CREATE INDEX [IX_employeePasswordResets_employeeId] ON [employeePasswordResets] ([employeeId]);
GO


CREATE INDEX [IX_employees_projectId] ON [employees] ([projectId]);
GO


CREATE INDEX [IX_eng_employeeId] ON [eng] ([employeeId]);
GO


CREATE INDEX [IX_eng_engTypeId] ON [eng] ([engTypeId]);
GO


CREATE INDEX [IX_eng_locationTypeId] ON [eng] ([locationTypeId]);
GO


CREATE INDEX [IX_eng_projectId] ON [eng] ([projectId]);
GO


CREATE INDEX [IX_engHealth_testRecordId] ON [engHealth] ([testRecordId]);
GO


CREATE INDEX [IX_fuelTankLevels_fuelTankChannelsId] ON [fuelTankLevels] ([fuelTankChannelsId]);
GO


CREATE INDEX [IX_fuelTankLevels_tankTypeId] ON [fuelTankLevels] ([tankTypeId]);
GO


CREATE INDEX [IX_fuelType_tankTypeId] ON [fuelType] ([tankTypeId]);
GO


CREATE INDEX [IX_head_headTypeId] ON [head] ([headTypeId]);
GO


CREATE INDEX [IX_headConfig_engId] ON [headConfig] ([engId]);
GO


CREATE INDEX [IX_headConfig_headId1] ON [headConfig] ([headId1]);
GO


CREATE INDEX [IX_headConfig_headId2] ON [headConfig] ([headId2]);
GO


CREATE INDEX [IX_headConfig_headId3] ON [headConfig] ([headId3]);
GO


CREATE INDEX [IX_headConfig_headId4] ON [headConfig] ([headId4]);
GO


CREATE INDEX [IX_headMeas_headId] ON [headMeas] ([headId]);
GO


CREATE INDEX [IX_headType_manufacturerId] ON [headType] ([manufacturerId]);
GO


CREATE INDEX [IX_inj_injTypeId] ON [inj] ([injTypeId]);
GO


CREATE INDEX [IX_injConfig_engId] ON [injConfig] ([engId]);
GO


CREATE INDEX [IX_injConfig_injId1] ON [injConfig] ([injId1]);
GO


CREATE INDEX [IX_injConfig_injId10] ON [injConfig] ([injId10]);
GO


CREATE INDEX [IX_injConfig_injId11] ON [injConfig] ([injId11]);
GO


CREATE INDEX [IX_injConfig_injId12] ON [injConfig] ([injId12]);
GO


CREATE INDEX [IX_injConfig_injId2] ON [injConfig] ([injId2]);
GO


CREATE INDEX [IX_injConfig_injId3] ON [injConfig] ([injId3]);
GO


CREATE INDEX [IX_injConfig_injId4] ON [injConfig] ([injId4]);
GO


CREATE INDEX [IX_injConfig_injId5] ON [injConfig] ([injId5]);
GO


CREATE INDEX [IX_injConfig_injId6] ON [injConfig] ([injId6]);
GO


CREATE INDEX [IX_injConfig_injId7] ON [injConfig] ([injId7]);
GO


CREATE INDEX [IX_injConfig_injId8] ON [injConfig] ([injId8]);
GO


CREATE INDEX [IX_injConfig_injId9] ON [injConfig] ([injId9]);
GO


CREATE INDEX [IX_injType_manufacturerId] ON [injType] ([manufacturerId]);
GO


CREATE INDEX [IX_liveData_locationTypeID] ON [liveData] ([locationTypeID]);
GO


CREATE INDEX [live_data] ON [liveData1] ([locationTypeId]);
GO


CREATE INDEX [live_data_names] ON [liveData1] ([liveDataChannelId]);
GO


CREATE INDEX [live_data_time] ON [liveData1] ([Time]);
GO


CREATE INDEX [IX_oil_employeeId] ON [oil] ([employeeId]);
GO


CREATE INDEX [IX_oil_engId] ON [oil] ([engId]);
GO


CREATE INDEX [IX_oil_oilTypeId] ON [oil] ([oilTypeId]);
GO


CREATE INDEX [IX_oil_testRecordId] ON [oil] ([testRecordId]);
GO


CREATE INDEX [IX_oilMeas_oilId] ON [oilMeas] ([oilId]);
GO


CREATE INDEX [IX_oilMeas_testRecordId] ON [oilMeas] ([testRecordId]);
GO


CREATE INDEX [IX_OilSample_ElementsID] ON [OilSample] ([ElementsID]);
GO


CREATE INDEX [IX_OilSample_oilMeasId] ON [OilSample] ([oilMeasId]);
GO


CREATE INDEX [IX_pid_pidDSwitchId] ON [pid] ([pidDSwitchId]);
GO


CREATE INDEX [IX_pid_pidPSwitchId] ON [pid] ([pidPSwitchId]);
GO


CREATE INDEX [IX_piston_pistonTypeId] ON [piston] ([pistonTypeId]);
GO


CREATE INDEX [IX_pistonConfig_engId] ON [pistonConfig] ([engId]);
GO


CREATE INDEX [IX_pistonConfig_pistonId1] ON [pistonConfig] ([pistonId1]);
GO


CREATE INDEX [IX_pistonConfig_pistonId10] ON [pistonConfig] ([pistonId10]);
GO


CREATE INDEX [IX_pistonConfig_pistonId11] ON [pistonConfig] ([pistonId11]);
GO


CREATE INDEX [IX_pistonConfig_pistonId12] ON [pistonConfig] ([pistonId12]);
GO


CREATE INDEX [IX_pistonConfig_pistonId2] ON [pistonConfig] ([pistonId2]);
GO


CREATE INDEX [IX_pistonConfig_pistonId3] ON [pistonConfig] ([pistonId3]);
GO


CREATE INDEX [IX_pistonConfig_pistonId4] ON [pistonConfig] ([pistonId4]);
GO


CREATE INDEX [IX_pistonConfig_pistonId5] ON [pistonConfig] ([pistonId5]);
GO


CREATE INDEX [IX_pistonConfig_pistonId6] ON [pistonConfig] ([pistonId6]);
GO


CREATE INDEX [IX_pistonConfig_pistonId7] ON [pistonConfig] ([pistonId7]);
GO


CREATE INDEX [IX_pistonConfig_pistonId8] ON [pistonConfig] ([pistonId8]);
GO


CREATE INDEX [IX_pistonConfig_pistonId9] ON [pistonConfig] ([pistonId9]);
GO


CREATE INDEX [IX_pistonMeas_pistonId] ON [pistonMeas] ([pistonId]);
GO


CREATE INDEX [IX_pistonType_manufacturerId] ON [pistonType] ([manufacturerId]);
GO


CREATE INDEX [IX_serviceMessage_employeeId] ON [serviceMessage] ([employeeId]);
GO


CREATE INDEX [IX_tank_locationTypeId] ON [tank] ([locationTypeId]);
GO


CREATE INDEX [IX_tank_tankTypeId] ON [tank] ([tankTypeId]);
GO


CREATE INDEX [IX_tankMeas_tankTypeId] ON [tankMeas] ([tankTypeId]);
GO


CREATE INDEX [IX_testRecord_employeeId] ON [testRecord] ([employeeId]);
GO


CREATE INDEX [IX_testRecord_engId] ON [testRecord] ([engId]);
GO


CREATE INDEX [IX_turbConfig_engId] ON [turbConfig] ([engId]);
GO


CREATE INDEX [IX_turbConfig_turbId1] ON [turbConfig] ([turbId1]);
GO


CREATE INDEX [IX_turbConfig_turbId2] ON [turbConfig] ([turbId2]);
GO


CREATE INDEX [IX_turbConfig_turbId3] ON [turbConfig] ([turbId3]);
GO


CREATE INDEX [IX_turbConfig_turbId4] ON [turbConfig] ([turbId4]);
GO


CREATE INDEX [IX_turbo_turbTypeId] ON [turbo] ([turbTypeId]);
GO


CREATE INDEX [IX_turbType_boostingTypeId] ON [turbType] ([boostingTypeId]);
GO


CREATE INDEX [IX_turbType_manufacturerId] ON [turbType] ([manufacturerId]);
GO


