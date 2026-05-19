namespace Notes.Models
{

    public class Note
    {
        public int Id { get; set; }
        public string? Title { get; set; }
        public string? Description { get; set; }
        public Uri? ImageUrl { get; set; }
        public bool IsImportant { get; set; } = false;
        public int SortingOrder { get; set; }
        public DateTime CreatedAt { get; set; } = DateTime.Now;
        public DateTime UpdatedAt { get; set; } = DateTime.Now;

        public Note(string title)
        {
            Title = title;
        }

        public Note(EditableNote editable) : this(editable.Title!)
        {
            Description = editable.Description;
            ImageUrl = !string.IsNullOrWhiteSpace(editable.ImageUrl) ? new Uri(editable.ImageUrl) : null;
        }

        public void Update(EditableNote editable)
        {
            Title = editable.Title!;
            Description = editable.Description;
            ImageUrl = !string.IsNullOrWhiteSpace(editable.ImageUrl) ? new Uri(editable.ImageUrl) : null;
            UpdatedAt = DateTime.Now;
        }

        public void ToggleImportance()
        {
            IsImportant = !IsImportant;
            UpdatedAt = DateTime.Now;
        }
    }
}
