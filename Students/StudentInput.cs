namespace Week5_Activity.Students;

public sealed record StudentInput(string FullName, string Course, int YearLevel)
{
    public static bool TryCreate(string? name, string? course, string? yearText,
        out StudentInput? input, out string error)
    {
        input = null;
        string fullName = name?.Trim() ?? "";
        string courseName = course?.Trim() ?? "";
        if (fullName.Length is < 1 or > 100)
        {
            error = "Enter a full name of 1 to 100 characters.";
            return false;
        }
        if (courseName.Length is < 1 or > 20)
        {
            error = "Enter a course of 1 to 20 characters.";
            return false;
        }
        if (!int.TryParse(yearText, out int year))
        {
            error = "Enter a numeric year level from 1 to 4.";
            return false;
        }
        if (year is < 1 or > 4)
        {
            error = "Year level must be from 1 to 4.";
            return false;
        }
        input = new StudentInput(fullName, courseName, year);
        error = "";
        return true;
    }
}
