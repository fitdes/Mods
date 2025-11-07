# MODS Database Structure

**Database:** TestEng (SQL Server)  
**Total Tables:** 90+  
**EF Core Version:** 8.0

---

## 🏗️ Core Domain Areas

### 1. **Engine Management** (Primary Domain)

#### **Engines (Eng)**
Central entity tracking individual engines with specifications.

**Key Fields:**
- `EngId` (PK) - Unique engine identifier
- `EngNumb` - Engine number/serial
- `EngDesc` - Description
- `EngTypeId` (FK) → EngType
- `ProjectId` (FK) → Project
- `LocationTypeId` (FK) → LocationType
- `EmployeeId` (FK) → Employees (owner)
- `Capacity` - Engine displacement
- `CylNo` - Number of cylinders
- `Bore`, `Stroke` - Engine geometry
- `Cr` - Compression ratio
- `RodLength`, `CrankOffset`, `PinOffset` - Mechanical specs

**Relationships:**
- Has many: CamConfig, HeadConfig, InjConfig, PistonConfig, TurbConfig, Coolant, Oil, TestRecord

---

### 2. **Engine Components**

#### **Component Categories:**

**Camshafts:**
- `Cam` - Physical camshaft instances (serial numbers)
- `CamType` - Camshaft specifications (part numbers, duration, lift, profile)
- `CamConfig` - Installation configuration per engine (4 cam positions, MOP settings)

**Cylinder Heads:**
- `Head` - Physical head instances
- `HeadType` - Head specifications (part numbers, manufacturer)
- `HeadConfig` - Installation (up to 4 heads per engine)
- `HeadMeas` - Chamber volume measurements (12 cylinders)

**Injectors:**
- `Inj` - Physical injector instances
- `InjType` - Injector specs (part number, max pressure, manufacturer)
- `InjConfig` - Installation (24 injector positions supported!)

**Pistons:**
- `Piston` - Physical piston instances
- `PistonType` - Piston specifications
- `PistonConfig` - Piston installation per engine
- `PistonMeas` - Piston measurements

**Turbochargers:**
- `Turbo` - Physical turbo instances
- `TurbType` - Turbo specifications
- `TurbConfig` - Turbo installation per engine

**Other Components:**
- `Coolant` / `CoolantType` - Coolant management
- `Oil` / `OilType` - Oil tracking per engine/test
- `OilMeas` - Oil measurements

---

### 3. **Test Records & Data**

#### **Test Records (TestRecord)**
Main testing documentation entity.

**Key Fields:**
- `TestRecordId` (PK)
- `EngId` (FK) → Eng
- `EmployeeId` (FK) → Employees
- `TestTitle` - Test name
- `TestNo` - Test number
- `WisNo` - Work instruction number
- `CellHours` - Test cell runtime
- `EmsCalibration` - Engine management calibration

**Related Testing Entities:**
- `EngHealth` - Engine health assessments (compression, leak, plug condition per cylinder)
- `LiveData` / `LiveData1` / `LiveDataCell1` - Real-time test data
- `AveData` - Averaged data from tests
- `AveFile` - Average data file metadata
- `MetaData` - Test metadata

---

### 4. **Oil Sample Analysis**

Complete oil analysis tracking system:

- `OilSample` - Oil sample records
- `OilSampleElements` - Chemical elements tracked (Fe, Cu, Pb, etc.)
- `OilMeas` - Oil measurements
- `Oil` - Oil usage tracking per engine/test
- `OilType` - Oil product specifications

---

### 5. **Fuel Management**

#### **Fuel System:**
- `FuelType` - Comprehensive fuel specifications:
  - Chemical composition (Carbon, Hydrogen, Oxygen)
  - Calorific values (Gross, Net)
  - Octane ratings (RON, MON)
  - Cetane number
  - Distillation curves (IBP, E70, E100, E150, E180, FBP)
  - Sulfur content, FAME content
  - Density, viscosity
  - PDF certificates (stored as bytes)
- `Tank` / `TankType` / `TankMeas` - Fuel tank tracking
- `FuelTankChannels` / `FuelTankLevels` - Fuel level monitoring

---

### 6. **Test Cell Infrastructure**

#### **Dynamometer Management:**
- `Dyno` - Dyno instances per test cell
- `DynoTypeId` - Dyno specifications (manufacturer, model, max power/speed)

#### **Location Tracking:**
- `LocationType` - Test cell locations (Cell 1, Cell 2, etc.)

#### **Channel Configuration:**
Data acquisition channels for test equipment.

- `ChannelNames` - Channel naming
- `ChannelTypes` - Channel type classification (input/output)
- `ChannelCompatibility` - Equipment compatibility (Cadet, DSG, PUMA systems)
- `ChannelCategory` - Channel categorization
- `CellChangeChannels` - Channel configuration changes
- `LiveDataChannelNames` - Live data channel mapping
- `AveDataChannelNames` - Averaged data channel mapping

#### **PID Controllers:**
- `Pid` - PID controller configurations
- `PidSwitch` - PID switch configurations
- `CellChangePid` - PID configuration changes (P, I, D terms, limits)

---

### 7. **Change Tracking & Logging**

Comprehensive audit trail system:

- `CellChangelog` - Main changelog for cell modifications
- `CellChangelogV3` - Version 3 changelog
- `CellActivity` - Activity types
- `CellWorkType` - Work classification
- `CellComponent` - Components being modified
- `CellItem` - Specific items changed
- `CellChangeType` - Type of change

---

### 8. **User Management**

#### **Authentication & Authorization:**
- `Employees` - User accounts
  - Username, password (encrypted)
  - Name, title, email, phone
  - Project assignment
  - Access level
- `EmployeeAccessLevel` - Role definitions
- `EmployeePasswordResets` - Password reset tokens (with expiry)

---

### 9. **Project Management**

- `Project` - Project/program tracking
- `WorkType` - Work type classifications
- `Services` - Service tracking
- `ServiceMessage` - Service messages/notifications

---

### 10. **Reference Data**

#### **WIS (Work Instruction System):**
- `Wis` - Work instructions
- `WisVariation` - Work instruction variations

#### **Manufacturers:**
- `Manufacturer` - Component manufacturer data

#### **Normalization:**
- `NormNames` - Normalized channel names
- `BoostingType` - Boost type classifications

---

## 📊 Database Complexity Metrics

### Scale:
- **Total Entities:** 90+
- **Foreign Key Relationships:** 200+
- **Many-to-Many Relationships:** Multiple (via junction tables)

### Largest Tables (by columns):
1. **InjConfig** - 50+ columns (24 injector positions × 2 fields)
2. **FuelType** - 50+ columns (comprehensive fuel analysis)
3. **EngHealth** - 48+ columns (12 cylinders × 4 measurements)
4. **TestEngContext** - 3,445 lines (EF Core configuration)

### Most Complex Relationships:
1. **Eng** → 8 configuration collections
2. **Employees** → 7 owned collections
3. **TestRecord** → Multiple health and measurement collections

---

## 🔗 Key Relationships Diagram

```
┌──────────────┐
│   Project    │
└──────┬───────┘
       │
       ├─── Employees
       │        │
       │        └─── Eng (Engines)
       │                 │
       │                 ├─── CamConfig ──► Cam ──► CamType
       │                 ├─── HeadConfig ──► Head ──► HeadType
       │                 ├─── InjConfig ──► Inj ──► InjType
       │                 ├─── PistonConfig ──► Piston ──► PistonType
       │                 ├─── TurbConfig ──► Turbo ──► TurbType
       │                 ├─── Coolant ──► CoolantType
       │                 ├─── Oil ──► OilType
       │                 │
       │                 └─── TestRecord
       │                          │
       │                          ├─── EngHealth
       │                          ├─── OilMeas ──► OilSample ──► OilSampleElements
       │                          └─── LiveData
       │
       └─── LocationType (Test Cells)
                 │
                 ├─── Dyno ──► DynoTypeId
                 ├─── CellChangelog
                 └─── Channels Configuration
```

---

## 🎯 Design Patterns Observed

### 1. **Type-Instance Pattern**
Most components follow: `[Component]Type` → `[Component]` → `[Component]Config`
- **Type**: Catalog/specifications (immutable reference data)
- **Instance**: Physical items with serial numbers
- **Config**: Installation configuration per engine

### 2. **Measurement Pattern**
Components with measurements: `[Component]Meas`
- HeadMeas, PistonMeas, OilMeas, TankMeas

### 3. **Audit Trail Pattern**
Extensive change logging:
- CellChangelog captures who, when, what, where
- Multiple versioned tables (CellChangelog vs CellChangelogV3)

### 4. **Multi-Location Support**
Engine components support multiple positions:
- Cams: 4 positions
- Heads: 4 positions
- Injectors: 24 positions
- Shows support for large multi-cylinder engines

---

## 💾 Data Types Used

### Precision Decimals (for measurements):
- `decimal(18, 4)` - High precision for data channels
- `decimal(6, 2)` - Engine geometry (bore, stroke)
- `decimal(4, 2)` - Chemical percentages
- `decimal(4, 1)` - Temperatures, pressures

### DateTime Tracking:
- `smalldatetime` - Most timestamps (minute precision)
- `datetime` - High precision timestamps
- Default values: `getdate()` for audit fields

### Text Fields:
- `varchar` / `nvarchar` - Most text
- `varbinary(max)` - Binary data (PDFs, encrypted passwords)

### Special Fields:
- `DebugColumn` in LiveData - Development/debugging
- MD5 hashes for file deduplication

---

## 🚨 Notable Design Characteristics

### Strengths:
✅ Comprehensive domain coverage  
✅ Excellent audit trail  
✅ Flexible component configuration  
✅ Support for complex multi-cylinder engines  
✅ Real-time and averaged data separation  
✅ File metadata tracking (MD5 hashes)  

### Concerns:
⚠️ Very wide tables (InjConfig: 50+ columns)  
⚠️ Potential normalization issues (repeated column patterns)  
⚠️ No apparent archiving strategy for historical data  
⚠️ Mixed versioning approaches (v3 tables alongside original)  
⚠️ Large DbContext file (3,445 lines - hard to maintain)  

---

## 📋 Common Query Patterns

### Get Full Engine Configuration:
```csharp
var engine = context.Eng
    .Include(e => e.EngType)
    .Include(e => e.Project)
    .Include(e => e.Employee)
    .Include(e => e.CamConfig).ThenInclude(c => c.CamId1Navigation)
    .Include(e => e.HeadConfig)
    .Include(e => e.InjConfig)
    .Include(e => e.PistonConfig)
    .Include(e => e.TurbConfig)
    .Include(e => e.Coolant).ThenInclude(c => c.CoolantType)
    .FirstOrDefault(e => e.EngId == id);
```

### Get Test History:
```csharp
var tests = context.TestRecord
    .Include(t => t.Eng)
    .Include(t => t.Employee)
    .Include(t => t.EngHealth)
    .Include(t => t.OilMeas)
    .Where(t => t.EngId == engineId)
    .OrderByDescending(t => t.TestRecordUpdated);
```

### Get Oil Sample Analysis:
```csharp
var oilAnalysis = context.OilSample
    .Include(o => o.OilMeas)
        .ThenInclude(m => m.TestRecord)
    .Include(o => o.Elements)
    .Where(o => o.OilMeas.TestRecordId == testId);
```

---

## 🔧 Maintenance Recommendations

1. **Split DbContext** into bounded contexts:
   - EngineContext (Eng, Components)
   - TestingContext (TestRecord, LiveData)
   - AdministrationContext (Employees, Projects)
   - InfrastructureContext (Dynos, Cells, Channels)

2. **Refactor wide tables**:
   - InjConfig: Consider JSON column for injector array
   - EngHealth: Consider separate PerCylinderMeasurement table

3. **Add indexes** for common queries:
   - TestRecord.EngId
   - OilSample.OilMeasId
   - CellChangelog.LocationTypeId + Time

4. **Archive strategy**:
   - Implement data retention policies
   - Archive old test data to separate database

5. **Version control**:
   - Consolidate versioned tables (CellChangelog vs V3)
   - Use temporal tables for change history

---

**Last Updated:** November 7, 2025  
**Framework:** Entity Framework Core 8.0  
**Database:** SQL Server (TestEng @ 10.147.131.117)
