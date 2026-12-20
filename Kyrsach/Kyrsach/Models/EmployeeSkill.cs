using System;

namespace Kyrsach
{
    public class EmployeeSkill
    {
        public Guid EmployeeId { get; set; }
        public Guid SkillId { get; set; }
        public int Level { get; set; }
    }
}