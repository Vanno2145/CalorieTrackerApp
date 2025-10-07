using System.ComponentModel.DataAnnotations;
using CalorieTrackerApp.Services; 

namespace CalorieTrackerApp.ViewModels
{
    public class CalorieCalculationViewModel
    {
        [Required(ErrorMessage = "Введите вес.")]
        [Range(30, 300, ErrorMessage = "Вес должен быть от 30 до 300 кг.")]
        [Display(Name = "Вес (кг)")]
        public int Weight { get; set; }

        [Required(ErrorMessage = "Введите рост.")]
        [Range(100, 250, ErrorMessage = "Рост должен быть от 100 до 250 см.")]
        [Display(Name = "Рост (см)")]
        public int Height { get; set; }

        [Required(ErrorMessage = "Введите возраст.")]
        [Range(15, 100, ErrorMessage = "Возраст должен быть от 15 до 100 лет.")]
        [Display(Name = "Возраст (лет)")]
        public int Age { get; set; }

        [Display(Name = "Пол (Я мужчина)")]
        public bool IsMale { get; set; }

        [Required(ErrorMessage = "Выберите цель.")]
        [Display(Name = "Цель")]
        public Goal Goal { get; set; }
    }
}