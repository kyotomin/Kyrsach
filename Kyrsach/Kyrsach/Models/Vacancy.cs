using System;

namespace Kyrsach
{
    public class Vacancy
    {
        public Guid Id { get; private set; }
        public string Title { get; set; } = string.Empty;
        public DateTime CreatedAt { get; private set; }
    }
}