using FinalProject_R62_GA.DAL.Interfaces;
using FinalProject_R62_GA.Data;
using FinalProject_R62_GA.Models;
using Microsoft.EntityFrameworkCore;

namespace FinalProject_R62_GA.DAL.Repositories
{
    public class PurchaseRequisitionRepository : GenericRepository<PurchaseRequisition>, IPurchaseRequisitionRepository
    {
        private readonly ApplicationDbContext _context;

        public PurchaseRequisitionRepository(ApplicationDbContext context) : base(context)
        {
            _context = context;
        }

        public async Task<string> GenerateRequisitionNumberAsync()
        {
            var datePart = DateTime.Now.ToString("yyyyMMdd");
            var count = await _context.PurchaseRequisitions.CountAsync(r => r.Date.Date == DateTime.Today) + 1;
            return $"PR-{datePart}-{count:D4}";
        }

        public async Task<IEnumerable<RequisitionItem>> GetAvailableRequisitionItemsAsync()
        {
            return await _context.RequisitionItems
                .Include(ri => ri.Item)
                .Include(ri => ri.Unit)
                .Include(ri => ri.Requisition)
                .Where(ri => !ri.IsFullyIssued && ri.Requisition.Status == "ForwardedToPurchase")
                .ToListAsync();
        }

        public async Task<IEnumerable<RequisitionItem>> GetPendingAndPartiallyIssuedItemsAsync()
        {
            return await _context.RequisitionItems
                .Include(ri => ri.Item)
                .Include(ri => ri.Unit)
                .Include(ri => ri.Requisition)
                .Where(ri => ri.Requisition.Status == "Pending" ||
                             ri.Requisition.Status == "Partially Issued")
                .ToListAsync();
        }
    }
}
