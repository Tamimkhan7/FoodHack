namespace FoodHackBD.Models
{
    public class HighRiskItem
    {
        public string FoodItem { get; set; } = string.Empty;
        public int DaysToExpiry { get; set; }
    }
}
