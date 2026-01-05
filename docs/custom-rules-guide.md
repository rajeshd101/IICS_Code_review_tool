# Custom Rules Feature - User Guide

## Overview

The ETL Code Review Tool now supports **user-defined custom rules**! This powerful feature allows you to create your own quality checks without writing code or recompiling the application.

## How to Add a Custom Rule

### Step 1: Open Rule Configuration

1. Launch the ETL Code Review Tool
2. Click the **Projects** tab
3. Click **CONFIGURE RULES** button
4. Click the green **ADD CUSTOM RULE** button

### Step 2: Fill in the Custom Rule Form

You'll see a dialog with the following fields:

#### Required Fields

**Rule ID** *
- Unique identifier for your rule
- Example: `CUSTOM-001`, `TEAM-NAMING-001`
- Must be unique across all rules

**Rule Name** *
- Descriptive name for the rule
- Example: "Check for Temporary Mappings", "Validate Team Prefix"

**Category** *
- Grouping category for the rule
- Example: "Custom", "Team Standards", "Naming"

**Check Type** *
- What type of object to check
- Options: `Mapping`, `MappingTask`, `Transformation`

**Severity** *
- How serious violations are
- Options: `Error`, `Warning`, `Info`

**Condition Expression** *
- The logic that determines if a violation exists
- See examples below

**Violation Message** *
- Message shown when the rule is violated
- Be descriptive and helpful!

#### Optional Fields

**Description**
- Detailed explanation of what the rule checks
- Helps team members understand the purpose

**Recommendation**
- How to fix violations
- Provide actionable guidance

### Step 3: Write Your Condition

The condition expression uses simple syntax to check object properties.

## Condition Expression Syntax

### Available Conditions

#### Name-Based Checks

**Check if name contains text:**
```
name.contains("temp")
```
Matches: `m_temp_customer`, `temp_Load_Data`, `Customer_temp`

**Check if name starts with text:**
```
name.startswith("test_")
```
Matches: `test_Load_Customer`, `test_mapping_1`

**Check if name length exceeds limit:**
```
name.length > 50
```
Matches any name longer than 50 characters

#### Description Checks

**Check if description is empty:**
```
description.isempty
```
Matches objects with no description

### Important Notes

- Use **double quotes** for text values: `"temp"` not `'temp'`
- Conditions are **case-insensitive**
- Spaces in text values are preserved: `"test "` includes the space

## Example Custom Rules

### Example 1: Detect Temporary Mappings

**Purpose:** Find mappings that might be temporary/test code

```
Rule ID: CUSTOM-001
Rule Name: Temporary Mapping Detection
Category: Custom
Check Type: Mapping
Severity: Warning
Condition: name.contains("temp")
Message: Mapping name contains 'temp' - this may be temporary code that should be removed
Recommendation: Remove temporary mappings or rename them to follow standard conventions
```

### Example 2: Enforce Team Prefix

**Purpose:** Ensure all mappings start with team prefix

```
Rule ID: TEAM-001
Rule Name: Team Prefix Validation
Category: Team Standards
Check Type: Mapping
Severity: Error
Condition: name.startswith("team_")
Message: Mapping must start with 'team_' prefix
Recommendation: Rename mapping to start with 'team_' to follow team naming convention
```

**Note:** This checks if name DOES start with "team_". To check if it DOESN'T, you'd need to create a rule that checks for names that don't match your pattern.

### Example 3: Limit Name Length

**Purpose:** Prevent overly long names

```
Rule ID: CUSTOM-002
Rule Name: Maximum Name Length
Category: Naming
Check Type: Mapping
Severity: Warning
Condition: name.length > 60
Message: Mapping name exceeds 60 characters
Recommendation: Shorten the mapping name to improve readability
```

### Example 4: Find Test Objects

**Purpose:** Identify test/development objects

```
Rule ID: CUSTOM-003
Rule Name: Test Object Detection
Category: Custom
Check Type: MappingTask
Severity: Info
Condition: name.contains("test")
Message: Task name contains 'test' - verify this is not a development artifact
Recommendation: Remove test tasks before deploying to production
```

### Example 5: Enforce Description

**Purpose:** Ensure all transformations are documented

```
Rule ID: CUSTOM-004
Rule Name: Transformation Documentation
Category: Documentation
Check Type: Transformation
Severity: Warning
Condition: description.isempty
Message: Transformation has no description
Recommendation: Add a description explaining what this transformation does
```

## Using Your Custom Rules

### After Creating a Rule

1. The rule is automatically added to the rules list
2. It's **enabled by default**
3. It will run during the next code review

### Managing Custom Rules

- **Enable/Disable:** Use the checkbox in the rules grid
- **View Details:** All custom rules appear in the rules list with their category
- **Remove:** Currently, you need to disable unwanted rules (delete feature coming soon)

### Running Reviews with Custom Rules

1. Go to the **Review** tab
2. Click **RUN REVIEW**
3. Your custom rules will execute alongside built-in rules
4. View results in the **Results** tab

## Best Practices

### Writing Good Conditions

✅ **DO:**
- Keep conditions simple and focused
- Test your conditions on sample data
- Use descriptive rule names

❌ **DON'T:**
- Create overly complex conditions
- Use special characters in text values
- Forget the double quotes around text

### Writing Good Messages

✅ **DO:**
```
Message: "Mapping name contains 'temp' which indicates temporary code"
Recommendation: "Remove temporary mappings or rename to follow naming standards"
```

❌ **DON'T:**
```
Message: "Bad name"
Recommendation: "Fix it"
```

### Organizing Custom Rules

- Use consistent **Rule ID** format: `CUSTOM-001`, `CUSTOM-002`, etc.
- Group related rules with **Category**: "Team Standards", "Custom Naming", etc.
- Set appropriate **Severity**:
  - `Error` - Must be fixed before production
  - `Warning` - Should be fixed
  - `Info` - Nice to have

## Limitations

### Current Limitations

1. **Simple Expressions Only:** Currently supports basic name and description checks
2. **No Complex Logic:** Cannot combine multiple conditions with AND/OR
3. **No Numeric Comparisons:** Cannot check transformation counts, port counts, etc.
4. **No Delete:** Can disable rules but not delete them (restart app to reset)

### Future Enhancements

Coming soon:
- Advanced expression syntax (AND, OR, NOT)
- Numeric property checks (port count, transformation count)
- JSON property inspection
- Rule import/export
- Rule templates library

## Troubleshooting

### "Condition not working as expected"

**Problem:** Rule doesn't find violations you expect

**Solutions:**
1. Check double quotes around text values
2. Verify spelling (conditions are case-insensitive but must match)
3. Test with simpler condition first
4. Check the object type (Mapping vs MappingTask vs Transformation)

### "Too many violations"

**Problem:** Custom rule finds too many issues

**Solutions:**
1. Make the condition more specific
2. Adjust severity to `Info` instead of `Error`
3. Refine the text you're searching for

### "Rule not appearing in results"

**Problem:** Custom rule doesn't show violations

**Solutions:**
1. Verify the rule is **enabled** (checkbox checked)
2. Check you selected the right **Check Type**
3. Ensure you have objects of that type imported
4. Verify the condition syntax is correct

## Examples by Use Case

### Quality Assurance

```
Rule: Find mappings without error handling
Condition: name.contains("load")
Check Type: MappingTask
Message: Load tasks should have error handling configured
```

### Naming Standards

```
Rule: Enforce lowercase naming
Condition: name.contains("TEMP")
Message: Mapping name contains uppercase 'TEMP' - use lowercase
```

### Development Cleanup

```
Rule: Find backup objects
Condition: name.contains("backup")
Message: Backup objects should be removed before deployment
```

### Team Conventions

```
Rule: Require project prefix
Condition: name.startswith("proj_")
Message: All mappings must start with 'proj_' prefix
```

## Getting Help

### Condition Help Button

Click the **?** button next to "Condition Expression" for quick syntax reference.

### Example Conditions

The help dialog shows:
- Common condition patterns
- Syntax examples
- Usage tips

---

**Pro Tip:** Start with simple rules and gradually add more as you become comfortable with the syntax!

**Remember:** Custom rules are stored in memory and will be lost when you close the application. Future versions will support saving custom rules to a file.
