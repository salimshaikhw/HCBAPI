# Troubleshooting Karyakarta Email and MobileNumber NULL Issue

## Problem
Email and MobileNumber columns are returning NULL from the API even though data exists in the database.

## Diagnostic Steps Completed

1. ✅ Model (`Karyakartum.cs`) has Email and Mobilenumber properties
2. ✅ DTOs have Email and Mobilenumber properties  
3. ✅ Controller maps these fields correctly
4. ✅ ApplicationDbContext has column mappings

## Possible Causes and Solutions

### Solution 1: PostgreSQL Column Name Case Sensitivity

PostgreSQL is case-sensitive when column names are created with quotes. Check your actual column names:

```sql
SELECT column_name, data_type 
FROM information_schema.columns 
WHERE table_name = 'karyakarta'
ORDER BY ordinal_position;
```

**If columns show as lowercase (`email`, `mobilenumber`):** Current configuration should work.

**If columns show as mixed/uppercase (`Email`, `MobileNumber` or `"Email"`, `"MobileNumber"`):** 

Update `ApplicationDbContext.cs` line 264-268 to:

```csharp
entity.Property(e => e.Email)
    .HasMaxLength(100)
    .HasColumnName("Email");  // or "\"Email\"" if quoted in DB
entity.Property(e => e.Mobilenumber)
    .HasMaxLength(20)
    .HasColumnName("MobileNumber");  // or "\"MobileNumber\"" if quoted in DB
```

### Solution 2: Database Column Names Don't Match

Verify the exact column names in PostgreSQL:

```sql
SELECT 
    a.attname as column_name,
    format_type(a.atttypid, a.atttypmod) as data_type
FROM 
    pg_attribute a
    JOIN pg_class t ON a.attrelid = t.oid
    JOIN pg_namespace s ON t.relnamespace = s.oid
WHERE 
    t.relname = 'karyakarta'
    AND a.attnum > 0
    AND NOT a.attisdropped
ORDER BY a.attnum;
```

Update the `.HasColumnName()` values to match exactly what you see in the `attname` column.

### Solution 3: Application Cache Issue

Simply restart the application:
- Stop the running app
- Clean and rebuild: `dotnet clean && dotnet build`
- Start again

### Solution 4: Check Actual Data

Verify data exists in the database:

```sql
SELECT id, name, email, mobilenumber 
FROM karyakarta 
LIMIT 5;
```

Try with quoted column names if lowercase doesn't work:

```sql
SELECT id, name, "Email", "MobileNumber" 
FROM karyakarta 
LIMIT 5;
```

### Solution 5: Enable SQL Logging

The diagnostic logging I added will show what SQL query EF Core is generating. Check the console output when you call the API to see the actual SELECT statement.

## Testing

1. Start your application
2. Call `GET http://localhost:<port>/api/karyakarta`
3. Check the console logs - they should show:
   - Number of records retrieved
   - First record's Email and MobileNumber values
4. If logs show NULL, the issue is in the database mapping
5. If logs show values but API returns NULL, the issue is in the DTO mapping

## Quick Fix if All Else Fails

If the columns in your database are named differently, you can:

1. **Rename columns in PostgreSQL to lowercase:**
```sql
ALTER TABLE karyakarta RENAME COLUMN "Email" TO email;
ALTER TABLE karyakarta RENAME COLUMN "MobileNumber" TO mobilenumber;
```

2. **Or update your ApplicationDbContext to match the database column names exactly**

## Current Configuration

The code currently expects:
- Database table: `karyakarta`
- Columns: `email` (lowercase), `mobilenumber` (lowercase)
- Model properties: `Email`, `Mobilenumber` (C# property names)
