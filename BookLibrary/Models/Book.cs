

using System.ComponentModel.DataAnnotations;

namespace BookLibrary.Models
{
    public class Book
    {
        public int Id { get; set; }

        [Required(ErrorMessage = "სათაური სავალდებულოა")]
        [StringLength(200, ErrorMessage = "მაქსიმუმ 200 სიმბოლო")]
        public string Title { get; set; } = string.Empty;


        [Required(ErrorMessage = "ავტორი სავალდებულოა")]
        [StringLength(100, ErrorMessage = "Max 100 symbol")]
        public string Author { get; set; } = string.Empty;


        [Required(ErrorMessage = "ჟანრი სავალდებულოა")]
        [StringLength(100)]
        public string Genre { get; set; } = string.Empty;

        [Required]
        [Range(500, 2050, ErrorMessage = "Enter valid year")]
        public int PublishedYear { get; set; }

        [StringLength(3000, ErrorMessage = "max 3000 symbol")]
        public string? Description { get; set; }

        public DateTime CreatedAt { get; set; } = DateTime.UtcNow;

        public DateTime? UpdatedAt { get; set; }


        public bool IsRead { get; set; } = false;
    }
}
