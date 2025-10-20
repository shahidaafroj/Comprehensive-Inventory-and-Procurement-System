namespace FinalProject_R62_GA.DTOs
{
    public class StockAdjustmentCreateDto
    {
        public int StockId { get; set; }
        public decimal AdjustedQuantity { get; set; }
        public string AdjustmentReason { get; set; } = string.Empty;
        public string AdjustmentType { get; set; } = "Increase";  // or "Decrease"
        public string Requester { get; set; } = string.Empty;
    }
    public enum AdjustmentType
    {
        Increase,
        Decrease
    }
}
