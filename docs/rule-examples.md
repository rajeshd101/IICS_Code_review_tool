# Code Review Rules - Examples and Code Snippets

This document provides concrete code examples for each rule, showing both violations and correct implementations.

---

## Table of Contents

1. [Naming Rules](#naming-rules)
2. [Documentation Rules](#documentation-rules)
3. [Error Handling Rules](#error-handling-rules)
4. [Performance Rules](#performance-rules)
5. [Design Rules](#design-rules)

---

## Naming Rules

### NAMING-001: Mapping Naming Convention

#### ❌ Bad Examples

```
Mapping Name: "mapping 1"
Issue: Contains spaces
```

```
Mapping Name: "m"
Issue: Too short (less than 3 characters)
```

```
Mapping Name: "temp_final_FINAL_v2_copy_backup"
Issue: Unclear, contains version indicators
```

```
Mapping Name: "LoadCustomerDataFromOracleToSnowflakeWithSCDType2LogicAndErrorHandling"
Issue: Too long (exceeds 50 characters)
```

#### ✅ Good Examples

```
Mapping Name: "m_Load_Customer_Master"
Benefits:
- Starts with 'm_' prefix (indicates mapping)
- Uses underscores instead of spaces
- Descriptive but concise
- Follows team convention
```

```
Mapping Name: "m_Transform_Sales_Daily"
Benefits:
- Clear purpose (Transform)
- Indicates data subject (Sales)
- Indicates frequency (Daily)
```

```
Mapping Name: "m_SCD2_Customer_Dimension"
Benefits:
- Indicates technique (SCD Type 2)
- Clear data subject
- Proper length
```

#### Configuration Example

```json
{
  "RequiredPrefix": "m_",
  "AllowSpaces": false,
  "MinLength": 5,
  "MaxLength": 50
}
```

---

### NAMING-002: Task Naming Convention

#### ❌ Bad Examples

```
Task Name: "Task 1"
Issues:
- Contains space
- Not descriptive
- No prefix
```

```
Task Name: "Load Customer"
Issues:
- Missing '_Task' suffix
- Missing prefix
```

#### ✅ Good Examples

```
Task Name: "mt_Load_Customer_Master_Task"
Benefits:
- Starts with 'mt_' prefix (mapping task)
- Descriptive
- Ends with '_Task' suffix
```

```
Task Name: "mt_Daily_Sales_Refresh_Task"
Benefits:
- Indicates frequency (Daily)
- Clear purpose (Refresh)
- Follows convention
```

---

## Documentation Rules

### DOC-001: Mandatory Description

#### ❌ Bad Examples

**Example 1: Empty Description**
```
Mapping: m_Load_Customer_Data
Description: [empty]
Issue: No description provided
```

**Example 2: Vague Description**
```
Mapping: m_Load_Customer_Data
Description: "This is a mapping"
Issue: Too vague, provides no useful information
```

**Example 3: Incomplete Description**
```
Mapping: m_Load_Customer_Data
Description: "Loads data"
Issue: Doesn't specify what data, from where, to where
```

#### ✅ Good Examples

**Example 1: Comprehensive Description**
```
Mapping: m_Load_Customer_Master
Description: "Loads customer master data from Oracle HR database to Snowflake 
DW_CUSTOMER table. Implements SCD Type 2 logic to track historical changes. 
Runs daily at 2:00 AM EST. Includes data quality checks for email format and 
phone number validation."

Benefits:
- Specifies source and target
- Mentions transformation logic (SCD Type 2)
- Includes schedule information
- Notes special validations
```

**Example 2: Task Description**
```
Task: mt_Load_Customer_Master_Task
Description: "Executes m_Load_Customer_Master mapping with the following 
configuration:
- Error threshold: 100 rows
- Commit interval: 10000 rows
- Pre-SQL: Truncate staging table
- Post-SQL: Update last_run_date in control table
- Email notification on failure to ETL_Support@company.com"

Benefits:
- References the mapping it runs
- Documents configuration settings
- Includes operational details
- Specifies notification recipients
```

**Example 3: Transformation Description**
```
Transformation: exp_Calculate_Customer_Age
Type: Expression
Description: "Calculates customer age in years based on BIRTH_DATE field. 
Uses SYSDATE as reference date. Returns NULL if BIRTH_DATE is NULL or in 
the future. Formula: FLOOR((SYSDATE - BIRTH_DATE) / 365.25)"

Benefits:
- Explains the calculation
- Documents edge cases (NULL, future dates)
- Shows the actual formula
```

---

## Error Handling Rules

### ERROR-001: Error Handling Configuration

#### ❌ Bad Example

**Mapping Task Configuration:**
```json
{
  "taskName": "mt_Load_Customer_Task",
  "errorHandling": {
    "logErrors": false,
    "errorThreshold": 0,
    "onError": "AbortTask"
  }
}
```

**Issues:**
- No error logging configured
- Error threshold of 0 means job stops on first error
- No way to diagnose issues after failure

**What happens:**
```
Job runs at 2 AM
Row 1,523 has a data quality issue
Job immediately fails
No error log to review
Operations team has no idea what went wrong
```

#### ✅ Good Example

**Mapping Task Configuration:**
```json
{
  "taskName": "mt_Load_Customer_Task",
  "errorHandling": {
    "logErrors": true,
    "errorLogTable": "ETL_ERROR_LOG",
    "errorThreshold": 100,
    "onError": "ContinueTask",
    "preSQLCommands": [
      "INSERT INTO ETL_JOB_LOG (job_name, start_time, status) 
       VALUES ('mt_Load_Customer_Task', SYSDATE, 'RUNNING')"
    ],
    "postSQLCommands": [
      "UPDATE ETL_JOB_LOG 
       SET end_time = SYSDATE, status = 'COMPLETED' 
       WHERE job_name = 'mt_Load_Customer_Task' 
       AND start_time = (SELECT MAX(start_time) 
                         FROM ETL_JOB_LOG 
                         WHERE job_name = 'mt_Load_Customer_Task')"
    ],
    "emailOnFailure": "etl_support@company.com"
  }
}
```

**Benefits:**
- Errors logged to ETL_ERROR_LOG table
- Allows up to 100 errors before stopping
- Pre-SQL logs job start
- Post-SQL logs job completion
- Email notification on failure

**Error Log Table Example:**
```sql
CREATE TABLE ETL_ERROR_LOG (
    error_id NUMBER PRIMARY KEY,
    job_name VARCHAR2(100),
    error_timestamp TIMESTAMP,
    source_row NUMBER,
    error_message VARCHAR2(4000),
    error_code VARCHAR2(50),
    rejected_data CLOB
);
```

**Sample Error Log Entry:**
```sql
INSERT INTO ETL_ERROR_LOG VALUES (
    1001,
    'mt_Load_Customer_Task',
    TIMESTAMP '2024-12-02 02:15:33',
    1523,
    'Invalid email format: customer@',
    'DATA_QUALITY_ERROR',
    '{"customer_id": 12345, "email": "customer@", "name": "John Doe"}'
);
```

---

## Performance Rules

### PERF-001: Unconnected Ports

#### ❌ Bad Example

**Expression Transformation: exp_Customer_Calculations**

```
Input Ports:
  - CUSTOMER_ID (connected)
  - FIRST_NAME (connected)
  - LAST_NAME (connected)
  - BIRTH_DATE (connected)
  - EMAIL (connected)

Output Ports:
  - CUSTOMER_ID (connected to target)
  - FULL_NAME (connected to target)
  - AGE (NOT CONNECTED) ← Waste!
  - EMAIL_DOMAIN (NOT CONNECTED) ← Waste!
  - IS_SENIOR (NOT CONNECTED) ← Waste!
  - TEMP_CALC_1 (NOT CONNECTED) ← Waste!
  - TEMP_CALC_2 (NOT CONNECTED) ← Waste!

Expressions:
  FULL_NAME = FIRST_NAME || ' ' || LAST_NAME
  AGE = FLOOR((SYSDATE - BIRTH_DATE) / 365.25)  ← Calculated but unused!
  EMAIL_DOMAIN = SUBSTR(EMAIL, INSTR(EMAIL, '@') + 1)  ← Calculated but unused!
  IS_SENIOR = IIF(AGE >= 65, 'Y', 'N')  ← Calculated but unused!
  TEMP_CALC_1 = ...  ← Calculated but unused!
  TEMP_CALC_2 = ...  ← Calculated but unused!
```

**Impact:**
- CPU cycles wasted calculating unused values
- Memory used to store unused data
- Mapping runs slower than necessary
- Confuses developers (why are these here?)

#### ✅ Good Example

**Expression Transformation: exp_Customer_Calculations**

```
Input Ports:
  - CUSTOMER_ID (connected)
  - FIRST_NAME (connected)
  - LAST_NAME (connected)

Output Ports:
  - CUSTOMER_ID (connected to target)
  - FULL_NAME (connected to target)

Expressions:
  FULL_NAME = FIRST_NAME || ' ' || LAST_NAME
```

**Benefits:**
- Only calculates what's needed
- Cleaner, easier to understand
- Better performance
- Less memory usage

---

### PERF-002: Filter Pushdown

#### ❌ Bad Example - Filter After Expensive Operations

**Mapping Flow:**
```
Source: CUSTOMERS (1,000,000 rows)
    ↓
Lookup: lkp_Customer_Type (looks up type for each customer)
    ↓ (1,000,000 lookups performed)
Joiner: jnr_Orders (joins with ORDERS table)
    ↓ (1,000,000 rows joined)
Filter: flt_Active_Only (WHERE STATUS = 'ACTIVE')
    ↓ (filters down to 100,000 rows)
Target: DW_CUSTOMERS (100,000 rows loaded)
```

**Problem:**
- Performed 1,000,000 lookups
- Joined 1,000,000 rows
- But only needed 100,000 active customers!
- Wasted 90% of processing time

**Performance:**
- Runtime: 45 minutes
- CPU: High
- Memory: High

#### ✅ Good Example - Filter First

**Mapping Flow:**
```
Source: CUSTOMERS (1,000,000 rows)
    ↓
Filter: flt_Active_Only (WHERE STATUS = 'ACTIVE')
    ↓ (filters to 100,000 rows immediately)
Lookup: lkp_Customer_Type (looks up type for active customers only)
    ↓ (only 100,000 lookups performed)
Joiner: jnr_Orders (joins only active customers)
    ↓ (only 100,000 rows joined)
Target: DW_CUSTOMERS (100,000 rows loaded)
```

**Benefits:**
- Only 100,000 lookups (10x fewer!)
- Only 100,000 joins (10x fewer!)
- Processes only the data we need

**Performance:**
- Runtime: 5 minutes (9x faster!)
- CPU: Low
- Memory: Low

---

### PERF-003: Lookup Caching

#### ❌ Bad Example - Uncached Lookup

**Lookup Configuration:**
```json
{
  "lookupName": "lkp_Customer_Type",
  "lookupTable": "REF_CUSTOMER_TYPE",
  "lookupCondition": "CUSTOMER_TYPE_CODE = TYPE_CODE",
  "caching": {
    "enabled": false,  ← Problem!
    "cacheType": "none"
  }
}
```

**What Happens:**
```
For each of 100,000 customer rows:
  1. Query database: SELECT * FROM REF_CUSTOMER_TYPE WHERE TYPE_CODE = ?
  2. Wait for database response
  3. Return result
  
Total: 100,000 database queries!
```

**Performance:**
- Runtime: 30 minutes
- Database load: Very high
- Network traffic: High

#### ✅ Good Example - Cached Lookup

**Lookup Configuration:**
```json
{
  "lookupName": "lkp_Customer_Type",
  "lookupTable": "REF_CUSTOMER_TYPE",
  "lookupCondition": "CUSTOMER_TYPE_CODE = TYPE_CODE",
  "caching": {
    "enabled": true,  ← Solution!
    "cacheType": "static",
    "cacheSize": "auto"
  }
}
```

**What Happens:**
```
At mapping start:
  1. Load entire REF_CUSTOMER_TYPE table into memory (50 rows)
  2. Create hash index on TYPE_CODE
  
For each of 100,000 customer rows:
  1. Look up in memory cache (instant!)
  2. Return result
  
Total: 1 database query + 100,000 memory lookups
```

**Performance:**
- Runtime: 2 minutes (15x faster!)
- Database load: Minimal
- Network traffic: Minimal

**When to Use Uncached:**
```
Only use uncached lookup when:
- Lookup table is VERY large (millions of rows)
- Lookup table won't fit in memory
- Lookup table changes during the session
```

---

### PERF-004: Excessive Transformations

#### ❌ Bad Example - Overly Complex Mapping

**Mapping: m_Load_Everything**
```
Transformations (35 total):

Source: src_Customers
  ↓
Expression: exp_Clean_Names
  ↓
Expression: exp_Format_Addresses
  ↓
Expression: exp_Validate_Emails
  ↓
Expression: exp_Calculate_Age
  ↓
Filter: flt_Valid_Customers
  ↓
Lookup: lkp_Customer_Type
  ↓
Lookup: lkp_Customer_Segment
  ↓
Lookup: lkp_Sales_Region
  ↓
Joiner: jnr_Orders
  ↓
Aggregator: agg_Order_Summary
  ↓
Expression: exp_Calculate_Metrics
  ↓
... (23 more transformations)
  ↓
Target: tgt_Customer_Analytics
```

**Problems:**
- Hard to understand what this mapping does
- Difficult to debug
- Slow to develop and test
- Mixes multiple business concerns
- Hard to reuse logic

#### ✅ Good Example - Modular Approach

**Break into 3 focused mappings:**

**Mapping 1: m_Stage_Customer_Data**
```
Purpose: Clean and validate customer data
Transformations (8):

Source: src_Customers
  ↓
Expression: exp_Clean_Names
  ↓
Expression: exp_Format_Addresses
  ↓
Expression: exp_Validate_Emails
  ↓
Expression: exp_Calculate_Age
  ↓
Filter: flt_Valid_Customers
  ↓
Expression: exp_Add_Audit_Columns
  ↓
Target: stg_Customers
```

**Mapping 2: m_Enrich_Customer_Data**
```
Purpose: Add reference data
Transformations (6):

Source: stg_Customers
  ↓
Lookup: lkp_Customer_Type
  ↓
Lookup: lkp_Customer_Segment
  ↓
Lookup: lkp_Sales_Region
  ↓
Expression: exp_Combine_Attributes
  ↓
Target: enr_Customers
```

**Mapping 3: m_Calculate_Customer_Analytics**
```
Purpose: Calculate metrics
Transformations (7):

Source: enr_Customers
  ↓
Joiner: jnr_Orders
  ↓
Aggregator: agg_Order_Summary
  ↓
Expression: exp_Calculate_Metrics
  ↓
Expression: exp_Derive_KPIs
  ↓
Target: tgt_Customer_Analytics
```

**Benefits:**
- Each mapping has a clear, single purpose
- Easier to understand and maintain
- Can test each stage independently
- Can reuse stg_Customers and enr_Customers in other mappings
- Easier to debug issues
- Can run stages in parallel if needed

---

## Design Rules

### DESIGN-001: Data Type Consistency

#### ❌ Bad Example - Implicit Conversions

**Expression Transformation:**
```
Input Ports:
  - CUSTOMER_ID: NUMBER(10)
  - ORDER_AMOUNT: NUMBER(10,2)
  - ORDER_DATE: DATE
  - NOTES: VARCHAR(500)

Output Ports:
  - CUSTOMER_ID_STR: VARCHAR(50)  ← Implicit conversion
  - AMOUNT_TEXT: VARCHAR(20)      ← Implicit conversion
  - DATE_STRING: VARCHAR(20)      ← Implicit conversion
  - NOTES_NUM: NUMBER(10)         ← Dangerous!

Expressions:
  CUSTOMER_ID_STR = CUSTOMER_ID  ← NUMBER → VARCHAR (implicit)
  AMOUNT_TEXT = ORDER_AMOUNT     ← NUMBER → VARCHAR (implicit)
  DATE_STRING = ORDER_DATE       ← DATE → VARCHAR (implicit)
  NOTES_NUM = NOTES              ← VARCHAR → NUMBER (will fail!)
```

**Problems:**
- Implicit conversions can lose precision
- Date format depends on session settings
- NOTES_NUM will cause runtime errors if NOTES contains text
- Hard to debug conversion issues

**Runtime Error Example:**
```
Error: ORA-01722: invalid number
Row: 1523
Field: NOTES_NUM
Value: "Customer requested expedited shipping"
```

#### ✅ Good Example - Explicit Conversions

**Expression Transformation:**
```
Input Ports:
  - CUSTOMER_ID: NUMBER(10)
  - ORDER_AMOUNT: NUMBER(10,2)
  - ORDER_DATE: DATE
  - NOTES: VARCHAR(500)

Output Ports:
  - CUSTOMER_ID_STR: VARCHAR(50)
  - AMOUNT_TEXT: VARCHAR(20)
  - DATE_STRING: VARCHAR(20)
  - NOTES_CLEAN: VARCHAR(500)

Expressions:
  CUSTOMER_ID_STR = TO_CHAR(CUSTOMER_ID)
  
  AMOUNT_TEXT = TO_CHAR(ORDER_AMOUNT, '999999.99')
  
  DATE_STRING = TO_CHAR(ORDER_DATE, 'YYYY-MM-DD')
  
  NOTES_CLEAN = TRIM(NOTES)
```

**Benefits:**
- Explicit conversion functions
- Controlled format (especially for dates)
- No unexpected behavior
- Easy to understand intent
- Handles NULLs properly

---

### DESIGN-002: Parameter Usage

#### ❌ Bad Example - Hardcoded Values

**Mapping Task Configuration:**
```json
{
  "taskName": "mt_Load_Customer_Task",
  "sourceConnection": "PROD_ORACLE_HR",  ← Hardcoded!
  "targetConnection": "PROD_SNOWFLAKE_DW",  ← Hardcoded!
  "preSQLCommands": [
    "DELETE FROM DW_CUSTOMER WHERE LOAD_DATE = '2024-12-01'"  ← Hardcoded date!
  ],
  "filePath": "C:\\ETL\\Data\\customers.csv"  ← Hardcoded path!
}
```

**Problems:**
- Can't move between environments (Dev/Test/Prod)
- Have to edit mapping task for each environment
- Date must be manually changed daily
- File path is Windows-specific
- Error-prone during deployment

**What happens when deploying to Test:**
```
1. Copy mapping task to Test environment
2. Manually edit source connection to "TEST_ORACLE_HR"
3. Manually edit target connection to "TEST_SNOWFLAKE_DW"
4. Manually edit file path to Test path
5. Forget to change date → deletes wrong data!
6. Job fails or corrupts data
```

#### ✅ Good Example - Parameterized Configuration

**Parameter File (Dev):**
```json
{
  "ENV": "DEV",
  "SOURCE_CONNECTION": "DEV_ORACLE_HR",
  "TARGET_CONNECTION": "DEV_SNOWFLAKE_DW",
  "BATCH_DATE": "$$SYSDATE",
  "FILE_PATH": "/etl/data/dev/customers.csv",
  "ERROR_THRESHOLD": "10"
}
```

**Parameter File (Prod):**
```json
{
  "ENV": "PROD",
  "SOURCE_CONNECTION": "PROD_ORACLE_HR",
  "TARGET_CONNECTION": "PROD_SNOWFLAKE_DW",
  "BATCH_DATE": "$$SYSDATE",
  "FILE_PATH": "/etl/data/prod/customers.csv",
  "ERROR_THRESHOLD": "100"
}
```

**Mapping Task Configuration:**
```json
{
  "taskName": "mt_Load_Customer_Task",
  "sourceConnection": "$SOURCE_CONNECTION",  ← Parameter!
  "targetConnection": "$TARGET_CONNECTION",  ← Parameter!
  "preSQLCommands": [
    "DELETE FROM DW_CUSTOMER WHERE LOAD_DATE = TRUNC($BATCH_DATE)"  ← Parameter!
  ],
  "filePath": "$FILE_PATH",  ← Parameter!
  "errorThreshold": "$ERROR_THRESHOLD"  ← Parameter!
}
```

**Benefits:**
- Same mapping task works in all environments
- Just swap parameter file during deployment
- Date automatically uses current date
- Environment-specific settings (like error threshold)
- No manual editing required

**Deployment Process:**
```
1. Deploy mapping task (unchanged)
2. Deploy appropriate parameter file for environment
3. Done! No manual configuration needed
```

---

## Summary: Quick Reference

### Rule Severity Guide

| Rule ID | Rule Name | Typical Severity | Fix Priority |
|---------|-----------|------------------|--------------|
| NAMING-001 | Mapping Naming Convention | Warning | Medium |
| NAMING-002 | Task Naming Convention | Warning | Medium |
| DOC-001 | Mandatory Description | Warning | Low |
| ERROR-001 | Error Handling Configuration | Error | High |
| PERF-001 | Unconnected Ports | Warning | Medium |
| PERF-002 | Filter Pushdown | Warning | High |
| PERF-003 | Lookup Caching | Warning | High |
| PERF-004 | Excessive Transformations | Info | Low |
| DESIGN-001 | Data Type Consistency | Warning | Medium |
| DESIGN-002 | Parameter Usage | Info | Medium |

### Performance Impact Comparison

| Bad Practice | Runtime | Good Practice | Runtime | Improvement |
|--------------|---------|---------------|---------|-------------|
| Filter after lookup | 45 min | Filter before lookup | 5 min | 9x faster |
| Uncached lookup | 30 min | Cached lookup | 2 min | 15x faster |
| 35 transformations | 60 min | 3 modular mappings | 20 min | 3x faster |

---

**Remember:** These examples are based on real-world scenarios. Your specific performance gains may vary based on data volume, system resources, and complexity!
