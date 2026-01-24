# Rebooking API Documentation

## Overview
The Rebooking API allows rebooking appointments for existing family members who missed their previous booking or need to reschedule. This **simplified version** only requires familyuid and member UIDs, automatically using existing booking details unless you want to update them.

## Key Changes (Simplified)
✅ **Minimal input required** - Only familyuid and member UIDs needed
✅ **Auto-use existing values** - Center, slot, date automatically from previous booking
✅ **Optional updates** - Provide only values you want to change (center, slot, or date)
✅ **No karyakarta required** - Uses existing karyakarta unless you provide a new name
✅ **Smart defaults** - Fetches all required data from existing bookings

## Endpoint
```
POST /api/Bookings/rebook
Content-Type: application/json
```

## Request Structure (Simplified)

### RebookingRequestDto

```json
{
  "familyuid": "string",                // Family UID (required) - must exist in system
  "familymemberuids": ["string"],       // Array of member UIDs (optional - empty = rebook all)
  
  // All fields below are OPTIONAL - provide only if you want to update them
  "cscid": "guid",                      // New Center/CSC ID (optional)
  "slotid": 0,                          // New time slot ID (optional)
  "appointmentdate": "15/01/2026",      // New appointment date (optional, format: dd/MM/yyyy)
  "karyakartaName": "string"            // New Karyakarta name (optional)
}
```

## Usage Scenarios

### Scenario 1: Rebook Entire Family (Keep Same Center/Slot/Date)
**Use Case:** Family missed appointment, rebook with same details
```json
{
  "familyuid": "698100352",
  "familymemberuids": []
}
```
✅ Uses existing center, slot, date, and karyakarta

---

### Scenario 2: Rebook Entire Family (Change Date Only)
**Use Case:** Family wants different date but same slot and center
```json
{
  "familyuid": "698100352",
  "familymemberuids": [],
  "appointmentdate": "20/01/2026"
}
```
✅ Uses existing center and slot, updates date

---

### Scenario 3: Rebook Specific Members (Change Slot)
**Use Case:** Only 2 members missed, want different time slot
```json
{
  "familyuid": "698100352",
  "familymemberuids": ["03525698", "03525699"],
  "slotid": 2
}
```
✅ Uses existing center and date, updates slot

---

### Scenario 4: Rebook with New Center and Date
**Use Case:** Reschedule to different center and date
```json
{
  "familyuid": "698100352",
  "familymemberuids": ["03525698"],
  "cscid": "82fbfdaf-563d-43eb-9730-9a036fa6848e",
  "appointmentdate": "18/01/2026"
}
```
✅ Updates center and date, uses existing slot

---

### Scenario 5: Complete Update (All Fields)
**Use Case:** Need to change everything including karyakarta
```json
{
  "familyuid": "698100352",
  "familymemberuids": ["03525698"],
  "cscid": "72fbfdaf-563d-43eb-9730-9a036fa6848e",
  "slotid": 3,
  "appointmentdate": "18/01/2026",
  "karyakartaName": "Ramesh Kumar"
}
```
✅ Updates all fields

## Response Structure

### Success Response (200 OK)

```json
{
  "success": true,
  "message": "Successfully rebooked 3 member(s) for family 8901510",
  "data": {
    "familyuid": "8901510",
    "familyheadname": "Rajesh Kumar",
    "rebookedMembersCount": 3,
    "rebookedMembers": [
      {
        "newBookingId": "new-booking-guid",
        "oldBookingId": "old-booking-guid",
        "familymemberuid": "89017890",
        "name": "Rajesh Kumar",
        "slotid": 2,
        "appointmentdate": "2026-01-30",
        "previousStatus": "Confirmed",
        "newStatus": "Confirmed"
      },
      {
        "newBookingId": "new-booking-guid-2",
        "oldBookingId": "old-booking-guid-2",
        "familymemberuid": "89011891",
        "name": "Priya Kumar",
        "slotid": 2,
        "appointmentdate": "2026-01-30",
        "previousStatus": "Confirmed",
        "newStatus": "Confirmed"
      },
      {
        "newBookingId": "new-booking-guid-3",
        "oldBookingId": null,
        "familymemberuid": "8901_M_Neha",
        "name": "Neha Kumar",
        "slotid": 2,
        "appointmentdate": "2026-01-30",
        "previousStatus": "No Previous Booking",
        "newStatus": "Confirmed"
      }
    ]
  },
  "errors": []
}
```

### Error Response (404 Not Found)

```json
{
  "success": false,
  "message": "Family with UID 8901510 not found",
  "data": null,
  "errors": [
    "Family does not exist in system"
  ]
}
```

### Error Response (400 Bad Request)

```json
{
  "success": false,
  "message": "Invalid slot ID",
  "data": null,
  "errors": [
    "Slot with ID 999 does not exist"
  ]
}
```

## Business Logic

### What Happens During Rebooking?

1. **Validate Family**
   - Checks if family exists in database by Family UID
   
2. **Validate Slot**
   - Checks if new slot ID exists in bookingslots table

3. **Handle Karyakarta**
   - Finds existing Karyakarta by name or creates new one
   - Links rebooking to Karyakarta

4. **Get Members to Rebook**
   - If `familymemberuids` is empty → Rebooks ALL family members
   - If `familymemberuids` has values → Rebooks only specified members

5. **For Each Member:**
   - Finds most recent previous booking (if exists)
   - Updates previous booking status to "Rebooked" (if not "Completed")
   - Creates new booking with status "Confirmed"
   - Records both old and new booking IDs in response

6. **Transaction Commit**
   - All changes committed together
   - If any error occurs, all changes are rolled back

## Status Workflow

```
Previous Booking Status → "Rebooked"
New Booking Status → "Confirmed"

Exception: If previous booking status was "Completed", it remains "Completed"
```

## Validation Rules

- ✅ Family UID must exist in system
- ✅ Slot ID must exist in bookingslots table
- ✅ If member UIDs specified, they must belong to the family
- ✅ Karyakarta name is required
- ✅ All required fields must be provided
- ✅ Transaction rollback on any error

## Database Tables Affected

### 1. Bookings Table (UPDATE)
- Previous bookings: Status changed to "Rebooked"

### 2. Bookings Table (INSERT)
- New bookings created with status "Confirmed"

### 3. Karyakarta Table (INSERT/UPDATE)
- Creates new Karyakarta if doesn't exist
- Links rebooking to existing Karyakarta

## Testing with Swagger

1. Navigate to `http://localhost:5196/swagger`
2. Find `POST /api/Bookings/rebook`
3. Click "Try it out"
4. Use one of the example JSONs above
5. Update values with valid data from your database
6. Click "Execute"
7. Check the response

## Testing with cURL

```bash
curl -X POST "http://localhost:5196/api/Bookings/rebook" \
  -H "Content-Type: application/json" \
  -d @- << EOF
{
  "familyuid": "8901510",
  "familymemberuids": [],
  "cscid": "a1b2c3d4-e5f6-7890-abcd-ef1234567890",
  "townid": "f3e3d494-cea9-48f1-9220-01944c7da377",
  "constituencynumber": 15,
  "slotid": 2,
  "appointmentdate": "2026-01-30",
  "bookedby": "00000000-0000-0000-0000-000000000001",
  "karyakartaName": "Sukhwinder Singh"
}
EOF
```

## Common Use Cases

### Use Case 1: Family Missed Appointment
**Scenario:** Entire family couldn't make it to their appointment

**Solution:** Rebook entire family
```json
{
  "familyuid": "8901510",
  "familymemberuids": [],
  ...
}
```

### Use Case 2: One Member Was Sick
**Scenario:** One family member was sick and missed appointment

**Solution:** Rebook only that member
```json
{
  "familyuid": "8901510",
  "familymemberuids": ["89017890"],
  ...
}
```

### Use Case 3: Change to Different Center
**Scenario:** Family wants to visit a different center

**Solution:** Rebook with new cscid and townid
```json
{
  "familyuid": "8901510",
  "cscid": "new-center-guid",
  "townid": "new-town-guid",
  ...
}
```

### Use Case 4: Reschedule to Later Date
**Scenario:** Family needs to postpone to next week

**Solution:** Rebook with new date and slot
```json
{
  "familyuid": "8901510",
  "appointmentdate": "2026-02-05",
  "slotid": 3,
  ...
}
```

## Error Scenarios

| Error | Response Code | Message |
|-------|---------------|---------|
| Family not found | 404 | Family with UID {id} not found |
| No members specified and none found | 404 | No family members found to rebook |
| Invalid slot ID | 400 | Invalid slot ID |
| Database error | 500 | Failed to rebook family |
| Partial failure | 400 | Rebooking partially failed |

## Integration Notes

When integrating with frontend:

1. **Get existing Family UID** from previous booking or family search
2. **Show family member list** with checkboxes for selective rebooking
3. **Allow user to select:**
   - New center/CSC
   - New time slot
   - New appointment date
4. **If all members checked** → Send empty `familymemberuids` array
5. **If specific members checked** → Send their UIDs in array
6. **Display response** showing:
   - Previous booking status
   - New booking confirmation
   - New booking IDs for records

## Key Differences from New Booking

| Feature | New Booking | Rebooking |
|---------|-------------|-----------|
| Family data | Creates new | Uses existing |
| Member data | Creates new | Uses existing |
| Previous booking | N/A | Marked as "Rebooked" |
| Family UID | Auto-generated | Must be provided |
| Member UIDs | Auto-generated | Must exist |

## Benefits

✅ **Simplified Process** - No need to re-enter family details
✅ **Data Integrity** - Maintains history of bookings
✅ **Flexibility** - Rebook one, some, or all members
✅ **Audit Trail** - Links new booking to previous one
✅ **Status Tracking** - Clear distinction between original and rebooked appointments
