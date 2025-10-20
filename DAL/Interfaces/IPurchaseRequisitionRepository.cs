using FinalProject_R62_GA.Models;

namespace FinalProject_R62_GA.DAL.Interfaces
{
    public interface IPurchaseRequisitionRepository : IGenericRepository<PurchaseRequisition>
    {
        Task<string> GenerateRequisitionNumberAsync();
        Task<IEnumerable<RequisitionItem>> GetAvailableRequisitionItemsAsync();
        Task<IEnumerable<RequisitionItem>> GetPendingAndPartiallyIssuedItemsAsync();
    }
}
