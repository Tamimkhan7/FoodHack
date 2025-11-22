namespace FoodHackBD.Models
{
    public class SDGImpactScoreViewModel
    {
        public decimal WasteScore { get; set; }
        public decimal HealthyScore { get; set; }
        public decimal NutrientScore { get; set; }
        public decimal FinalScore => WasteScore + HealthyScore + NutrientScore;

        public decimal PreviousWaste { get; set; }
        public decimal CurrentWaste { get; set; }
        public int TotalHealthyItems { get; set; }
        public int TotalLoggedItems { get; set; }
    }

}
