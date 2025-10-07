namespace CalorieTrackerApp.Services
{
    public enum Goal { LoseWeight, MaintainWeight, GainWeight }

    public class CalorieCalculatorService
    {
        public int CalculateDailyNorm(int weight, int height, int age, bool isMale, Goal goal)
        {
            double bmr;
            if (isMale)
            {
                bmr = (10 * weight) + (6.25 * height) - (5 * age) + 5;
            }
            else
            {
                bmr = (10 * weight) + (6.25 * height) - (5 * age) - 161;
            }
            double tdee = bmr * 1.375; 

            int adjustment = 0;
            switch (goal)
            {
                case Goal.LoseWeight:
                    adjustment = -500; 
                    break;
                case Goal.GainWeight:
                    adjustment = 300;  
                    break;
                case Goal.MaintainWeight:
                    adjustment = 0;   
                    break;
            }

            int result = (int)Math.Round(tdee + adjustment);

            return Math.Max(1200, result);
        }
    }
}