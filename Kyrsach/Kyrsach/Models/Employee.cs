using System;

namespace Kyrsach
{
    public class Employee
    {
        public Guid Id {  get; private set; }
        public string FullName { get; set; } = string.Empty;
        public string Position { get; set; } = string.Empty;
        public int ExperienceYears { get; set; }

        public Employee(Guid id, string fullName, string position, int experienceYears)
        {
            Id = id;
            FullName = fullName;
            Position = position;
            ExperienceYears = experienceYears;
        }
    }
}