# ETL Code Review Tool - Deployment Guide

**Version:** 1.0.0  
**Author:** Rajesh Daggupati  
**Contact:** drajesh@hotmail.com  

---

## Standalone Executable

The application has been built as a **standalone, self-contained executable** that:

✅ **No Installation Required** - Runs without installing .NET 8  
✅ **No Admin Rights Required** - Runs as a normal user  
✅ **Single File** - Everything bundled into one .exe  
✅ **Portable** - Copy to any Windows 10/11 (64-bit) machine  

---

## File Location

**Executable:** `ETL.CodeReview.UI.exe`  
**Path:** `src\ETL.CodeReview.UI\bin\Release\net8.0-windows\win-x64\publish\`  
**Size:** ~245 MB  

---

## System Requirements

- **Operating System:** Windows 10 or Windows 11 (64-bit)
- **Permissions:** Standard user (no admin required)
- **RAM:** 4 GB minimum, 8 GB recommended
- **Disk Space:** 500 MB free space
- **Display:** 1280x720 minimum resolution

---

## Installation Instructions

### Option 1: Run from Current Location

```powershell
cd C:\Users\draje\.gemini\antigravity\scratch\ETL_CodeReview
.\src\ETL.CodeReview.UI\bin\Release\net8.0-windows\win-x64\publish\ETL.CodeReview.UI.exe
```

### Option 2: Copy to Program Files (Recommended)

1. Create folder: `C:\Program Files\ETL Code Review Tool\`
2. Copy `ETL.CodeReview.UI.exe` to that folder
3. Create desktop shortcut:
   - Right-click on `ETL.CodeReview.UI.exe`
   - Select "Create shortcut"
   - Move shortcut to Desktop
   - Rename to "ETL Code Review Tool"

### Option 3: Portable Installation

1. Create folder anywhere (e.g., `C:\Tools\ETL_CodeReview\`)
2. Copy `ETL.CodeReview.UI.exe` to that folder
3. Run directly from there

---

## Data Storage

The application stores its data in:

```
%LocalAppData%\ETL_CodeReview\codereview.db
```

Typical path:
```
C:\Users\[YourUsername]\AppData\Local\ETL_CodeReview\codereview.db
```

This location:
- ✅ Does NOT require admin rights
- ✅ Is automatically created on first run
- ✅ Is user-specific (each Windows user has their own data)
- ✅ Persists across application updates

---

## Distribution

### For Internal Use

Simply copy `ETL.CodeReview.UI.exe` to:
- Network share
- SharePoint
- Email attachment (if size permits)
- USB drive

### For External Distribution

1. **Zip the executable:**
   ```powershell
   Compress-Archive -Path "ETL.CodeReview.UI.exe" -DestinationPath "ETL_CodeReview_v1.0.0.zip"
   ```

2. **Include documentation:**
   - README.md
   - docs/user-guide.md
   - docs/custom-rules-examples.md

3. **Share via:**
   - File sharing service
   - Cloud storage (OneDrive, Google Drive, etc.)
   - Download portal

---

## First Run

When users run the application for the first time:

1. **No UAC Prompt** - Runs as normal user
2. **Database Created** - SQLite database created in `%LocalAppData%`
3. **Ready to Use** - No configuration needed

---

## Security & Permissions

### Application Manifest

The application includes a manifest that explicitly specifies:

```xml
<requestedExecutionLevel level="asInvoker" uiAccess="false" />
```

This means:
- ✅ Runs with the same privileges as the user who launched it
- ✅ Never requests admin elevation
- ✅ No UAC prompt appears
- ✅ Safe for corporate environments with restricted permissions

### File System Access

The application only writes to:
- `%LocalAppData%\ETL_CodeReview\` - Database storage
- User-selected export locations - When exporting Excel/CSV

Both locations are accessible to standard users without admin rights.

---

## Troubleshooting

### "Windows protected your PC" Message

If Windows SmartScreen shows this message:

1. Click "More info"
2. Click "Run anyway"

This is normal for unsigned executables. To avoid this:
- Sign the executable with a code signing certificate (optional)
- Or distribute via trusted internal channels

### Application Won't Start

1. **Check Windows Version:** Must be Windows 10 or 11 (64-bit)
2. **Check Antivirus:** Some antivirus may block unsigned .exe files
3. **Check Disk Space:** Ensure 500 MB free space
4. **Run from Local Drive:** Don't run from network share (copy locally first)

### Database Issues

If database errors occur:

1. Close the application
2. Delete: `%LocalAppData%\ETL_CodeReview\codereview.db`
3. Restart the application (database will be recreated)

---

## Uninstallation

To remove the application:

1. **Delete the executable:**
   - Delete `ETL.CodeReview.UI.exe` from wherever you placed it

2. **Delete user data (optional):**
   - Delete folder: `%LocalAppData%\ETL_CodeReview\`

That's it! No registry entries, no system files, completely clean removal.

---

## Updates

To update to a new version:

1. Close the running application
2. Replace `ETL.CodeReview.UI.exe` with the new version
3. Restart the application

Your data in `%LocalAppData%\ETL_CodeReview\` is preserved.

---

## Corporate Deployment

### Group Policy Deployment

1. Place `ETL.CodeReview.UI.exe` on network share
2. Create shortcut in users' Start Menu via GPO
3. Users can run without admin rights

### SCCM/Intune Deployment

Package as:
- **Application Type:** Win32 app
- **Install Command:** Copy .exe to Program Files
- **Detection Method:** File exists check
- **User Context:** Yes (no admin required)

---

## Support

For questions, issues, or feature requests:

**Author:** Rajesh Daggupati  
**Email:** drajesh@hotmail.com  

---

## License

© 2024 Rajesh Daggupati. All rights reserved.

---

**Built with .NET 8 | Self-Contained | No Admin Required**
