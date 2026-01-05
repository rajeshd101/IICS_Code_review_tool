# ETL Code Review Tool - Complete User Guide

## Welcome, Dear Student! 📚

Welcome to the ETL Code Review Tool! Think of this tool as your personal teaching assistant for Informatica development. Just as a professor reviews your assignments to help you improve, this tool reviews your ETL code to help you write better, more efficient data integration workflows.

This guide will walk you through everything step-by-step, assuming no prior knowledge. Let's begin your journey!

---

## Table of Contents

1. [What is This Tool?](#what-is-this-tool)
2. [Why Do You Need It?](#why-do-you-need-it)
3. [Getting Started](#getting-started)
4. [Understanding the Interface](#understanding-the-interface)
5. [Your First Code Review](#your-first-code-review)
6. [Understanding the Rules](#understanding-the-rules)
7. [Interpreting Results](#interpreting-results)
8. [Best Practices](#best-practices)
9. [Troubleshooting](#troubleshooting)
10. [Glossary](#glossary)

---

## What is This Tool?

### The Simple Explanation

Imagine you're writing an essay. Before submitting it, you'd want someone to check for:
- Spelling and grammar errors
- Proper structure and organization
- Clarity of your arguments
- Consistency in formatting

The ETL Code Review Tool does the same thing, but for your **Informatica IICS** code! It automatically checks your data integration workflows (called "mappings") for common mistakes, performance issues, and best practices violations.

### The Technical Explanation

This is a **static analysis tool** that:
- Imports your Informatica IICS export files
- Parses the metadata (the structure and configuration of your mappings)
- Runs 10 different quality checks (called "rules")
- Reports any violations or areas for improvement
- Helps you maintain consistent, high-quality ETL code

---

## Why Do You Need It?

### Lesson 1: The Cost of Poor Code Quality

Let me tell you a story. Imagine a student who writes code without following naming conventions. Six months later, they need to modify that code but can't remember what "temp_tbl_1" was supposed to do. They waste hours trying to understand their own work!

Similarly, in ETL development:

**Without Code Review:**
- ❌ Mappings run slowly because filters are in the wrong place
- ❌ Jobs fail silently because error handling wasn't configured
- ❌ Team members can't understand each other's code
- ❌ Maintenance becomes a nightmare

**With Code Review:**
- ✅ Catch performance issues before they reach production
- ✅ Ensure consistent naming and documentation
- ✅ Verify error handling is properly configured
- ✅ Maintain team coding standards automatically

### Lesson 2: Prevention vs. Cure

As your professor would say: "An ounce of prevention is worth a pound of cure."

Finding a bug during development takes **minutes**.  
Finding the same bug in production takes **hours** or **days**.

This tool helps you find issues during development!

---

## Getting Started

### Prerequisites (What You Need)

Before we begin, make sure you have:

1. **Windows Computer** - This is a Windows desktop application
2. **Informatica IICS Access** - You need to be able to export your projects
3. **Basic Understanding** - Familiarity with Informatica mappings and tasks

### Installation

**Good news!** If you're reading this, the tool is already installed. Here's how to start it:

1. Open **PowerShell** or **Command Prompt**
2. Navigate to the project folder:
   ```powershell
   cd C:\Users\draje\.gemini\antigravity\scratch\ETL_CodeReview
   ```
3. Run the application:
   ```powershell
   dotnet run --project src/ETL.CodeReview.UI/ETL.CodeReview.UI.csproj
   ```
4. The application window will appear!

### First Launch

When you first launch the tool, you'll see an empty window. Don't worry - this is normal! Think of it like opening a new textbook. You need to add content before you can study it.

---

## Understanding the Interface

Let's take a tour of your new classroom! The application has **three main tabs**, like chapters in a textbook.

### Tab 1: Projects 📁

**Think of this as:** Your course syllabus - where you organize your work.

**What you see:**
- **NEW PROJECT** button - Creates a new review project
- **IMPORT IICS ZIP** button - Loads your Informatica code
- **CONFIGURE RULES** button - Chooses which quality checks to run
- **Projects Grid** - Lists all your projects

**Key Concept:** A "project" is like a folder that contains all the code you want to review. You might have one project per application, or one per team.

### Tab 2: Review ▶️

**Think of this as:** The grading room - where the actual review happens.

**What you see:**
- **RUN REVIEW** button - Starts the code analysis
- **Progress Bar** - Shows the review is running
- **Log Console** - Real-time output showing what's being checked

**Key Concept:** This is where the "magic" happens. The tool reads your code and applies all the rules you've configured.

### Tab 3: Results 📊

**Think of this as:** Your report card - where you see what needs improvement.

**What you see:**
- **Summary Cards** - Quick statistics (Total violations, Errors, Warnings, Info)
- **Violations Grid** - Detailed list of every issue found
- **Export Buttons** - Save results to Excel or CSV

**Key Concept:** Not all violations are equal! Errors are serious, warnings are important, and info items are suggestions.

---

## Your First Code Review

### Step-by-Step Tutorial

Let's walk through a complete code review together. I'll be your guide!

#### Step 1: Export Your Code from IICS

**In Informatica IICS:**

1. Log into your IICS organization
2. Go to **Explore** → Select your project folder
3. Click the **Actions** menu (three dots)
4. Select **Export**
5. Choose **Include Dependencies** (recommended)
6. Click **Export**
7. Save the ZIP file to your computer (e.g., `MyProject_Export.zip`)

**Professor's Note:** The ZIP file contains JSON files that describe your mappings, tasks, and workflows. Think of it as a blueprint of your ETL code.

#### Step 2: Create a Project

**In the ETL Code Review Tool:**

1. Click the **Projects** tab (if not already there)
2. Click **NEW PROJECT** button
3. Fill in the form:
   - **Project Name**: Give it a meaningful name (e.g., "Sales Data Integration")
   - **Platform**: Select "IICS" from the dropdown
   - **Description**: Optional, but helpful! (e.g., "Monthly sales reporting ETL")
4. Click **CREATE**

**Professor's Note:** Good naming is crucial! Use names that clearly describe what the project does. Future you will thank present you!

#### Step 3: Configure Your Rules (Optional but Recommended)

Before importing, let's decide which quality checks to run:

1. Click **CONFIGURE RULES** button
2. You'll see a list of 10 rules with checkboxes
3. For your first review, I recommend **enabling all rules**
4. Click **SAVE**

**Professor's Note:** We'll learn about each rule in detail later. For now, think of them as different types of quality checks - like checking grammar, spelling, and structure in an essay.

#### Step 4: Import Your Code

1. Select your project in the grid (click on the row)
2. Click **IMPORT IICS ZIP** button
3. Browse to your exported ZIP file
4. Click **Open**
5. Watch the status bar - it will show progress like:
   - "Extracting ZIP file..."
   - "Parsing mappings..."
   - "Parsing tasks..."
   - "Import completed: 15 mappings, 12 tasks"

**Professor's Note:** The tool is reading your JSON files and converting them into a format it can analyze. This is like translating a book into a language you can understand.

#### Step 5: Run the Review

1. Click the **Review** tab
2. Click **RUN REVIEW** button
3. Watch the log console - you'll see messages like:
   ```
   [10:30:15] Starting code review...
   [10:30:16] Checking mapping: m_Load_Customer_Data
   [10:30:16] Running rule: Mapping Naming Convention
   [10:30:16] Running rule: Mandatory Description
   [10:30:17] Found 3 violations in m_Load_Customer_Data
   ...
   [10:30:25] === REVIEW COMPLETED ===
   [10:30:25] Total Violations: 47
   [10:30:25] Errors: 5
   [10:30:25] Warnings: 28
   [10:30:25] Info: 14
   ```

**Professor's Note:** The review typically takes 10-30 seconds, depending on how many mappings you have. Be patient!

#### Step 6: Review the Results

1. Click the **Results** tab
2. Look at the summary cards at the top:
   - **Total Violations**: How many issues were found
   - **Errors**: Serious problems that should be fixed immediately
   - **Warnings**: Important issues that should be addressed
   - **Info**: Suggestions for improvement

3. Scroll down to see the detailed violations grid
4. Each row shows:
   - **Severity**: Error, Warning, or Info
   - **Object Type**: Mapping, MappingTask, etc.
   - **Object Name**: Which specific object has the issue
   - **Rule**: Which quality check found it
   - **Message**: What the problem is

**Professor's Note:** Start with Errors first! They're like failing grades - fix them before moving to warnings.

#### Step 7: Export Your Results

1. Click **EXPORT TO EXCEL** or **EXPORT TO CSV**
2. Choose where to save the file
3. Click **Save**
4. Open the file in Excel to share with your team or track progress

**Professor's Note:** Excel export includes color coding - red for errors, orange for warnings, blue for info. Very helpful for presentations!

---

## Understanding the Rules

Let me explain each of the 10 quality checks in detail. Think of these as different aspects of good coding practice.

### Category 1: Naming Rules (2 rules)

#### Rule 1: Mapping Naming Convention (NAMING-001)

**What it checks:** Whether your mapping names follow proper standards.

**Why it matters:** Imagine a library where books have random names like "Book1", "temp", "final_FINAL_v2". You'd never find anything! Same with mappings.

**Common violations:**
- ❌ `mapping 1` - Contains spaces
- ❌ `m` - Too short (less than 3 characters)
- ❌ `this_is_a_very_long_mapping_name_that_exceeds_the_maximum_length_limit` - Too long

**Best practice:**
- ✅ `m_Load_Customer_Data` - Clear, descriptive, follows convention
- ✅ `m_Transform_Sales_Summary` - Prefix indicates it's a mapping

**Professor's Tip:** Establish a naming convention with your team and stick to it! Common patterns:
- `m_` prefix for mappings
- `mt_` prefix for mapping tasks
- Use underscores instead of spaces
- Be descriptive but concise

#### Rule 2: Task Naming Convention (NAMING-002)

**What it checks:** Whether your mapping task names follow standards.

**Why it matters:** Tasks are how you run mappings. Clear names help operations teams know what each job does.

**Common violations:**
- ❌ `Task 1` - Contains spaces
- ❌ `Load_Customer` - Missing `_Task` suffix

**Best practice:**
- ✅ `mt_Load_Customer_Data_Task` - Clear and follows convention
- ✅ `mt_Daily_Sales_Refresh_Task` - Indicates frequency and purpose

### Category 2: Documentation Rules (1 rule)

#### Rule 3: Mandatory Description (DOC-001)

**What it checks:** Whether your objects have descriptions.

**Why it matters:** Remember that essay analogy? A description is like an abstract - it tells others (and future you) what this code does.

**Common violations:**
- ❌ Empty description field
- ❌ Description: "mapping" - Too vague, not helpful

**Best practice:**
- ✅ "Loads customer master data from Oracle source to Snowflake target. Runs daily at 2 AM. Includes SCD Type 2 logic for tracking changes."

**Professor's Tip:** Write descriptions as if explaining to a new team member. Include:
- What data is being moved
- Where it comes from and goes to
- When it runs
- Any special logic or transformations

### Category 3: Error Handling Rules (1 rule)

#### Rule 4: Error Handling Configuration (ERROR-001)

**What it checks:** Whether your mapping tasks have proper error logging configured.

**Why it matters:** When a job fails at 3 AM, you need to know WHY. Proper error handling is like having a flight recorder on an airplane.

**Common violations:**
- ❌ No error log configured
- ❌ Error threshold set to 0 (job stops on first error)

**Best practice:**
- ✅ Error log table configured (e.g., `ERROR_LOG_TABLE`)
- ✅ Reasonable error threshold (e.g., 100 errors before stopping)
- ✅ Pre-session and post-session SQL for notifications

**Professor's Tip:** Always configure error logging! It's like insurance - you hope you never need it, but you'll be glad it's there when something goes wrong.

### Category 4: Performance Rules (4 rules)

#### Rule 5: Unconnected Ports (PERF-001)

**What it checks:** Transformations with ports that aren't connected to anything.

**Why it matters:** Unconnected ports waste resources. It's like carrying an empty backpack - unnecessary weight!

**Common violations:**
- ❌ Expression transformation with 10 ports, but only 5 are connected

**Best practice:**
- ✅ Remove unused ports
- ✅ Or mark them as "Unused" in the description if keeping for future use

**Professor's Tip:** Clean up your transformations! Delete what you don't need. Your mappings will run faster and be easier to understand.

#### Rule 6: Filter Pushdown (PERF-002)

**What it checks:** Whether filters are placed BEFORE expensive operations.

**Why it matters:** Imagine you're baking cookies. Would you:
- A) Mix all ingredients, bake everything, then throw away half the cookies?
- B) Measure out only what you need first, then bake?

Obviously B! Same principle applies to data.

**Common violations:**
- ❌ Filter AFTER a Lookup transformation
- ❌ Filter AFTER a Joiner transformation

**Best practice:**
- ✅ Filter BEFORE Lookup - reduces rows to look up
- ✅ Filter BEFORE Joiner - reduces rows to join

**Professor's Tip:** The earlier you filter, the less data flows through your mapping. Less data = faster processing!

#### Rule 7: Lookup Caching (PERF-003)

**What it checks:** Whether lookup transformations have caching enabled.

**Why it matters:** Lookups are like looking up words in a dictionary. Would you rather:
- A) Keep the dictionary on your desk (cached)
- B) Walk to the library every time you need a word (uncached)

Caching is MUCH faster!

**Common violations:**
- ❌ Caching disabled on a lookup used 1000 times
- ❌ No caching configuration specified

**Best practice:**
- ✅ Enable caching for small to medium lookup tables
- ✅ Use dynamic caching if lookup data changes during the session
- ✅ Only disable caching for very large lookup tables (millions of rows)

**Professor's Tip:** Default to cached lookups. Only use uncached if you have a specific reason (like a 100 million row lookup table).

#### Rule 8: Excessive Transformations (PERF-004)

**What it checks:** Whether a mapping has too many transformations (default threshold: 20).

**Why it matters:** A mapping with 50 transformations is like a run-on sentence - technically possible, but hard to read and maintain.

**Common violations:**
- ❌ Mapping with 35 transformations doing multiple unrelated tasks

**Best practice:**
- ✅ Break complex mappings into smaller, focused pieces
- ✅ Use mapplets for reusable logic
- ✅ Keep each mapping focused on one business task

**Professor's Tip:** If your mapping is getting complex, ask yourself: "Am I trying to do too much in one place?" Consider splitting it up.

### Category 5: Design Rules (2 rules)

#### Rule 9: Data Type Consistency (DESIGN-001)

**What it checks:** Whether connected ports have compatible data types.

**Why it matters:** Connecting a NUMBER port to a VARCHAR port is like trying to fit a square peg in a round hole - it might work, but you'll lose precision or get errors.

**Common violations:**
- ❌ NUMBER(10,2) connected to VARCHAR(50) - implicit conversion
- ❌ DATE connected to STRING - loses date functionality

**Best practice:**
- ✅ Match data types exactly when possible
- ✅ Use explicit conversion transformations when types must change
- ✅ Document why conversions are necessary

**Professor's Tip:** Implicit conversions can cause subtle bugs. Be explicit about your data type transformations!

#### Rule 10: Parameter Usage (DESIGN-002)

**What it checks:** Whether parameters are used consistently.

**Why it matters:** Parameters make your code flexible. They're like variables in a math equation - change the value, and the whole calculation adjusts.

**Common violations:**
- ❌ Hardcoded values instead of parameters
- ❌ Inconsistent parameter naming

**Best practice:**
- ✅ Use parameters for environment-specific values (server names, file paths)
- ✅ Use parameters for values that change (date ranges, batch IDs)
- ✅ Follow a naming convention for parameters

**Professor's Tip:** If you find yourself changing the same value in multiple places when moving from Dev to Test to Prod, that should be a parameter!

---

## Interpreting Results

### Understanding Severity Levels

Think of severity levels like grades on an assignment:

#### 🔴 Error (Like an F)
- **Meaning:** Serious problem that will likely cause failures or major issues
- **Action:** Fix immediately before deploying to production
- **Examples:**
  - No error logging configured
  - Critical naming violations

#### 🟠 Warning (Like a C or D)
- **Meaning:** Important issue that should be addressed
- **Action:** Fix before next release, or document why it's acceptable
- **Examples:**
  - Filter after expensive operation
  - Missing description
  - Uncached lookup

#### 🔵 Info (Like helpful feedback)
- **Meaning:** Suggestion for improvement, not critical
- **Action:** Consider fixing when time permits
- **Examples:**
  - Minor naming inconsistencies
  - Opportunities for optimization

### Reading the Violations Grid

Let's decode a sample violation:

```
Severity: Warning
Object Type: Mapping
Object Name: m_Load_Customer_Data
Rule: Filter Pushdown Optimization
Message: Filter 'flt_Active_Customers' is placed after expensive operations: Lookup 'lkp_Customer_Type', Joiner 'jnr_Orders'
```

**Translation:** "In your mapping called 'm_Load_Customer_Data', you have a filter that runs AFTER a lookup and a joiner. This is inefficient. Move the filter earlier to process fewer rows."

### Creating an Action Plan

When you see 47 violations, don't panic! Here's how to prioritize:

1. **Sort by Severity** - Fix errors first
2. **Group by Object** - Fix all issues in one mapping before moving to the next
3. **Quick Wins** - Start with easy fixes (like adding descriptions)
4. **Complex Issues** - Schedule time for performance optimizations

**Professor's Analogy:** It's like cleaning a messy room. Start with the trash (errors), then organize by category (group by object), pick up easy items first (quick wins), then tackle the furniture rearrangement (complex issues).

---

## Best Practices

### Lesson: Developing Good Habits

Just like studying, code quality is about developing good habits. Here are my top recommendations:

#### 1. Review Early and Often

**Don't wait until you have 50 mappings to run your first review!**

- Run a review after creating 5-10 mappings
- Fix issues while the code is fresh in your mind
- Establish patterns early

**Professor's Tip:** It's easier to maintain quality than to fix quality later.

#### 2. Use the Tool as a Learning Aid

When you see a violation:
1. Read the message carefully
2. Understand WHY it's a problem
3. Learn the correct pattern
4. Apply that pattern going forward

**Professor's Tip:** Each violation is a teaching moment. Don't just fix it - understand it!

#### 3. Customize Rules for Your Team

Not all teams have the same standards. Use the Configure Rules feature to:
- Disable rules that don't apply to your environment
- Adjust thresholds (like max transformations)
- Focus on what matters most to your team

#### 4. Track Progress Over Time

Export results after each review and compare:
- Are violations decreasing?
- Are you catching issues earlier?
- Which rules are violated most often?

**Professor's Tip:** Treat this like tracking your grades over a semester. Improvement is the goal!

#### 5. Make it Part of Your Workflow

Integrate code review into your development process:
1. Develop mappings
2. Run code review
3. Fix violations
4. Export to production

**Professor's Tip:** Quality checks should be automatic, not optional!

---

## Troubleshooting

### Common Issues and Solutions

#### Problem: "Import failed" error

**Possible causes:**
- ZIP file is corrupted
- ZIP file is not from IICS (might be PowerCenter)
- ZIP file is empty

**Solutions:**
1. Re-export from IICS
2. Verify the ZIP file opens normally
3. Check that you selected the correct platform (IICS) when creating the project

#### Problem: No violations found (but you know there are issues)

**Possible causes:**
- Rules are disabled
- Metadata didn't import correctly

**Solutions:**
1. Click Configure Rules and verify rules are enabled
2. Check the Projects tab - does it show the correct number of mappings imported?
3. Re-import the ZIP file

#### Problem: Too many violations to handle

**Solutions:**
1. Don't try to fix everything at once!
2. Sort by Severity and focus on Errors first
3. Export to Excel and create a backlog
4. Fix violations incrementally over time

#### Problem: Application won't start

**Solutions:**
1. Verify .NET 8 is installed
2. Check that you're in the correct directory
3. Try running: `dotnet build` first to check for errors

---

## Glossary

**Terms you should know:**

- **Canonical Model**: A standardized way of representing data, regardless of source platform
- **Mapping**: An Informatica object that defines how data flows from source to target
- **Mapping Task**: The runtime configuration for executing a mapping
- **Metadata**: Data about data - in this case, the structure and configuration of your ETL code
- **Parser**: A component that reads and interprets file formats (like JSON or XML)
- **Rule**: A quality check that examines your code for specific patterns or issues
- **Severity**: The importance level of a violation (Error, Warning, Info)
- **Static Analysis**: Examining code without running it (like proofreading vs. reading aloud)
- **Transformation**: A component in a mapping that performs an operation on data
- **Violation**: An instance where your code doesn't meet a quality standard

---

## Final Thoughts from Your Professor

Dear student,

Code quality is not about perfection - it's about continuous improvement. Every violation you fix makes you a better developer. Every pattern you learn makes your future code better.

Remember:
- **Be patient** - Quality takes time
- **Be consistent** - Use the tool regularly
- **Be curious** - Understand the "why" behind each rule
- **Be collaborative** - Share learnings with your team

This tool is your teaching assistant, not your judge. Use it to learn, improve, and build better ETL solutions.

Now go forth and write excellent code!

---

## Need Help?

If you have questions or encounter issues not covered in this guide:

1. Review the [Walkthrough](file:///C:/Users/draje/.gemini/antigravity/brain/81573531-0224-46e8-b6aa-5b0c6720c2cd/walkthrough.md) for technical details
2. Check the [Implementation Plan](file:///C:/Users/draje/.gemini/antigravity/brain/81573531-0224-46e8-b6aa-5b0c6720c2cd/implementation_plan.md) for architecture information
3. Consult with your team's senior developers

Remember: There are no stupid questions, only unasked ones!

---

**Version:** 1.0  
**Last Updated:** December 2025  
**Target Audience:** Beginner to Intermediate Informatica Developers
