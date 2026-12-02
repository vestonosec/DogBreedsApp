using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;
using Microsoft.AspNetCore.Identity;

namespace DogBreedsApp.Models
{
    public class Review
    {
        [Key]
        public int Id { get; set; }

        [Required(ErrorMessage = "Коментарът е задължителен.")]
        [StringLength(1000, MinimumLength = 5, ErrorMessage = "Коментарът трябва да е между 5 и 1000 символа.")]
        public string Comment { get; set; } = null!;

        [Required]
        [Range(1, 5, ErrorMessage = "Оценката трябва да е между 1 и 5.")]
        public int Rating { get; set; }

        public DateTime CreatedOn { get; set; } = DateTime.UtcNow;

        [Required]
        public int DogBreedId { get; set; }

        [ForeignKey(nameof(DogBreedId))]
        public DogBreed DogBreed { get; set; } = null!;

        [Required]
        public string UserId { get; set; } = null!;

        [ForeignKey(nameof(UserId))]
        public IdentityUser User { get; set; } = null!;
    }
}
