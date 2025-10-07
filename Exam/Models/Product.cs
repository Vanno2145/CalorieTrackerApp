using System.ComponentModel.DataAnnotations;

namespace CalorieTrackerApp.Models
{
    public class Product
    {
        public int Id { get; set; }

        [Required(ErrorMessage = "Поле 'Название' обязательно.")]
        [StringLength(100)]
        public string Name { get; set; }

        [Required(ErrorMessage = "Поле 'Калории' обязательно.")]
        [Range(0, 5000, ErrorMessage = "Калории должны быть в диапазоне от 0 до 5000.")]
        [Display(Name = "Калории на 100 г")]
        public int CaloriesPer100g { get; set; } 

        [Display(Name = "Белки на 100 г")]
        public decimal ProteinPer100g { get; set; }
    }
}