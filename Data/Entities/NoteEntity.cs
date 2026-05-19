using Notes.Models;

namespace Notes.Data.Entities
{
    public class NoteEntity
    {
        public int Id { get; set; }
        public string Title { get; set; } = string.Empty;
        public string? Description { get; set; }
        public string? ImageUrl { get; set; }
        public int SortingOrder { get; set; }
        public bool IsImportant { get; set;  }
        public DateTime CreatedAt { get; set; } = DateTime.Now;
        public DateTime UpdatedAt { get; set; } = DateTime.Now;

        public NoteEntity()
        {
        }

        public NoteEntity(EditableNote editable)
        {
            Title = editable.Title!;
            Description = editable.Description;
            ImageUrl = editable.ImageUrl;
        }

        public void Update(EditableNote editable)
        {
            Title = editable.Title!;
            Description = editable.Description;
            ImageUrl = editable.ImageUrl;
            UpdatedAt = DateTime.Now;
        }

        public void ToggleImportance()
        {
            IsImportant = !IsImportant;
            UpdatedAt = DateTime.Now;
        }

        public Note ToNote() => new(Title)
        {
            Id = Id,
            Description = Description,
            ImageUrl = !string.IsNullOrWhiteSpace(ImageUrl) ? new Uri(ImageUrl) : null,
            IsImportant = IsImportant,
            CreatedAt = CreatedAt,
            UpdatedAt = UpdatedAt,
        };
    }
}
