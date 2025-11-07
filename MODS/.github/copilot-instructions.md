# MODS - Engine Management System

## Project Overview
ASP.NET Core 2.2 web application for automotive/engine management, oil sample tracking, and test records.

## Technology Stack
- **Framework**: ASP.NET Core 2.2 (Razor Pages)
- **Database**: Entity Framework Core 2.2 with Proxies
- **Frontend**: React, JavaScript
- **Data Processing**: ExcelDataReader, PDFsharp
- **Referenced Projects**: FormsTablesLib, UtilitiesExtensionsLib

## Application Domain
This application manages:
- Engine configurations and components
- Oil sample data and analysis
- Engine test records
- Alarm checking systems
- Various engine components: boost, cam, coolant, head, injection, pistons

## Development Guidelines
- Target framework: .NET Core 2.2
- Database files (*.db) are excluded from publishing
- PDF outputs stored in wwwroot/pdf/
- Excel import/export functionality available
- React components integrated with ASP.NET Core

## Project Structure
- **Pages/**: Razor Pages for UI
- **wwwroot/**: Static files (CSS, JS, PDFs)
- **FormsTablesLib/**: Custom library for forms and tables
- **UtilitiesExtensionsLib/**: Utility and extension methods
