# Centers Controller - Complete API Documentation

## Base URL
`/api/centers`

---

## Endpoints

### 1. Get All Centers
- **Method:** `GET`
- **Route:** `/api/centers`
- **Description:** Retrieves all centers in the system
- **Request Parameters:** None
- **Response:** `200 OK`
  ```json
  [
    {
      "id": "guid",
      "centerUid": "string",
      "name": "string",
      "address": "string",
      "townid": "guid"
    }
  ]
  ```

---

### 2. Get Center by ID
- **Method:** `GET`
- **Route:** `/api/centers/{id}`
- **Description:** Retrieves a specific center by its ID
- **Path Parameters:**
  - `id` (Guid) - The unique identifier of the center
- **Response:** 
  - `200 OK`
    ```json
    {
      "id": "guid",
      "centerUid": "string",
      "name": "string",
      "address": "string",
      "townid": "guid"
    }
    ```
  - `404 Not Found` - When center with specified ID doesn't exist

---

### 3. Create Center
- **Method:** `POST`
- **Route:** `/api/centers`
- **Description:** Creates a new center
- **Request Body:**
  ```json
  {
    "name": "string",
    "address": "string",
    "townid": "guid",
    "centerUid": "string"
  }
  ```
- **Response:** `201 Created`
  ```json
  {
    "id": "guid",
    "centerUid": "string",
    "name": "string",
    "address": "string",
    "townid": "guid"
  }
  ```
- **Location Header:** `/api/centers/{newId}`

---

### 4. Update Center
- **Method:** `PUT`
- **Route:** `/api/centers/{id}`
- **Description:** Updates an existing center
- **Path Parameters:**
  - `id` (Guid) - The unique identifier of the center to update
- **Request Body:**
  ```json
  {
    "name": "string",
    "address": "string",
    "townid": "guid",
    "centerUid": "string"
  }
  ```
- **Response:**
  - `204 No Content` - Successfully updated
  - `404 Not Found` - When center with specified ID doesn't exist

---

### 5. Delete Center
- **Method:** `DELETE`
- **Route:** `/api/centers/{id}`
- **Description:** Deletes a center by ID
- **Path Parameters:**
  - `id` (Guid) - The unique identifier of the center to delete
- **Response:**
  - `204 No Content` - Successfully deleted
  - `404 Not Found` - When center with specified ID doesn't exist

---

### 6. Get Centers by Town ID
- **Method:** `GET`
- **Route:** `/api/centers/by-town/{townId}`
- **Description:** Retrieves all centers mapped to a specific town (uses town_csc_mapping table)
- **Path Parameters:**
  - `townId` (Guid) - The town ID to get centers for
- **Response:**
  - `200 OK`
    ```json
    [
      {
        "id": "guid",
        "centerUid": "string",
        "name": "string",
        "address": "string",
        "townid": "guid"
      }
    ]
    ```
  - `404 Not Found` - When no centers found for the town ID

---

### 7. Get All Centers with Town Mapping
- **Method:** `GET`
- **Route:** `/api/centers/with-town-mapping`
- **Description:** Retrieves all centers with their associated town information from the mapping table
- **Request Parameters:** None
- **Response:** `200 OK`
  ```json
  [
    {
      "centerUid": "string",
      "townName": "string",
      "centerAddress": "string",
      "centerId": "guid",
      "townId": "guid"
    }
  ]
  ```

---

## Data Models

### CenterDto (Response Model)
```typescript
{
  id: string (Guid),           // Auto-generated unique identifier
  centerUid: string | null,    // Custom center UID
  name: string | null,         // Center name (max 500 chars)
  address: string | null,      // Center address (max 500 chars)
  townid: string (Guid)        // Reference to Town
}
```

### CreateCenterDto (Create Request)
```typescript
{
  name: string | null,         // Center name
  address: string | null,      // Center address
  townid: string (Guid),       // Town ID (required)
  centerUid: string | null     // Custom center UID
}
```

### UpdateCenterDto (Update Request)
```typescript
{
  name: string | null,         // Center name
  address: string | null,      // Center address
  townid: string (Guid),       // Town ID (required)
  centerUid: string | null     // Custom center UID
}
```

---

## Important Notes for UI Team

### Data Types & Formats
1. **GUIDs:** All IDs are GUIDs (UUID format: `xxxxxxxx-xxxx-xxxx-xxxx-xxxxxxxxxxxx`). The `Id` field is auto-generated on creation by the API.

2. **Nullable Fields:** `CenterUid`, `Name`, and `Address` are nullable strings - handle null values appropriately in UI.

3. **Content Type:** All requests and responses use `application/json`

### Relationships & Dependencies
4. **Town Relationship:** Centers are linked to Towns through the `Townid` field and also have a many-to-many relationship via `TownCscMapping` table.

5. **Required API Endpoint for Dropdown:** To populate the Town dropdown filter, use:
   - `GET /api/towns` - Get all towns for the filter dropdown

6. **Special Endpoint:** The `/by-town/{townId}` endpoint uses the `town_csc_mapping` table to find centers, not the direct `townid` field in the centers table.

### Validation Rules
7. **Client-Side Validation:**
   - `Name`: Optional but recommended, max 500 characters
   - `Address`: Optional but recommended, max 500 characters
   - `Townid`: Required, must be a valid GUID from towns list
   - `CenterUid`: Optional, custom identifier

8. **Server-Side Validation:**
   - All GUID fields must be valid GUID format
   - Invalid GUIDs will return 400 Bad Request

### Error Handling
9. **HTTP Status Codes:**
   - `200 OK` - Successful GET request
   - `201 Created` - Successful POST request
   - `204 No Content` - Successful PUT/DELETE request
   - `400 Bad Request` - Invalid request data
   - `404 Not Found` - Resource not found
   - `500 Internal Server Error` - Server error

10. **Error Response Format:**
    ```json
    {
      "message": "Error description",
      "statusCode": 404
    }
    ```

---

## UI Requirements & Specifications

### Form Behavior

#### State Management
Maintain the following state variables:
```javascript
const [formMode, setFormMode] = useState('add'); // 'add' or 'edit'
const [selectedCenterId, setSelectedCenterId] = useState(null);
const [formData, setFormData] = useState({
  name: '',
  address: '',
  townid: '',
  centerUid: ''
});
const [isLoading, setIsLoading] = useState(false);
const [errors, setErrors] = useState({});
```

#### Add/Edit Mode
1. **Default State (Add Mode):**
   - Form should be in "Add" mode by default
   - Submit button should display "Add Center" or "+ Add"
   - All form fields should be empty
   - `formMode = 'add'`
   - `selectedCenterId = null`
   - On successful submission, call `POST /api/centers`
   - Show loading spinner during API call
   - Display success notification: "Center added successfully"

2. **Edit Mode:**
   - When user clicks "Edit" button on any table row:
     - Set `formMode = 'edit'`
     - Set `selectedCenterId = row.id`
     - Populate form fields with row data
     - Scroll to form (optional but recommended)
   - Submit button should change to "Update Center" or "✓ Update"
   - Form title should change to "Edit Center"
   - On successful submission, call `PUT /api/centers/{selectedCenterId}`
   - Show loading spinner during API call
   - Display success notification: "Center updated successfully"

3. **After Successful Submission (Add/Update):**
   - Reset `formMode = 'add'`
   - Reset `selectedCenterId = null`
   - Clear all form fields (reset formData)
   - Change button back to "Add Center"
   - Refresh the table data (re-fetch with current filter)
   - Show success notification (toast/alert)
   - Clear any validation errors

#### Cancel/Reset Functionality
- Provide a "Cancel" or "Reset" button (visible in both modes)
- On click:
  - Set `formMode = 'add'`
  - Set `selectedCenterId = null`
  - Clear all form fields
  - Reset button text to "Add Center"
  - Clear validation errors
  - Do not refresh table data

#### Form Validation
- **Before Submission:**
  - Check if `townid` is selected (required)
  - Validate field lengths (name and address ≤ 500 chars)
  - Show inline validation errors
  - Prevent submission if validation fails

- **On API Error:**
  - Display error message from API response
  - Keep form data intact
  - Allow user to correct and resubmit

### Table Filtering

#### State Management for Filters
```javascript
const [selectedTownId, setSelectedTownId] = useState(null); // null = "All Towns"
const [towns, setTowns] = useState([]);
const [centers, setCenters] = useState([]);
const [isTableLoading, setIsTableLoading] = useState(false);
```

#### Town Filter Implementation
1. **Filter Dropdown/Select:**
   - Add a dropdown/select filter above the table
   - On component mount, fetch towns: `GET /api/towns`
   - Populate dropdown with:
     ```javascript
     [
       { value: null, label: "All Towns" },
       ...towns.map(t => ({ value: t.id, label: t.name }))
     ]
     ```
   - Default selected option: "All Towns" (value = null)
   - Style: Use search/select component for better UX with many towns

2. **Filter Change Handler:**
   ```javascript
   const handleTownFilterChange = async (townId) => {
     setSelectedTownId(townId);
     setIsTableLoading(true);
     
     try {
       if (townId === null) {
         // Fetch all centers
         const response = await GET('/api/centers');
         setCenters(response.data);
       } else {
         // Fetch filtered centers
         const response = await GET(`/api/centers/by-town/${townId}`);
         setCenters(response.data);
       }
     } catch (error) {
       // Handle 404 - no centers found for town
       if (error.status === 404) {
         setCenters([]);
         showNotification('No centers found for selected town', 'info');
       } else {
         showNotification('Error loading centers', 'error');
       }
     } finally {
       setIsTableLoading(false);
     }
   };
   ```

3. **Clear Filter:**
   - When "All Towns" is selected (townId = null)
   - Call API: `GET /api/centers`
   - Display all centers in the table

4. **Filter Persistence:**
   - Store `selectedTownId` in state
   - After any CRUD operation (Add/Update/Delete):
     ```javascript
     // Re-fetch data with current filter
     handleTownFilterChange(selectedTownId);
     ```
   - Maintain the selected filter in dropdown

5. **Loading States:**
   - Show loading spinner/skeleton while fetching towns
   - Show table loading indicator while fetching centers
   - Disable filter dropdown during loading

6. **Empty States:**
   - If no towns available: Show "No towns available" message
   - If no centers for filter: Show "No centers found for selected town"
   - If no centers at all: Show "No centers available. Add your first center!"

### Table Display & Actions

#### Table Columns
Display the following columns:
1. **Center UID** - `centerUid`
2. **Center Name** - `name`
3. **Address** - `address`
4. **Town** - Display town name (fetch from `/api/towns` and map by `townid`)
5. **Actions** - Edit and Delete buttons

#### Action Buttons

**Edit Button Implementation:**
```javascript
const handleEdit = (center) => {
  // Scroll to form (optional)
  formRef.current?.scrollIntoView({ behavior: 'smooth' });
  
  // Set form mode to edit
  setFormMode('edit');
  setSelectedCenterId(center.id);
  
  // Populate form data
  setFormData({
    name: center.name || '',
    address: center.address || '',
    townid: center.townid,
    centerUid: center.centerUid || ''
  });
  
  // Clear any previous errors
  setErrors({});
};
```

**Delete Button Implementation:**
```javascript
const handleDelete = async (centerId, centerName) => {
  // Show confirmation dialog
  const confirmed = await showConfirmDialog({
    title: 'Delete Center',
    message: `Are you sure you want to delete "${centerName}"? This action cannot be undone.`,
    confirmText: 'Delete',
    cancelText: 'Cancel',
    type: 'danger'
  });
  
  if (!confirmed) return;
  
  setIsTableLoading(true);
  
  try {
    await DELETE(`/api/centers/${centerId}`);
    showNotification('Center deleted successfully', 'success');
    
    // Refresh table with current filter
    await handleTownFilterChange(selectedTownId);
  } catch (error) {
    if (error.status === 404) {
      showNotification('Center not found', 'error');
    } else {
      showNotification('Error deleting center', 'error');
    }
  } finally {
    setIsTableLoading(false);
  }
};
```

**View Button (Optional):**
- Open a modal/drawer with center details in read-only mode
- Display all fields including related town information
- Include booking count or other statistics if needed

### Complete UI Flow & Implementation Steps

#### Page Load & Initialization
```
1. Component Mounts
   ↓
2. Fetch Towns: GET /api/towns → Populate filter dropdown
   ↓
3. Fetch All Centers: GET /api/centers → Display in table
   ↓
4. Form initialized in Add mode (empty fields, "Add Center" button)
```

#### User Actions Flow

**Scenario A: Add New Center**
```
1. User fills form (name, address, town, centerUid)
   ↓
2. User clicks "Add Center" button
   ↓
3. Client-side validation runs
   ↓
4. If valid: POST /api/centers with form data
   ↓
5. API returns 201 Created with new center data
   ↓
6. Show success notification
   ↓
7. Clear form and reset to Add mode
   ↓
8. Refresh table (re-apply current filter)
```

**Scenario B: Edit Existing Center**
```
1. User clicks "Edit" button on table row
   ↓
2. Form populates with center data
   ↓
3. Form mode changes to Edit
   ↓
4. Button text changes to "Update Center"
   ↓
5. User modifies fields
   ↓
6. User clicks "Update Center" button
   ↓
7. Client-side validation runs
   ↓
8. If valid: PUT /api/centers/{id} with updated data
   ↓
9. API returns 204 No Content
   ↓
10. Show success notification
    ↓
11. Clear form and reset to Add mode
    ↓
12. Refresh table (re-apply current filter)
```

**Scenario C: Delete Center**
```
1. User clicks "Delete" button on table row
   ↓
2. Show confirmation dialog
   ↓
3. If confirmed: DELETE /api/centers/{id}
   ↓
4. API returns 204 No Content
   ↓
5. Show success notification
   ↓
6. Refresh table (re-apply current filter)
```

**Scenario D: Filter by Town**
```
1. User selects town from dropdown
   ↓
2. If "All Towns": GET /api/centers
   ↓
3. If specific town: GET /api/centers/by-town/{townId}
   ↓
4. Update table with filtered results
   ↓
5. If no results: Show "No centers found" message
   ↓
6. Filter persists during Add/Edit/Delete operations
```

#### Error Handling Flow
```
1. API call fails
   ↓
2. Check error status code
   ↓
3. 400: Show validation errors → Keep form data
   ↓
4. 404: Show "Not found" message → Refresh table
   ↓
5. 500: Show "Server error" message → Keep form data
   ↓
6. Network error: Show "Connection error" → Allow retry
```

---

## Complete Pseudo Code Implementation

### React/Vue/Angular Component Structure

```javascript
// State Management
const [formMode, setFormMode] = useState('add');
const [selectedCenterId, setSelectedCenterId] = useState(null);
const [formData, setFormData] = useState({
  name: '',
  address: '',
  townid: '',
  centerUid: ''
});
const [selectedTownId, setSelectedTownId] = useState(null);
const [towns, setTowns] = useState([]);
const [centers, setCenters] = useState([]);
const [isLoading, setIsLoading] = useState(false);
const [isTableLoading, setIsTableLoading] = useState(false);
const [errors, setErrors] = useState({});

// On Component Mount
useEffect(() => {
  fetchTowns();
  fetchCenters();
}, []);

const fetchTowns = async () => {
  try {
    const response = await api.get('/api/towns');
    setTowns(response.data);
  } catch (error) {
    showNotification('Error loading towns', 'error');
  }
};

const fetchCenters = async (townId = null) => {
  setIsTableLoading(true);
  try {
    const url = townId 
      ? `/api/centers/by-town/${townId}` 
      : '/api/centers';
    const response = await api.get(url);
    setCenters(response.data);
  } catch (error) {
    if (error.status === 404) {
      setCenters([]);
    } else {
      showNotification('Error loading centers', 'error');
    }
  } finally {
    setIsTableLoading(false);
  }
};

// Form Submission Handler
const handleSubmit = async (e) => {
  e.preventDefault();
  
  // Validate
  if (!validateForm()) return;
  
  setIsLoading(true);
  
  try {
    if (formMode === 'add') {
      // Create new center
      await api.post('/api/centers', formData);
      showNotification('Center added successfully', 'success');
    } else {
      // Update existing center
      await api.put(`/api/centers/${selectedCenterId}`, formData);
      showNotification('Center updated successfully', 'success');
    }
    
    // Reset form and refresh table
    resetForm();
    await fetchCenters(selectedTownId);
    
  } catch (error) {
    if (error.status === 400) {
      setErrors(error.response.data);
    } else if (error.status === 404) {
      showNotification('Center not found', 'error');
    } else {
      showNotification('Error saving center', 'error');
    }
  } finally {
    setIsLoading(false);
  }
};

const validateForm = () => {
  const newErrors = {};
  
  if (!formData.townid) {
    newErrors.townid = 'Town is required';
  }
  
  if (formData.name && formData.name.length > 500) {
    newErrors.name = 'Name must be less than 500 characters';
  }
  
  if (formData.address && formData.address.length > 500) {
    newErrors.address = 'Address must be less than 500 characters';
  }
  
  setErrors(newErrors);
  return Object.keys(newErrors).length === 0;
};

const resetForm = () => {
  setFormMode('add');
  setSelectedCenterId(null);
  setFormData({
    name: '',
    address: '',
    townid: '',
    centerUid: ''
  });
  setErrors({});
};

const handleEdit = (center) => {
  setFormMode('edit');
  setSelectedCenterId(center.id);
  setFormData({
    name: center.name || '',
    address: center.address || '',
    townid: center.townid,
    centerUid: center.centerUid || ''
  });
  setErrors({});
  // Scroll to form
  document.getElementById('center-form')?.scrollIntoView({ behavior: 'smooth' });
};

const handleDelete = async (centerId, centerName) => {
  if (!confirm(`Delete "${centerName}"? This cannot be undone.`)) return;
  
  setIsTableLoading(true);
  try {
    await api.delete(`/api/centers/${centerId}`);
    showNotification('Center deleted successfully', 'success');
    await fetchCenters(selectedTownId);
  } catch (error) {
    showNotification('Error deleting center', 'error');
  } finally {
    setIsTableLoading(false);
  }
};

const handleFilterChange = (townId) => {
  setSelectedTownId(townId);
  fetchCenters(townId);
};

// Get town name helper
const getTownName = (townId) => {
  const town = towns.find(t => t.id === townId);
  return town ? town.name : 'Unknown';
};
```

### HTML/JSX Template Structure

```jsx
<div className="centers-page">
  {/* Filter Section */}
  <div className="filter-section">
    <select 
      value={selectedTownId || ''} 
      onChange={(e) => handleFilterChange(e.target.value || null)}
      disabled={isTableLoading}
    >
      <option value="">All Towns</option>
      {towns.map(town => (
        <option key={town.id} value={town.id}>{town.name}</option>
      ))}
    </select>
  </div>

  {/* Form Section */}
  <form id="center-form" onSubmit={handleSubmit}>
    <h3>{formMode === 'add' ? 'Add New Center' : 'Edit Center'}</h3>
    
    <div className="form-group">
      <label>Center UID</label>
      <input
        type="text"
        value={formData.centerUid}
        onChange={(e) => setFormData({...formData, centerUid: e.target.value})}
        placeholder="Enter center UID (optional)"
      />
    </div>
    
    <div className="form-group">
      <label>Center Name</label>
      <input
        type="text"
        value={formData.name}
        onChange={(e) => setFormData({...formData, name: e.target.value})}
        placeholder="Enter center name"
        maxLength={500}
      />
      {errors.name && <span className="error">{errors.name}</span>}
    </div>
    
    <div className="form-group">
      <label>Address</label>
      <textarea
        value={formData.address}
        onChange={(e) => setFormData({...formData, address: e.target.value})}
        placeholder="Enter center address"
        maxLength={500}
      />
      {errors.address && <span className="error">{errors.address}</span>}
    </div>
    
    <div className="form-group">
      <label>Town *</label>
      <select
        value={formData.townid}
        onChange={(e) => setFormData({...formData, townid: e.target.value})}
        required
      >
        <option value="">Select Town</option>
        {towns.map(town => (
          <option key={town.id} value={town.id}>{town.name}</option>
        ))}
      </select>
      {errors.townid && <span className="error">{errors.townid}</span>}
    </div>
    
    <div className="form-actions">
      <button type="submit" disabled={isLoading}>
        {isLoading ? 'Saving...' : (formMode === 'add' ? 'Add Center' : 'Update Center')}
      </button>
      <button type="button" onClick={resetForm} disabled={isLoading}>
        Cancel
      </button>
    </div>
  </form>

  {/* Table Section */}
  <div className="table-section">
    <h3>Centers List</h3>
    
    {isTableLoading ? (
      <div>Loading...</div>
    ) : centers.length === 0 ? (
      <div>No centers found</div>
    ) : (
      <table>
        <thead>
          <tr>
            <th>Center UID</th>
            <th>Name</th>
            <th>Address</th>
            <th>Town</th>
            <th>Actions</th>
          </tr>
        </thead>
        <tbody>
          {centers.map(center => (
            <tr key={center.id}>
              <td>{center.centerUid || '-'}</td>
              <td>{center.name || '-'}</td>
              <td>{center.address || '-'}</td>
              <td>{getTownName(center.townid)}</td>
              <td>
                <button onClick={() => handleEdit(center)}>Edit</button>
                <button onClick={() => handleDelete(center.id, center.name)}>Delete</button>
              </td>
            </tr>
          ))}
        </tbody>
      </table>
    )}
  </div>
</div>
```

---

## API Request/Response Examples

### Example 1: Create a New Center
**Request:**
```http
POST /api/centers
Content-Type: application/json

{
  "name": "Health Center A",
  "address": "123 Main Street, City",
  "townid": "550e8400-e29b-41d4-a716-446655440000",
  "centerUid": "HC001"
}
```

**Response:**
```http
HTTP/1.1 201 Created
Location: /api/centers/660e8400-e29b-41d4-a716-446655440001

{
  "id": "660e8400-e29b-41d4-a716-446655440001",
  "centerUid": "HC001",
  "name": "Health Center A",
  "address": "123 Main Street, City",
  "townid": "550e8400-e29b-41d4-a716-446655440000"
}
```

---

### Example 2: Get Centers by Town ID
**Request:**
```http
GET /api/centers/by-town/550e8400-e29b-41d4-a716-446655440000
```

**Response:**
```http
HTTP/1.1 200 OK

[
  {
    "id": "660e8400-e29b-41d4-a716-446655440001",
    "centerUid": "HC001",
    "name": "Health Center A",
    "address": "123 Main Street, City",
    "townid": "550e8400-e29b-41d4-a716-446655440000"
  },
  {
    "id": "660e8400-e29b-41d4-a716-446655440002",
    "centerUid": "HC002",
    "name": "Health Center B",
    "address": "456 Oak Avenue, City",
    "townid": "550e8400-e29b-41d4-a716-446655440000"
  }
]
```

---

### Example 3: Update a Center
**Request:**
```http
PUT /api/centers/660e8400-e29b-41d4-a716-446655440001
Content-Type: application/json

{
  "name": "Health Center A - Updated",
  "address": "123 Main Street, City, Updated Location",
  "townid": "550e8400-e29b-41d4-a716-446655440000",
  "centerUid": "HC001"
}
```

**Response:**
```http
HTTP/1.1 204 No Content
```

---

### Example 4: Get Centers with Town Mapping
**Request:**
```http
GET /api/centers/with-town-mapping
```

**Response:**
```http
HTTP/1.1 200 OK

[
  {
    "centerUid": "HC001",
    "townName": "Downtown",
    "centerAddress": "123 Main Street, City",
    "centerId": "660e8400-e29b-41d4-a716-446655440001",
    "townId": "550e8400-e29b-41d4-a716-446655440000"
  },
  {
    "centerUid": "HC002",
    "townName": "Downtown",
    "centerAddress": "456 Oak Avenue, City",
    "centerId": "660e8400-e29b-41d4-a716-446655440002",
    "townId": "550e8400-e29b-41d4-a716-446655440000"
  }
]
```
