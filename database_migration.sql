-- Database Migration Script for ProjectManagerDesigner
-- This script adds the Photo column to the Users table for existing databases

USE ProjectManagerDB;
GO

-- Add Photo column to Users table if it doesn't exist
IF NOT EXISTS (SELECT * FROM sys.columns WHERE object_id = OBJECT_ID('Users') AND name = 'Photo')
BEGIN
    ALTER TABLE Users ADD Photo NVARCHAR(MAX) NOT NULL DEFAULT '';
    PRINT 'Photo column added to Users table successfully.';
END
ELSE
BEGIN
    PRINT 'Photo column already exists in Users table.';
END
GO

-- Update existing users to have empty photo path if Photo is NULL
UPDATE Users SET Photo = '' WHERE Photo IS NULL;
PRINT 'Existing users updated with empty photo paths.';

-- Verify the changes
SELECT TOP 5 Email, Photo FROM Users;
PRINT 'Migration completed successfully!';
