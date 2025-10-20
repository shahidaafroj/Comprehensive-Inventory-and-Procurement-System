using FinalProject_R62_GA.DAL.Interfaces;
using FinalProject_R62_GA.Models;
using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Mvc;

namespace FinalProject_R62_GA.Controllers
{
    [Route("api/[controller]")]
    [ApiController]
    public class RequisitionIssueController : ControllerBase
    {
        private readonly IGenericRepository<RequisitionIssue> _requisitionIssueRepo;
        private readonly IGenericRepository<RequisitionItem> _requisitionItemRepo;
        private readonly IGenericRepository<Stock> _stockRepo;
        private readonly IGenericRepository<Requisition> _requisitionRepo;

        public RequisitionIssueController(
            IGenericRepository<RequisitionIssue> requisitionIssueRepo,
            IGenericRepository<RequisitionItem> requisitionItemRepo,
            IGenericRepository<Stock> stockRepo,
            IGenericRepository<Requisition> requisitionRepo)
        {
            _requisitionIssueRepo = requisitionIssueRepo;
            _requisitionItemRepo = requisitionItemRepo;
            _stockRepo = stockRepo;
            _requisitionRepo = requisitionRepo;
        }

        [HttpGet]
        public async Task<IActionResult> GetAll()
        {
            var issues = await _requisitionIssueRepo.FindAsync(r => true); // You can add Includes in a custom repo
            return Ok(issues);
        }

        [HttpGet("{id}")]
        public async Task<IActionResult> Get(int id)
        {
            var issue = await _requisitionIssueRepo.GetByIdAsync(id);
            if (issue == null) return NotFound();
            return Ok(issue);
        }

        [HttpPost]
        public async Task<IActionResult> Create([FromBody] RequisitionIssue issue)
        {
            if (!ModelState.IsValid)
                return BadRequest(ModelState);

            issue.IssueDate = DateTime.Now;
            issue.IssueNumber = await GenerateIssueNumber(issue.RequisitionId);
            await _requisitionIssueRepo.AddAsync(issue);

            foreach (var issueItem in issue.RequisitionIssueItems ?? new List<RequisitionIssueItem>())
            {
                var reqItem = await _requisitionItemRepo.GetByIdAsync(issueItem.RequisitionItemId);
                if (reqItem == null) continue;

                reqItem.QuantityIssued += issueItem.QuantityIssued;
                reqItem.IsFullyIssued = reqItem.QuantityIssued >= reqItem.QuantityRequested;
                _requisitionItemRepo.Update(reqItem);

                var stockList = await _stockRepo.FindAsync(s =>
                    s.ItemId == issueItem.ItemId &&
                    s.UnitId == issueItem.UnitId &&
                    s.WarehouseId == issueItem.WarehouseId &&
                    s.LocationComponentId == issueItem.LocationComponentId);

                var stock = stockList.FirstOrDefault();
                if (stock != null)
                {
                    stock.Quantity -= issueItem.QuantityIssued;
                    _stockRepo.Update(stock);
                }
            }

            var requisition = await _requisitionRepo.GetByIdAsync(issue.RequisitionId);
            if (requisition != null)
            {
                var requisitionItems = await _requisitionItemRepo.FindAsync(ri => ri.RequisitionId == requisition.RequisitionId);
                requisition.Status = GetUpdatedStatus(requisitionItems);
                _requisitionRepo.Update(requisition);
            }

            await _requisitionIssueRepo.SaveAsync();
            await _requisitionItemRepo.SaveAsync();
            await _stockRepo.SaveAsync();
            await _requisitionRepo.SaveAsync();

            return Ok(new { message = "Requisition issue created successfully.", issue.IssueNumber });
        }

        private async Task<string> GenerateIssueNumber(int requisitionId)
        {
            var datePart = DateTime.Now.ToString("yyyyMMdd");
            var all = await _requisitionIssueRepo.FindAsync(r =>
                r.RequisitionId == requisitionId && r.IssueDate.Date == DateTime.Today);
            var count = all.Count() + 1;
            return $"ISSUE-REQ-{datePart}-{count.ToString("D4")}";
        }

        private string GetUpdatedStatus(IEnumerable<RequisitionItem> items)
        {
            if (items.All(i => i.IsFullyIssued))
                return "FullyIssued";
            if (items.Any(i => i.QuantityIssued > 0))
                return "PartiallyIssued";
            return "Pending";
        }
    }
}





//{
//    "requisitionId": 1,
//  "requisitionIssueItems": [
//    {
//        "requisitionItemId": 1,
//      "itemId": 1,
//      "unitId": 5,
//      "quantityIssued": 3,
//      "warehouseId": 2,
//      "locationComponentId": 1
//    },
//    {
//        "requisitionItemId": 1,
//      "itemId": 2,
//      "unitId": 5,
//      "quantityIssued": 2,
//      "warehouseId": 2,
//      "locationComponentId": 1
//    }
//  ]
//}

