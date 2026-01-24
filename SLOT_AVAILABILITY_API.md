# Slot Availability API Documentation

## Overview
The Slot Availability API provides real-time information about booking slot availability for a specific center on a specific date. It shows:
- Total capacity and booked count
- Remaining slots per time slot
- Utilization percentage
- Slot status (Available, Limited, Full, Inactive)

## Endpoint
```
GET /api/Bookings/slot-availability?cscid={guid}&appointmentdate={date}
```

## Query Parameters

| Parameter | Type | Required | Description | Example |
|-----------|------|----------|-------------|---------|
| cscid | Guid | Yes | Center/CSC ID | a1b2c3d4-e5f6-7890-abcd-ef1234567890 |
| appointmentdate | DateOnly | Yes | Date to check availability | 2026-01-25 |

## Response Structure

### Success Response (200 OK)

```json
{
  "cscid": "a1b2c3d4-e5f6-7890-abcd-ef1234567890",
  "centerName": "Center ABC",
  "appointmentdate": "2026-01-25",
  "totalSlotsAvailable": 3,
  "totalCapacity": 200,
  "totalBooked": 75,
  "totalRemaining": 125,
  "slots": [
    {
      "slotId": 1,
      "slotName": "Morning Slot",
      "startTime": "09:00:00",
      "endTime": "10:00:00",
      "timeRange": "09:00 AM - 10:00 AM",
      "maxCount": 50,
      "bookedCount": 45,
      "remainingCount": 5,
      "utilizationPercentage": 90.0,
      "isAvailable": true,
      "isActive": true,
      "status": "Limited"
    },
    {
      "slotId": 2,
      "slotName": "Mid Morning Slot",
      "startTime": "10:00:00",
      "endTime": "11:00:00",
      "timeRange": "10:00 AM - 11:00 AM",
      "maxCount": 50,
      "bookedCount": 50,
      "remainingCount": 0,
      "utilizationPercentage": 100.0,
      "isAvailable": false,
      "isActive": true,
      "status": "Full"
    },
    {
      "slotId": 3,
      "slotName": "Late Morning Slot",
      "startTime": "11:00:00",
      "endTime": "12:00:00",
      "timeRange": "11:00 AM - 12:00 PM",
      "maxCount": 50,
      "bookedCount": 20,
      "remainingCount": 30,
      "utilizationPercentage": 40.0,
      "isAvailable": true,
      "isActive": true,
      "status": "Available"
    },
    {
      "slotId": 4,
      "slotName": "Afternoon Slot",
      "startTime": "14:00:00",
      "endTime": "15:00:00",
      "timeRange": "02:00 PM - 03:00 PM",
      "maxCount": 50,
      "bookedCount": 10,
      "remainingCount": 40,
      "utilizationPercentage": 20.0,
      "isAvailable": true,
      "isActive": true,
      "status": "Available"
    }
  ]
}
```

## Field Descriptions

### Summary Level
- `cscid` - Center GUID
- `centerName` - Name of the center
- `appointmentdate` - Date being queried
- `totalSlotsAvailable` - Number of slots with remaining capacity (count of slots where remainingCount > 0)
- `totalCapacity` - Sum of maxCount across all slots
- `totalBooked` - Total confirmed bookings across all slots
- `totalRemaining` - Total remaining capacity (totalCapacity - totalBooked)

### Slot Level
- `slotId` - Slot ID
- `slotName` - Name/label of the slot
- `startTime` - Start time (TimeSpan format)
- `endTime` - End time (TimeSpan format)
- `timeRange` - Formatted time range (e.g., "09:00 AM - 10:00 AM")
- `maxCount` - Maximum capacity for this slot
- `bookedCount` - Number of confirmed bookings for this slot
- `remainingCount` - Available spots (maxCount - bookedCount)
- `utilizationPercentage` - Percentage of slot filled (bookedCount / maxCount * 100)
- `isAvailable` - Boolean indicating if slot has capacity (remainingCount > 0)
- `isActive` - Boolean from slot master (inactive slots shown but marked)
- `status` - Current status of the slot

## Slot Status Values

| Status | Condition | Description |
|--------|-----------|-------------|
| **Available** | remainingCount > 20% of maxCount | Plenty of slots available |
| **Limited** | remainingCount ≤ 20% of maxCount | Limited availability (less than 20% remaining) |
| **Full** | remainingCount = 0 | No slots available |
| **Inactive** | isActive = false | Slot is not active |

## Business Logic

### Important: One Booking Per Member
Each family member gets **one separate booking record**. This means:
- Family of 1 person = 1 booking record = occupies 1 slot
- Family of 4 people = 4 booking records = occupies 4 slots
- Family of 10 people = 10 booking records = occupies 10 slots

**Example:**
If a family of 5 books slot #1:
- 5 separate booking records are created
- BookedCount for slot #1 increases by 5
- RemainingCount for slot #1 decreases by 5

### Booking Count Calculation
Only bookings with status **"Confirmed"** are counted. This means:
- ✅ Counted: Status = "Confirmed"
- ❌ Not Counted: Status = "Cancelled", "Rebooked", "Completed", "No Show", etc.

**Each booking record = 1 person = 1 slot occupied**

### Deduction Logic
```
RemainingCount = MaxCount - BookedCount
```

Where:
- `MaxCount` = Slot master max_count value (e.g., 50 people)
- `BookedCount` = Count of booking records WHERE:
  - cscid = {requested center}
  - appointmentdate = {requested date}
  - slotid = {current slot}
  - bookingstatus = "Confirmed"
  - **Note:** Each booking record = 1 family member = 1 person

**Example Calculation:**
- Slot MaxCount = 50 people
- 10 families booked:
  - Family 1: 4 members = 4 bookings
  - Family 2: 2 members = 2 bookings
  - Family 3: 5 members = 5 bookings
  - Family 4: 3 members = 3 bookings
  - ... (total 35 members across 10 families)
- BookedCount = 35 (total booking records)
- RemainingCount = 50 - 35 = **15 people can still book**

### Utilization Calculation
```
UtilizationPercentage = (BookedCount / MaxCount) × 100
```

Rounded to 2 decimal places.

## Use Cases

### Use Case 1: Check Before Booking
**Scenario:** User wants to book for a family, needs to see available slots

**Request:**
```
GET /api/Bookings/slot-availability?cscid=a1b2c3d4-e5f6-7890-abcd-ef1234567890&appointmentdate=2026-01-25
```

**UI Display:**
- Show only slots where `isAvailable = true` and `status != "Inactive"`
- Display `timeRange` for user-friendly format
- Show `remainingCount` as badge
- Color code by status:
  - Green: Available
  - Yellow: Limited
  - Red: Full
  - Gray: Inactive

### Use Case 2: Real-Time Availability Dashboard
**Scenario:** Admin wants to monitor center capacity
entire family
// Since each member = 1 booking = 1 slot, family of 5 needs 5 slots
const familySize = 5;

if (slot.remainingCount >= familySize) {
  // Slot can accommodate all 5 members
  // After booking, slot.bookedCount will increase by 5
  // And slot.remainingCount will decrease by 5
  allowBooking();
} else {
  // Show message: "This slot has only {remainingCount} spots available"
  // Family of 5 cannot book in this slot
  showError(`This slot can only accommodate ${slot.remainingCount} more people`);
}
```

**Real Example:**
- Slot has maxCount = 50, bookedCount = 46, remainingCount = 4
- Family of 5 tries to book
- System checks: 4 < 5 → Not enough space
- Family of 3 tries to book
- System checks: 4 >= 3 → Booking allowed
- After booking: bookedCount = 49, remainingCount = 1
### Use Case 3: Multi-Member Family Booking
**Scenario:** Family of 5 needs to book

**Logic:**
```javascript
// Check if slot can accommodate family
if (slot.remainingCount >= familySize) {
  // Allow booking
} else {
  // Show message: "This slot has only {remainingCount} spots available"
}
```

### Use Case 4: Alternative Slot Recommendation
**Scenario:** Preferred slot is full, suggest alternatives

**Logic:**
```javascript
// Filter available slots
availableSlots = slots.filter(s => 
  s.isAvailable && 
  s.status === "Available" && 
  s.remainingCount >= familySize
);

// Sort by remaining capacity (most available first)
availableSlots.sort((a, b) => b.remainingCount - a.remainingCount);
```

## Error Responses

### 404 Not Found - Center Not Found
```json
{
  "message": "Center with ID a1b2c3d4-e5f6-7890-abcd-ef1234567890 not found"
}
```

### 500 Internal Server Error
```json
{
  "message": "Failed to get slot availability",
  "error": "Database connection failed"
}
```

## Testing Examples

### Example 1: Check Availability for Today
```bash
curl "http://localhost:5196/api/Bookings/slot-availability?cscid=a1b2c3d4-e5f6-7890-abcd-ef1234567890&appointmentdate=2026-01-15"
```

### Example 2: Check Availability for Next Week
```bash
curl "http://localhost:5196/api/Bookings/slot-availability?cscid=a1b2c3d4-e5f6-7890-abcd-ef1234567890&appointmentdate=2026-01-22"
```

### Example 3: Using PowerShell
```powershell
$cscid = "a1b2c3d4-e5f6-7890-abcd-ef1234567890"
$date = "2026-01-25"
Invoke-RestMethod -Uri "http://localhost:5196/api/Bookings/slot-availability?cscid=$cscid&appointmentdate=$date"
```

## Integration with Booking Flow

### Step 1: Select Center & Date
User selects center and appointment date from dropdowns.

### Step 2: Fetch Slot Availability
```javascript
const response = await fetch(
  `/api/Bookings/slot-availability?cscid=${centerId}&appointmentdate=${date}`
);
const availability = await response.json();
```

### Step 3: Display Available Slots
```javascript
const availableSlots = availability.slots.filter(s => s.isAvailable && s.isActive);

availableSlots.forEach(slot => {
  displaySlot({
    label: slot.timeRange,
    remaining: slot.remainingCount,
    status: slot.status,
    slotId: slot.slotId
  });
});
```

### Step 4: Validate Before Booking
```javascript
function canBookFamily(slotId, familySize) {
  const slot = availability.slots.find(s => s.slotId === slotId);
  return slot && slot.remainingCount >= familySize;
}
```

### Step 5: Create Booking
If validation passes, call the family-booking endpoint with selected `slotid`.

## Performance Considerations

### Database Query Optimization
- Uses indexed columns: `cscid`, `appointmentdate`, `slotid`, `bookingstatus`
- Single query with GROUP BY for booking counts
- Efficient dictionary lookup for O(1) access

### Caching Strategy (Optional Enhancement)
```csharp
// Cache availability for 1 minute
[ResponseCache(Duration = 60, Location = ResponseCacheLocation.Any)]
public async Task<ActionResult<SlotAvailabilityResponseDto>> GetSlotAvailability(...)
```

### Real-Time Updates
For real-time updates, consider:
- WebSocket connection for live slot updates
- Polling every 30-60 seconds
- Server-Sent Events (SSE) for push notifications

## Best Practices

### 1. Check Availability Before Booking
Always call this endpoint before showing booking form to ensure data is current.

### 2. Handle Race Conditions
Between checking availability and creating booking:
- Slot might fill up
- Handle booking API errors gracefully
- Show user-friendly messages

### 3. Refresh After Each Booking
After successful booking:
```javascript
// Refresh availability
await fetchSlotAvailability(centerId, date);
```

### 4. Show Visual Indicators
- Progress bars for utilization
- Color-coded status badges
- Disabled buttons for full/inactive slots

### 5. Mobile Optimization
- Show compact view with essential info
- Swipeable slot cards
- Pull-to-refresh availability

## Advanced Features (Future Enhancement)

### 1. Multi-Date Availability
Get availability for multiple dates in one call:
```
GET /api/Bookings/slot-availability-range?cscid={guid}&startdate={date}&enddate={date}
```

### 2. Multi-Center Comparison
Compare availability across multiple centers:
```
GET /api/Bookings/slot-availability-centers?cscids={guid1},{guid2}&appointmentdate={date}
```

### 3. Slot Recommendations
AI-powered slot recommendations based on:
- Historical data
- User preferences
- Distance from user location
- Traffic patterns

### 4. Waitlist Feature
When slot is full:
- Add to waitlist
- Notify when spot becomes available
- Automatic rebooking option

## Summary

✅ **Real-time availability** - Current slot status for any center/date
✅ **Detailed metrics** - Capacity, booked, remaining, utilization
✅ **Smart status** - Available, Limited, Full, Inactive
✅ **User-friendly** - Formatted time ranges, clear indicators
✅ **Efficient** - Optimized queries, single database hit
✅ **Flexible** - Supports any center, any date, any slot configuration
