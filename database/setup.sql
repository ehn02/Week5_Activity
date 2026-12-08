CREATE TABLE IF NOT EXISTS Students (
    StudentId INTEGER PRIMARY KEY,
    FullName TEXT NOT NULL CHECK (length(trim(FullName)) BETWEEN 1 AND 100),
    Course TEXT NOT NULL CHECK (length(trim(Course)) BETWEEN 1 AND 20),
    YearLevel INTEGER NOT NULL CHECK (typeof(YearLevel) = 'integer' AND YearLevel BETWEEN 1 AND 4)
);
