namespace Application.Common.Constants
{
    namespace Application.Common.Constants
    {
        public static class Lookups //Every value that is a constant and must be spelled the same way every time is in this class as a static readonly list of strings, to keep it consistent across the application
        {
            public static readonly IReadOnlyList<string> Majors =
            [
                "Computer Science", "Software Engineering", "Cybersecurity",
            "Data Science", "Graphic Design", "Electrical Engineering"
            ];

            public static readonly IReadOnlyList<string> Cities =
            [
                "Amman", "Irbid", "Zarqa", "Aqaba", "Salt", "Mafraq",
            "Jerash", "Ajloun", "Karak", "Tafilah", "Ma'an", "Madaba"
            ];

            public static readonly IReadOnlyList<string> Industries =
            [
                "Software Development", "IT Services", "Banking", "Telecommunications",
            "Education", "Healthcare", "Engineering", "Marketing", "Other"
            ];

            public static readonly IReadOnlyList<string> WorkTypes = ["Remote", "Hybrid", "On-site"];

            // Returns the canonical spelling from the list, or null if the value is not in it.
            public static string? Match(IReadOnlyList<string> list, string? value) => //Takes a list of readonly strings and a value, then matches the value to the list and returns the correct spelling from the list if it exists or else null
                string.IsNullOrWhiteSpace(value)
                    ? null                                                                                                //If the value is null or whitespace it returns null 
                    : list.FirstOrDefault(item => string.Equals(item, value.Trim(), StringComparison.OrdinalIgnoreCase)); //Else it checks each Item in the list against the value after trimmimg it and making it not case sensitive
        }
    }
}