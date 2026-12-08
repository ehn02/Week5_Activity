CREATE TABLE IF NOT EXISTS Pets (
    PetId INTEGER PRIMARY KEY,
    PetName TEXT NOT NULL CHECK (length(trim(PetName)) BETWEEN 1 AND 100),
    OwnerName TEXT NOT NULL CHECK (length(trim(OwnerName)) BETWEEN 1 AND 100),
    Species TEXT NOT NULL CHECK (length(trim(Species)) BETWEEN 1 AND 50)
);
