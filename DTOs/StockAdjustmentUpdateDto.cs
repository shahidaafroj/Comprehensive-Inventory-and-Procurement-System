using FinalProject_R62_GA.Models;

namespace FinalProject_R62_GA.DTOs
{
    public record StockAdjustmentUpdateDto(
        decimal AdjustedQuantity,
        string AdjustmentReason,
        string AdjustmentType,
        ApprovalStatus ApprovalStatus);
}
