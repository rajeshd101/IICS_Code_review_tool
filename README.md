# ETL Code Review Tool

**Version:** 1.0.0  
**Author:** Rajesh Daggupati  
**Contact:** drajesh@hotmail.com  
**Release Date:** December 2024  
**Framework:** .NET 8

---

## Overview

The ETL Code Review Tool is a comprehensive static analysis application designed to help teams maintain high-quality Informatica IICS code. It automatically checks your ETL workflows against industry best practices, naming conventions, performance guidelines, and custom team standards.

## Key Features

✅ **10 Built-in Quality Rules** - Pre-configured checks for naming, documentation, error handling, performance, and design  
✅ **Custom Rule Creation** - Create unlimited custom rules with simple expression syntax  
✅ **IICS Metadata Import** - Parse and analyze IICS export ZIP files  
✅ **Excel/CSV Export** - Export violation reports with color coding  
✅ **Configurable Rule Engine** - Enable/disable rules as needed  
✅ **Detailed Violation Reports** - View comprehensive analysis results  

## Installation

### Prerequisites
- Windows 10/11
- .NET 8 Runtime (included with SDK)

### Running the Application

```powershell
cd C:\Users\draje\.gemini\antigravity\scratch\ETL_CodeReview
dotnet run --project src/ETL.CodeReview.UI/ETL.CodeReview.UI.csproj --configuration Release
```

Or run the executable directly:
```powershell
.\src\ETL.CodeReview.UI\bin\Release\net8.0-windows\ETL.CodeReview.UI.exe
```

## Quick Start Guide

1. **Create a Project**
   - Click "NEW PROJECT"
   - Enter project name and select IICS platform
   - Click "CREATE"

2. **Configure Rules** (Optional)
   - Click "CONFIGURE RULES"
   - Enable/disable rules as needed
   - Add custom rules for team-specific standards
   - Click "SAVE"

3. **Import IICS Code**
   - Export your IICS project as a ZIP file
   - Select your project in the grid
   - Click "IMPORT IICS ZIP"
   - Choose your ZIP file

4. **Run Code Review**
   - Go to "Review" tab
   - Click "RUN REVIEW"
   - Watch the progress log

5. **View Results**
   - Go to "Results" tab
   - Review violations by severity
   - Export to Excel or CSV

## Documentation

- **[User Guide](docs/user-guide.md)** - Comprehensive beginner-friendly guide
- **[Rule Examples](docs/rule-examples.md)** - Before/after code examples for all rules
- **[Custom Rules Guide](docs/custom-rules-guide.md)** - How to create custom rules
- **[Custom Rules Examples](docs/custom-rules-examples.md)** - 10 ready-to-use custom rule templates
- **[Walkthrough](C:\Users\draje\.gemini\antigravity\brain\81573531-0224-46e8-b6aa-5b0c6720c2cd\walkthrough.md)** - Implementation details and technical overview

## Built-in Rules

### Naming Rules (2)
- **NAMING-001**: Mapping Naming Convention
- **NAMING-002**: Task Naming Convention

### Documentation Rules (1)
- **DOC-001**: Mandatory Description

### Error Handling Rules (1)
- **ERROR-001**: Error Handling Configuration

### Performance Rules (4)
- **PERF-001**: Unconnected Ports
- **PERF-002**: Filter Pushdown Optimization
- **PERF-003**: Lookup Caching
- **PERF-004**: Excessive Transformations

### Design Rules (2)
- **DESIGN-001**: Data Type Consistency
- **DESIGN-002**: Parameter Usage

## Custom Rules

Create your own rules using simple expressions:

**Example:**
```
Condition: name.contains("temp")
Message: Mapping contains 'temp' - may be temporary code
```

See [Custom Rules Examples](docs/custom-rules-examples.md) for 10 ready-to-use templates.

## Technology Stack

- **.NET 8** - Application framework
- **WPF** - Desktop UI
- **Entity Framework Core 8** - ORM
- **SQLite** - Local database
- **ClosedXML** - Excel export

## Database

The application uses SQLite for local storage:
- **Location**: `%LocalAppData%\ETL_CodeReview\codereview.db`
- **Auto-created**: Database is created automatically on first run
- **Schema**: Includes tables for projects, mappings, tasks, violations, and review runs

## Support

For questions, issues, or feature requests:

**Email:** drajesh@hotmail.com  
**Author:** Rajesh Daggupati

## License

© 2024 Rajesh Daggupati. All rights reserved.

## Version History

### Version 1.0.0 (December 2024)
- Initial release
- 10 built-in quality rules
- Custom rule creation with expression syntax
- IICS metadata import
- Excel/CSV export
- Rule configuration UI
- View rule details
- SQLite database storage

---

**Developed by Rajesh Daggupati**  
**Contact: drajesh@hotmail.com**
