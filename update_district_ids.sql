-- PostgreSQL query to update district_id column with sequential numbers (01, 02, 03, etc.)
-- Based on alphabetical order of district names

-- First, make sure the district_id column exists
-- ALTER TABLE district ADD COLUMN IF NOT EXISTS district_id VARCHAR(10);

-- Update district_id with zero-padded sequential numbers based on name order
UPDATE district
SET district_id = LPAD(subquery.row_num::text, 2, '0')
FROM (
    SELECT 
        id,
        ROW_NUMBER() OVER (ORDER BY name) as row_num
    FROM district
) AS subquery
WHERE district.id = subquery.id;

-- Verify the update
SELECT district_id, name 
FROM district 
ORDER BY district_id;
