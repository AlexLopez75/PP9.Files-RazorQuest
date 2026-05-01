using System.ComponentModel.DataAnnotations;

namespace VideoGameManager.Models 
{
    public class Game
    {
        public int Id { get; set; }

        [Required(ErrorMessage = "The title is required")]
        [StringLength(100)]
        public string Title { get; set; } = string.Empty;

        [Required(ErrorMessage = "The genre is required")]
        public string Genre { get; set; } = string.Empty;

        [Range(1970, 2030, ErrorMessage = "Invalid year")]
        public int Year { get; set; }

        [Range(0, 10, ErrorMessage = "The score must be between 0 and 10")]
        public double Score { get; set; }

        public string Description { get; set; } = string.Empty;
    }

}