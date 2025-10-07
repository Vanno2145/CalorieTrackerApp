using Microsoft.AspNetCore.Mvc;
using CalorieTrackerApp.Services;
using CalorieTrackerApp.ViewModels;
using System;

namespace CalorieTrackerApp.Controllers
{
    public class CalorieNormController : Controller
    {
        private readonly CalorieCalculatorService _calculatorService = new CalorieCalculatorService();

        public IActionResult Index()
        {
            return View(new CalorieCalculationViewModel());
        }

        // 2. POST: Обработка данных и расчет
        [HttpPost]
        [ValidateAntiForgeryToken]
        public IActionResult Index(CalorieCalculationViewModel model) // ⭐ Используем Index вместо Calculate
        {
            if (ModelState.IsValid)
            {
                // Вызываем сервис для расчета (предполагаем, что сервис CalorieCalculatorService работает)
                int dailyNorm = _calculatorService.CalculateDailyNorm(
                    model.Weight,
                    model.Height,
                    model.Age,
                    model.IsMale,
                    model.Goal
                );

                // Передаем результат в ViewData
                ViewData["DailyNorm"] = dailyNorm;
                ViewData["Goal"] = model.Goal.ToString();
            }

            // ⭐ Всегда возвращаем представление Index с текущей моделью (моделью вводится в View)
            return View(model);
        }
    }
}