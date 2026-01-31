
-- Create the database if it doesn't exist
CREATE DATABASE IF NOT EXISTS recettes
CHARACTER SET utf8mb4
COLLATE utf8mb4_unicode_ci;

-- Use the database
USE recettes;

-- Drop the table if it exists (for clean reinstall)
DROP TABLE IF EXISTS recipe;

-- Create the recipe table
CREATE TABLE recipe (
    -- Primary key with auto-increment
    id INT PRIMARY KEY AUTO_INCREMENT,
    
    -- Recipe title (required, max 255 characters)
    title VARCHAR(255) NOT NULL,
    
    -- Ingredients list (stored as text, can be multi-line)
    ingredients TEXT NOT NULL,
    
    -- Optional path to recipe image
    imagePath VARCHAR(255) DEFAULT NULL,
    
    -- Timestamp when recipe was created
    created_at DATETIME DEFAULT CURRENT_TIMESTAMP
) ENGINE=InnoDB DEFAULT CHARSET=utf8mb4 COLLATE=utf8mb4_unicode_ci;

-- =====================================================
-- Sample Data (Optional - for testing)
-- =====================================================
-- Insert some sample recipes to test the application

INSERT INTO recipe (title, ingredients, imagePath, created_at) VALUES
(
    'Crêpes Françaises',
    '250g de farine\n4 œufs\n500ml de lait\n50g de beurre fondu\n1 pincée de sel\n2 cuillères à soupe de sucre',
    NULL,
    NOW()
),
(
    'Ratatouille Provençale',
    '2 aubergines\n2 courgettes\n2 poivrons rouges\n4 tomates\n1 oignon\n3 gousses d\'ail\nHuile d\'olive\nHerbes de Provence\nSel et poivre',
    NULL,
    NOW()
),
(
    'Tarte Tatin',
    '6-8 pommes (Golden ou Granny Smith)\n150g de sucre\n100g de beurre\n1 pâte feuilletée\n1 cuillère à café de cannelle (optionnel)',
    NULL,
    NOW()
);

-- =====================================================
-- Verification Query
-- =====================================================
-- Run this to verify the setup was successful
SELECT * FROM recipe;

-- You should see 3 sample recipes if everything worked correctly
