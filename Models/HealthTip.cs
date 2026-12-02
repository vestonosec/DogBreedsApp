using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;

namespace DogBreedsApp.Models
{
    public class HealthTip
    {
        [Key]
        public int Id { get; set; }

        [Required(ErrorMessage = "Заглавието е задължително.")]
        [StringLength(120, MinimumLength = 5, ErrorMessage = "Заглавието трябва да е между 5 и 120 символа.")]
        public string Title { get; set; } = null!;

        [Required(ErrorMessage = "Съдържанието е задължително.")]
        [StringLength(3000, MinimumLength = 20, ErrorMessage = "Съдържанието трябва да е между 20 и 3000 символа.")]
        public string Content { get; set; } = null!;

        [Required]
        [StringLength(50)]
        public string Category { get; set; } = null!;

        public DateTime PublishedOn { get; set; } = DateTime.UtcNow;

        public int? DogBreedId { get; set; }

        [ForeignKey(nameof(DogBreedId))]
        public DogBreed? DogBreed { get; set; }
    }
}
