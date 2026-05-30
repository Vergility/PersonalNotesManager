using System;

namespace uchebka1.Models
{
    public class Note
    {
        public Guid Id { get; set; } = Guid.NewGuid();
        public string Title { get; set; } = string.Empty;
        public string Description { get; set; } = string.Empty;
        public string AuthorName { get; set; } = "Студент";
        public DateTime CreatedAt { get; set; } = DateTime.Now;
        public NoteStatus Status { get; set; } = NoteStatus.Active;
        public string Priority { get; set; } = "Средний";
    }
}
