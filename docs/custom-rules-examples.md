# Custom Rules - Practical Examples Guide

## Quick Start Examples

This guide provides **copy-paste ready examples** for common custom rule scenarios. Each example includes the exact values to enter in the "Add Custom Rule" dialog.

---

## Example 1: Detect Temporary/Test Objects

**Use Case:** Find mappings that might be temporary development code

### Rule Configuration:
```
Rule ID: CUSTOM-001
Rule Name: Detect Temporary Mappings
Category: Quality Control
Check Type: Mapping
Severity: Warning
Condition: name.contains("temp")
Violation Message: Mapping name contains 'temp' which may indicate temporary code
Recommendation: Remove temporary mappings before deploying to production, or rename to follow standard naming conventions
Description: Identifies mappings with 'temp' in the name that should be reviewed before production deployment
```

**What it catches:**
- `m_temp_customer_load`
- `temp_Load_Sales`
- `Customer_temp_fix`

---

## Example 2: Find Test/Development Code

**Use Case:** Identify test objects that shouldn't be in production

### Rule Configuration:
```
Rule ID: CUSTOM-002
Rule Name: Test Object Detection
Category: Quality Control
Check Type: MappingTask
Severity: Error
Condition: name.contains("test")
Violation Message: Task name contains 'test' - this appears to be a development/test object
Recommendation: Remove test tasks before production deployment or move to a separate test project
Description: Flags tasks with 'test' in the name to prevent accidental deployment of test code
```

**What it catches:**
- `mt_test_Load_Customer_Task`
- `Load_test_data_Task`
- `Customer_test_Task`

---

## Example 3: Enforce Name Length Limits

**Use Case:** Prevent overly long names that are hard to read

### Rule Configuration:
```
Rule ID: CUSTOM-003
Rule Name: Maximum Name Length Check
Category: Naming Standards
Check Type: Mapping
Severity: Warning
Condition: name.length > 60
Violation Message: Mapping name exceeds 60 characters - consider shortening for better readability
Recommendation: Use abbreviations or restructure the name. Format: m_[Action]_[Entity]_[Detail]
Description: Enforces a maximum name length of 60 characters to maintain readability
```

**What it catches:**
- `m_Load_Customer_Master_Data_From_Oracle_To_Snowflake_With_Validation`
- Any name longer than 60 characters

---

## Example 4: Require Team Prefix

**Use Case:** Ensure all mappings follow team naming convention

### Rule Configuration:
```
Rule ID: CUSTOM-004
Rule Name: Team Prefix Validation
Category: Team Standards
Check Type: Mapping
Severity: Error
Condition: name.startswith("m_")
Violation Message: Mapping must start with 'm_' prefix according to team standards
Recommendation: Rename mapping to start with 'm_' prefix. Example: m_Load_Customer_Data
Description: Enforces team naming convention requiring 'm_' prefix for all mappings
```

**What it catches:**
- `Load_Customer` (missing prefix)
- `mapping_Load_Sales` (wrong prefix)
- `customer_load` (missing prefix)

**What it allows:**
- `m_Load_Customer`
- `m_Transform_Sales`

---

## Example 5: Detect Backup Objects

**Use Case:** Find backup copies that should be removed

### Rule Configuration:
```
Rule ID: CUSTOM-005
Rule Name: Backup Object Detection
Category: Cleanup
Check Type: Mapping
Severity: Info
Condition: name.contains("backup")
Violation Message: Mapping name contains 'backup' - this may be a backup copy
Recommendation: Remove backup mappings from the project. Use version control instead of backup copies
Description: Identifies backup copies that clutter the project and should be removed
```

**What it catches:**
- `m_Load_Customer_backup`
- `backup_m_Sales_Load`
- `m_Customer_backup_20240101`

---

## Example 6: Find Old/Legacy Code

**Use Case:** Identify old code that needs review

### Rule Configuration:
```
Rule ID: CUSTOM-006
Rule Name: Legacy Code Detection
Category: Technical Debt
Check Type: Mapping
Severity: Info
Condition: name.contains("old")
Violation Message: Mapping name contains 'old' - this may be legacy code
Recommendation: Review if this mapping is still needed. Consider refactoring or removing if obsolete
Description: Flags mappings marked as 'old' for review and potential cleanup
```

**What it catches:**
- `m_Load_Customer_old`
- `old_Sales_Transform`
- `m_old_Customer_Process`

---

## Example 7: Enforce Lowercase Naming

**Use Case:** Prevent uppercase in names (if your standard is lowercase)

### Rule Configuration:
```
Rule ID: CUSTOM-007
Rule Name: Uppercase Detection
Category: Naming Standards
Check Type: Mapping
Severity: Warning
Condition: name.contains("TEMP")
Violation Message: Mapping name contains uppercase 'TEMP' - use lowercase according to standards
Recommendation: Rename to use lowercase: 'temp' instead of 'TEMP'
Description: Enforces lowercase naming convention by detecting uppercase variations
```

**Note:** This checks for uppercase "TEMP". Create similar rules for other uppercase patterns.

**What it catches:**
- `m_TEMP_Load`
- `Load_TEMP_Data`

---

## Example 8: Require Description

**Use Case:** Ensure all transformations are documented

### Rule Configuration:
```
Rule ID: CUSTOM-008
Rule Name: Missing Transformation Description
Category: Documentation
Check Type: Transformation
Severity: Warning
Condition: description.isempty
Violation Message: Transformation has no description - documentation is required
Recommendation: Add a description explaining what this transformation does, including input/output and any business logic
Description: Enforces documentation standards by requiring descriptions on all transformations
```

**What it catches:**
- Any transformation with empty or missing description field

---

## Example 9: Find Development Prefixes

**Use Case:** Detect development naming patterns

### Rule Configuration:
```
Rule ID: CUSTOM-009
Rule Name: Development Prefix Detection
Category: Quality Control
Check Type: Mapping
Severity: Warning
Condition: name.startswith("dev_")
Violation Message: Mapping starts with 'dev_' prefix - this may be development code
Recommendation: Remove 'dev_' prefix for production deployment or move to development project
Description: Identifies mappings with development prefix that need review before production
```

**What it catches:**
- `dev_Load_Customer`
- `dev_m_Sales_Transform`
- `dev_test_mapping`

---

## Example 10: Short Name Detection

**Use Case:** Prevent cryptic short names

### Rule Configuration:
```
Rule ID: CUSTOM-010
Rule Name: Minimum Name Length
Category: Naming Standards
Check Type: Mapping
Severity: Warning
Condition: name.length > 0
Violation Message: Mapping name is too short - use descriptive names
Recommendation: Use meaningful names that describe the mapping's purpose. Minimum 10 characters recommended
Description: Encourages descriptive naming by flagging very short names
```

**Note:** Currently checks if length > 0 (always true). This is a placeholder - the actual "too short" logic would need enhancement.

---

## Combining Multiple Checks

### Example: Comprehensive Naming Validation

Create multiple rules to enforce complete naming standards:

1. **CUSTOM-011**: Check for 'm_' prefix
2. **CUSTOM-012**: Check maximum length (60 chars)
3. **CUSTOM-013**: Check for spaces in names
4. **CUSTOM-014**: Check for special characters

---

## Tips for Writing Effective Custom Rules

### ✅ DO:

1. **Be Specific in Messages**
   ```
   Good: "Mapping name contains 'temp' which indicates temporary code"
   Bad: "Bad name"
   ```

2. **Provide Actionable Recommendations**
   ```
   Good: "Rename to follow format: m_[Action]_[Entity]. Example: m_Load_Customer_Data"
   Bad: "Fix the name"
   ```

3. **Use Appropriate Severity**
   - **Error**: Must be fixed (production blockers)
   - **Warning**: Should be fixed (best practices)
   - **Info**: Nice to have (suggestions)

4. **Test Your Conditions**
   - Create a test custom rule first
   - Run a review to see results
   - Refine the condition if needed

### ❌ DON'T:

1. **Don't Make Conditions Too Broad**
   ```
   Too broad: name.contains("a")  (catches almost everything!)
   Better: name.contains("temp")
   ```

2. **Don't Forget Double Quotes**
   ```
   Wrong: name.contains(temp)
   Right: name.contains("temp")
   ```

3. **Don't Use Conflicting Rules**
   - If you require 'm_' prefix, don't also flag names that start with 'm_'

---

## Condition Syntax Reference

### Available Conditions:

| Condition | Example | Matches |
|-----------|---------|---------|
| `name.contains("text")` | `name.contains("temp")` | Names containing "temp" |
| `name.startswith("text")` | `name.startswith("m_")` | Names starting with "m_" |
| `name.length > number` | `name.length > 50` | Names longer than 50 chars |
| `description.isempty` | `description.isempty` | Objects with no description |

### Case Sensitivity:
- All conditions are **case-insensitive**
- `name.contains("temp")` matches "TEMP", "Temp", "temp"

---

## Step-by-Step: Adding Your First Custom Rule

### Scenario: Find mappings with "temp" in the name

1. **Open the Application**
   - Click **CONFIGURE RULES** button

2. **Click "ADD CUSTOM RULE"**
   - Green button at the top

3. **Fill in the Form:**
   ```
   Rule ID: CUSTOM-001
   Rule Name: Detect Temporary Mappings
   Category: Custom
   Check Type: Mapping
   Severity: Warning
   Condition: name.contains("temp")
   Message: Mapping contains 'temp' - may be temporary code
   Recommendation: Remove or rename before production
   ```

4. **Click "ADD RULE"**
   - Rule appears in the grid
   - Automatically enabled

5. **Test It:**
   - Import some IICS metadata
   - Run a review
   - Check Results tab for violations

6. **Refine If Needed:**
   - If too many violations: make condition more specific
   - If too few: broaden the condition
   - Adjust severity based on importance

---

## Common Use Cases by Team Role

### **For QA Teams:**
- Detect test/temporary code
- Find missing descriptions
- Validate naming standards

### **For Development Teams:**
- Enforce team conventions
- Prevent long names
- Require specific prefixes

### **For Operations Teams:**
- Find backup copies
- Detect legacy code
- Identify development artifacts

---

## Need More Help?

- Click the **?** button in the Add Custom Rule dialog for quick syntax help
- Use the **View** button on existing custom rules to see examples
- Start simple and refine based on results

---

**Pro Tip:** Create a "rule library" document for your team with approved custom rules that everyone can use!
