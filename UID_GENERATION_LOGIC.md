# Updated UID Generation Logic

## FamilyUID Generation

**New Formula:** `Constituency Number (2 digits) + District ID + Family Head Voter ID`

**Example:**
```
Constituency Number: 45
District ID: 01
Family Head Voter ID: ABC1234567

FamilyUID = "4501ABC1234567"
```

**Implementation:** [BookingsController.cs](Controllers/BookingsController.cs#L314)

```csharp
string familyUid = $"{request.Constituencynumber:D2}{district.DistrictId}{request.FamilyheadVoterid}";
```

**Key Points:**
- Constituency number is formatted as 2 digits (e.g., "01", "45")
- District ID is retrieved from the database based on constituency
- Full voter ID is used (no truncation)
- Unique per family head within a constituency

---

## FamilyMemberUID Generation

**New Formula:** 
- For voters: `FamilyUID + Member Count (2 digits)`
- For minors: `FamilyUID + Member Count (2 digits) + "M"`

**Examples:**

**Voter Member:**
```
FamilyUID: 4501ABC1234567
Member Count: 1

MemberUID = "4501ABC123456701"
```

**Minor Member:**
```
FamilyUID: 4501ABC1234567
Member Count: 2

MemberUID = "4501ABC123456702M"
```

**Implementation:** [BookingsController.cs](Controllers/BookingsController.cs#L357-L366)

```csharp
// Get current member count for this family
var currentMemberCount = await _context.Familymembers
    .Where(fm => fm.Familyuid == familyUid)
    .CountAsync();

var memberCounter = currentMemberCount + 1;

// Generate UID
if (memberDto.Isminor)
{
    memberUid = $"{familyUid}{memberCounter:D2}M";
}
else
{
    memberUid = $"{familyUid}{memberCounter:D2}";
}

memberCounter++;
```

**Key Points:**
- Member count is sequential (01, 02, 03, etc.)
- Minors have "M" suffix for easy identification
- Counter continues for existing families
- Unique across all family members

---

## Database Requirements

1. **district_id column** must be populated in the `district` table
2. Constituency must have a valid `districtid` foreign key
3. Format: District ID should be 2-digit string ("01", "02", etc.)

---

## Migration Notes

**Old Logic:**
- FamilyUID: Last 3 chars of VoterID + Constituency Number + Last 2 digits of Contact
- MemberUID: Last 4 of FamilyUID + VoterID/Name variations

**New Logic:**
- FamilyUID: Full constituency + district + full voter ID
- MemberUID: Sequential counter with minor indicator

**Breaking Change:** Existing FamilyUIDs will change format. Consider data migration if needed.
