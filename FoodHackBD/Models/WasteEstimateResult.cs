namespace FoodHackBD.Models
{
    public class WasteEstimateResult
    {
        public decimal WeeklyWasteMoney { get; set; }
        public decimal MonthlyWasteMoney { get; set; }
        public decimal CommunityAverage { get; set; }
        public string StatusMessage { get; set; }
    }

}
