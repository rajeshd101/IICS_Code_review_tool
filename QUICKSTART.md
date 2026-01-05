# ETL Code Review Tool - Quick Start Guide

**Version 1.0.0** | **Author:** Rajesh Daggupati | **Email:** drajesh@hotmail.com

---

## 🚀 Get Started in 3 Minutes

### Step 1: Run the Application

**Double-click:** `ETL.CodeReview.UI.exe`

No installation needed! No admin rights required!

---

### Step 2: Create Your First Project

1. Click **"NEW PROJECT"** button
2. Enter:
   - **Project Name:** `My IICS Project`
   - **Description:** `Production workflows`
   - **Platform:** Select `IICS`
3. Click **"CREATE"**

---

### Step 3: Import IICS Code

1. Export your IICS project as a ZIP file from IICS
2. Select your project in the grid
3. Click **"IMPORT IICS ZIP"**
4. Choose your ZIP file
5. Wait for import to complete

---

### Step 4: Run Code Review

1. Go to **"Review"** tab
2. Click **"RUN REVIEW"**
3. Watch the progress log
4. Review completes in seconds!

---

### Step 5: View Results

1. Go to **"Results"** tab
2. See violations organized by severity:
   - 🔴 **Errors** - Must fix
   - 🟡 **Warnings** - Should fix
   - 🔵 **Info** - Nice to have
3. Click **"EXPORT TO EXCEL"** for detailed report

---

## 🎯 Common Tasks

### Configure Rules

1. Click **"CONFIGURE RULES"**
2. Enable/disable rules as needed
3. Click **"SAVE"**

### Add Custom Rule

1. Click **"CONFIGURE RULES"**
2. Click **"ADD CUSTOM RULE"** (green button)
3. Fill in the form:
   - **Rule ID:** `CUSTOM-001`
   - **Rule Name:** `Detect Temporary Mappings`
   - **Condition:** `name.contains("temp")`
   - **Message:** `Mapping contains 'temp'`
4. Click **"ADD RULE"**

### View Rule Details

1. Click **"CONFIGURE RULES"**
2. Click **"View"** button on any rule
3. See all conditions and details

---

## 📊 Understanding Results

### Severity Levels

- **Error** 🔴 - Critical issues, must be fixed before deployment
- **Warning** 🟡 - Best practice violations, should be addressed
- **Info** 🔵 - Suggestions for improvement

### Violation Details

Each violation shows:
- **Object Name** - Which mapping/task has the issue
- **Rule** - Which rule was violated
- **Message** - What's wrong
- **Recommendation** - How to fix it

---

## 💡 Tips & Tricks

### Tip 1: Start with Built-in Rules
Run a review with default rules first to understand your code quality baseline.

### Tip 2: Create Team-Specific Rules
Add custom rules for your team's naming conventions and standards.

### Tip 3: Export for Sharing
Export results to Excel and share with your team for collaborative review.

### Tip 4: Review Before Deployment
Make code review part of your deployment checklist.

### Tip 5: Use View Button
Click "View" on any rule to see exactly what it checks for.

---

## 🆘 Need Help?

### Documentation
- **Full User Guide:** `docs/user-guide.md`
- **Custom Rules Examples:** `docs/custom-rules-examples.md`
- **Deployment Guide:** `DEPLOYMENT.md`

### Support
- **Email:** drajesh@hotmail.com
- **Author:** Rajesh Daggupati

### About
Click the **"About"** button (top-right) to see version info and features.

---

## 📦 What's Included

✅ **10 Built-in Rules** - Ready to use  
✅ **Custom Rules** - Create your own  
✅ **Excel Export** - Professional reports  
✅ **View Rule Details** - See all conditions  
✅ **No Installation** - Just run the .exe  
✅ **No Admin Rights** - Works for all users  

---

**You're ready to improve your IICS code quality!** 🎉

**Developed by Rajesh Daggupati | Version 1.0.0**
