using System.ComponentModel.DataAnnotations;

namespace Notes.Models
{
    public class EditableNote : IValidatableObject
    {
        [Required]
        public string? Title { get; set; }
        public string? Description { get; set; }
        [Url]
        public string? ImageUrl { get; set; }

        public IEnumerable<ValidationResult> Validate(ValidationContext validationContext)
        {
            if (string.IsNullOrWhiteSpace(Title))
            {
                yield return new ValidationResult("Заголовок - обязательное поле", [nameof(Title)]);
            }
        }
    }
}
