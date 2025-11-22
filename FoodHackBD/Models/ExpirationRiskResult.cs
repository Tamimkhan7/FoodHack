public class ExpirationRiskResult
{
    public int InventoryId { get; set; }
    public string FoodItem { get; set; } = string.Empty;
    public string Category { get; set; } = string.Empty;
    public int Quantity { get; set; }
    public int DaysToExpiry { get; set; }
    public int Score { get; set; } // 0-100
    public string Level { get; set; } = "Low"; // Low / Medium / High
    public List<string> Reasons { get; set; } = new();
}
