using System;

namespace Kyrsach
{
    public class Skill
    {
        public Guid Id { get; private set; }
        public string Title { get; set; } = string.Empty;

        public Skill(Guid id, string title)
        {
            Id = id;
            Title = title;
        }
    }
}