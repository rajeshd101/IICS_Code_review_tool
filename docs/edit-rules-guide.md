# Edit Custom Rules Feature - Quick Guide

## Overview

You can now **edit existing custom rules** directly from the Configure Rules window!

## How to Edit a Custom Rule

### Step 1: Open Configure Rules
1. Click **Projects** tab
2. Click **CONFIGURE RULES** button

### Step 2: Identify Custom Rules
- Look for the **"Edit"** button in the **Actions** column
- Only **custom rules** have the Edit button
- Built-in rules (NAMING-001, PERF-001, etc.) cannot be edited

### Step 3: Click Edit
1. Find the custom rule you want to edit
2. Click the **Edit** button in that row
3. The Edit Custom Rule dialog opens

### Step 4: Make Changes
The dialog shows all current values:
- **Rule ID**: Cannot be changed (grayed out)
- **Rule Name**: Update the display name
- **Category**: Change the grouping
- **Check Type**: Mapping, MappingTask, or Transformation
- **Severity**: Error, Warning, or Info
- **Condition**: Modify the expression
- **Violation Message**: Update the message
- **Description**: Add more details
- **Recommendation**: Improve the fix guidance

### Step 5: Save
1. Click **SAVE CHANGES**
2. The rule is updated immediately
3. Changes take effect on the next review

## What You Can Edit

✅ **Can Edit:**
- Rule Name
- Category
- Description
- Check Type
- Severity
- Condition Expression
- Violation Message
- Recommendation

❌ **Cannot Edit:**
- Rule ID (this is the unique identifier)
- Built-in rules (NAMING-001, PERF-001, etc.)

## Example: Updating a Rule

**Original Rule:**
```
Rule ID: CUSTOM-001
Name: Detect Temporary Mappings
Condition: name.contains("temp")
Message: Mapping contains 'temp'
```

**After Editing:**
```
Rule ID: CUSTOM-001 (unchanged)
Name: Detect Temporary and Test Mappings
Condition: name.contains("temp")
Message: Mapping name contains 'temp' - this may be temporary code that should be removed before production
Recommendation: Remove temporary mappings or rename them following the standard naming convention: m_[Purpose]_[Entity]
```

## Tips

💡 **Test Your Changes:**
- After editing, run a review to see the updated rule in action
- Check that the new condition works as expected

💡 **Preserve Rule ID:**
- The Rule ID cannot be changed to maintain consistency
- If you need a different ID, create a new rule instead

💡 **Update Documentation:**
- Use the Description field to explain why you made changes
- Help future users understand the rule's purpose

💡 **Refine Conditions:**
- Start simple, then refine based on results
- Edit the condition if you get too many or too few violations

## Workflow Example

1. **Create** a custom rule with basic condition
2. **Run** a review to test it
3. **Edit** the rule to refine the condition
4. **Run** another review to verify improvements
5. **Edit** again to add better messages/recommendations

## Built-in vs Custom Rules

| Feature | Built-in Rules | Custom Rules |
|---------|---------------|--------------|
| Edit | ❌ No | ✅ Yes |
| Enable/Disable | ✅ Yes | ✅ Yes |
| Delete | ❌ No | ⚠️ Disable only |
| Condition | Fixed | Editable |

## Troubleshooting

**Q: I don't see an Edit button**
- Only custom rules have Edit buttons
- Built-in rules (NAMING-001, etc.) cannot be edited
- Make sure you're looking at a custom rule (CUSTOM-001, etc.)

**Q: Rule ID is grayed out**
- This is intentional - Rule IDs cannot be changed
- Create a new rule if you need a different ID

**Q: Changes don't appear**
- Click SAVE CHANGES (not Cancel)
- The rules grid refreshes automatically
- Run a new review to see the updated rule in action

---

**Pro Tip:** Use Edit to iteratively improve your custom rules based on real review results!
