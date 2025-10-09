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

        [HttpPost]
        [ValidateAntiForgeryToken]
        public IActionResult Index(CalorieCalculationViewModel model) 
        {
            if (ModelState.IsValid)
            {
                int dailyNorm = _calculatorService.CalculateDailyNorm(
                    model.Weight,
                    model.Height,
                    model.Age,
                    model.IsMale,
                    model.Goal
                );

                ViewData["DailyNorm"] = dailyNorm;
                ViewData["Goal"] = model.Goal.ToString();
            }

            return View(model);
        }
    }
}