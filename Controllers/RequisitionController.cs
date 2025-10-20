using FinalProject_R62_GA.Data;
using FinalProject_R62_GA.Models;
using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;

namespace FinalProject_R62_GA.Controllers
{
    [Route("api/[controller]")]
    [ApiController]
    public class RequisitionController : ControllerBase
    {
        private readonly ApplicationDbContext _context;

        public RequisitionController(ApplicationDbContext context)
        {
            _context = context;
        }

        [HttpGet("employees")]
        public async Task<IActionResult> GetEmployees()
        {
            var employees = await _context.Employees
                .Select(e => new { e.EmployeeId, e.EmployeeName })
                .ToListAsync();
            return Ok(employees);
        }

        [HttpGet("items")]
        public async Task<IActionResult> GetItems()
        {
            var items = await _context.Items
                .Include(i => i.Unit)
                .Select(i => new { i.ItemId, i.ItemName, i.Unit.UnitId, i.Unit.NameOfUnit })
                .ToListAsync();
            return Ok(items);
        }

        [HttpGet]
        public async Task<IActionResult> GetAllRequisitions()
        {
            var requisitions = await _context.Requisitions
                .Include(r => r.Employee)
                .OrderByDescending(r => r.RequisitionDate)
                .ToListAsync();

            return Ok(requisitions);
        }

        [HttpPost("create")]
        public async Task<IActionResult> CreateRequisition([FromBody] Requisition requisition)
        {
            if (requisition == null || requisition.RequisitionItems == null)
                return BadRequest("Invalid requisition data.");

            requisition.RequisitionNumber = GenerateRequisitionNumber();
            requisition.Status = "Pending";
            requisition.RequisitionDate = DateTime.Today;

            foreach (var item in requisition.RequisitionItems)
            {
                item.IsFullyIssued = item.QuantityRequested <= item.QuantityIssued;
            }

            _context.Requisitions.Add(requisition);
            await _context.SaveChangesAsync();

            return Ok(new { requisition.RequisitionId, requisition.RequisitionNumber });
        }

        [HttpGet("details/{id}")]
        public async Task<IActionResult> GetRequisitionDetails(int id)
        {
            var requisition = await _context.Requisitions
                .Include(r => r.Employee)
                .Include(r => r.RequisitionItems).ThenInclude(ri => ri.Item)
                .Include(r => r.RequisitionItems).ThenInclude(ri => ri.Unit)
                .FirstOrDefaultAsync(r => r.RequisitionId == id);

            if (requisition == null)
                return NotFound();

            return Ok(requisition);
        }

        [HttpPost("issue-items/{requisitionId}")]
        public async Task<IActionResult> IssueItems(int requisitionId)
        {
            var requisition = await _context.Requisitions
                .Include(r => r.RequisitionItems)
                .FirstOrDefaultAsync(r => r.RequisitionId == requisitionId);

            if (requisition == null)
                return NotFound("Requisition not found.");

            var existingPR = await _context.PurchaseRequisitions
                .FirstOrDefaultAsync(pr => pr.RequisitionId == requisitionId);

            if (existingPR != null)
                return Conflict("Purchase Requisition already exists for this requisition.");

            var issueItems = new List<RequisitionIssueItem>();
            bool needPurchase = false;
            string prNumber = "";
            PurchaseRequisition? purchaseRequisition = null;

            foreach (var item in requisition.RequisitionItems)
            {
                if (item.IsFullyIssued) continue;

                var remainingQty = item.QuantityRequested - item.QuantityIssued;
                if (remainingQty <= 0) continue;

                var stock = await _context.Stocks.FirstOrDefaultAsync(s => s.ItemId == item.ItemId);
                var availableStock = stock?.Quantity ?? 0;

                var issueQty = Math.Min(availableStock, remainingQty);

                if (issueQty > 0)
                {
                    item.QuantityIssued += issueQty;
                    item.IsFullyIssued = item.QuantityIssued >= item.QuantityRequested;

                    if (stock != null) stock.Quantity -= issueQty;

                    issueItems.Add(new RequisitionIssueItem
                    {
                        RequisitionItemId = item.RequisitionItemId,
                        ItemId = item.ItemId,
                        UnitId = item.UnitId,
                        QuantityIssued = issueQty
                    });
                }

                var stillRemaining = item.QuantityRequested - item.QuantityIssued;
                if (stillRemaining > 0)
                {
                    if (!needPurchase)
                    {
                        prNumber = await GeneratePurchaseRequisitionNumberAsync();
                        purchaseRequisition = new PurchaseRequisition
                        {
                            RequisitionId = requisition.RequisitionId,
                            Date = DateTime.Now,
                            PurchaseRequisitionNumber = prNumber
                        };
                        _context.PurchaseRequisitions.Add(purchaseRequisition);
                        await _context.SaveChangesAsync();
                        needPurchase = true;
                    }

                    _context.PurchaseRequisitionItems.Add(new PurchaseRequisitionItem
                    {
                        ItemId = item.ItemId,
                        Quantity = stillRemaining,
                        UnitId = item.UnitId,
                        RequisitionItemId = item.RequisitionItemId,
                        PurchaseRequisitionId = purchaseRequisition!.PurchaseRequisitionId
                    });
                }
            }

            if (issueItems.Any())
            {
                var issueNumber = await GenerateIssueNumberAsync();
                var requisitionIssue = new RequisitionIssue
                {
                    RequisitionId = requisitionId,
                    IssueNumber = issueNumber,
                    IssueDate = DateTime.Now
                };
                _context.RequisitionIssues.Add(requisitionIssue);
                await _context.SaveChangesAsync();

                foreach (var issueItem in issueItems)
                {
                    issueItem.RequisitionIssueId = requisitionIssue.RequisitionIssueId;
                    _context.RequisitionIssueItems.Add(issueItem);
                }
            }

            requisition.Status = GetUpdatedStatus(requisition.RequisitionItems);
            await _context.SaveChangesAsync();

            return Ok(new
            {
                Status = requisition.Status,
                CreatedPR = needPurchase ? prNumber : null
            });
        }

        [HttpGet("get-unit/{itemId}")]
        public async Task<IActionResult> GetUnitByItem(int itemId)
        {
            var unit = await _context.Items
                .Include(i => i.Unit)
                .Where(i => i.ItemId == itemId)
                .Select(i => new { i.Unit.UnitId, i.Unit.NameOfUnit })
                .FirstOrDefaultAsync();

            if (unit == null)
                return NotFound("Unit not found for the given item.");

            return Ok(unit);
        }

        // Helpers
        private string GenerateRequisitionNumber()
        {
            var datePart = DateTime.Now.ToString("yyyyMMdd");
            var count = _context.Requisitions.Count(r => r.RequisitionDate.Date == DateTime.Today) + 1;
            return $"REQ-{datePart}-{count.ToString("D4")}";
        }

        private async Task<string> GeneratePurchaseRequisitionNumberAsync()
        {
            var today = DateTime.Today;
            var datePart = today.ToString("yyyyMMdd");

            var lastPR = await _context.PurchaseRequisitions
                .Where(pr => pr.Date.Date == today)
                .OrderByDescending(pr => pr.PurchaseRequisitionId)
                .FirstOrDefaultAsync();

            int nextSerial = 1;
            if (lastPR?.PurchaseRequisitionNumber != null)
            {
                var parts = lastPR.PurchaseRequisitionNumber.Split('-');
                if (parts.Length == 3 && int.TryParse(parts[2], out int lastSerial))
                {
                    nextSerial = lastSerial + 1;
                }
            }

            return $"PR-{datePart}-{nextSerial.ToString("D4")}";
        }

        private async Task<string> GenerateIssueNumberAsync()
        {
            string datePart = DateTime.Today.ToString("yyyyMMdd");
            int count = _context.RequisitionIssues.Count(r => r.IssueDate.Date == DateTime.Today) + 1;
            return $"ISSUE-REQ-{datePart}-{count.ToString("D4")}";
        }

        private string GetUpdatedStatus(IEnumerable<RequisitionItem> items)
        {
            if (items.All(i => i.IsFullyIssued)) return "Fully Issued";
            if (items.Any(i => i.QuantityIssued > 0)) return "Partially Issued";
            return "Pending";
        }
    }
}


//Get In Postman
//http://localhost:29227/api/Requisition
//Post
//http://localhost:29227/api/Requisition/Create
//{
//    "employeeId": 1,
//  "requisitionItems": [
//    {
//        "itemId": 1,
//      "unitId": 1,
//      "quantityRequested": 10
//    },
//    {
//        "itemId": 2,
//      "unitId": 1,
//      "quantityRequested": 5
//    }
//  ]
//}
