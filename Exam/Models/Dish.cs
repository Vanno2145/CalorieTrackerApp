using System.ComponentModel.DataAnnotations;

namespace CalorieTrackerApp.Models
{
    public class Dish
    {
        public int Id { get; set; } 

        [Required]
        [StringLength(100)]
        public string Name { get; set; }

        [Required]
        [Range(0, 10000)]
        [Display(Name = "Общее количество калорий")]
        public int TotalCalories { get; set; }

        [Display(Name = "Описание / Ингредиенты")]
        public string Description { get; set; }
    }
}