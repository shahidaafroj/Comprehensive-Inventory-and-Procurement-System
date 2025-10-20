using FinalProject_R62_GA.DAL.Interfaces;
using FinalProject_R62_GA.Data;
using FinalProject_R62_GA.Models;
using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;

namespace FinalProject_R62_GA.Controllers
{
    [Route("api/[controller]")]
    [ApiController]
    public class PurchaseRequisitionController : ControllerBase
    {
        private readonly IPurchaseRequisitionRepository _repository;
        private readonly IGenericRepository<RequisitionItem> _requisitionItemRepo;
        private readonly ApplicationDbContext _context;

        public PurchaseRequisitionController(
            IPurchaseRequisitionRepository repository,
            IGenericRepository<RequisitionItem> requisitionItemRepo, 
            ApplicationDbContext context)
        {
            _repository = repository;
            _requisitionItemRepo = requisitionItemRepo;
            _context = context;
        }

        // GET: api/PurchaseRequisition
        [HttpGet]
        public async Task<IActionResult> GetAll()
        {
            var data = await _repository.GetAllAsync();
            return Ok(data);
        }

        // GET: api/PurchaseRequisition/5
        [HttpGet("get/{id}", Name = "GetPurchaseRequisition")]
        public async Task<IActionResult> Get(int id)
        {
            var item = await _repository.GetByIdAsync(id);
            if (item == null) return NotFound();
            return Ok(item);
        }

        // POST: api/PurchaseRequisition
        [HttpPost]
        public async Task<IActionResult> Create([FromBody] PurchaseRequisition model)
        {
            try
            {
                if (!ModelState.IsValid)
                {
                    // Return detailed validation errors
                    return BadRequest(new
                    {
                        Message = "Validation failed",
                        Errors = ModelState.Values
                            .SelectMany(v => v.Errors)
                            .Select(e => e.ErrorMessage)
                    });
                }

                // Generate PR number
                model.PurchaseRequisitionNumber = await GeneratePurchaseRequisitionNumberAsync();
                model.Date = DateTime.UtcNow;

                // Validate items
                if (model.PurchaseRequisitionItems == null || !model.PurchaseRequisitionItems.Any())
                {
                    return BadRequest("At least one item is required");
                }

                // Process items
                foreach (var item in model.PurchaseRequisitionItems)
                {
                    var requisitionItem = await _requisitionItemRepo.GetByIdAsync(item.RequisitionItemId);
                    if (requisitionItem == null)
                    {
                        return NotFound($"Requisition item {item.RequisitionItemId} not found");
                    }

                    // Auto-set these values from the requisition item
                    item.ItemId = requisitionItem.ItemId;
                    item.UnitId = requisitionItem.UnitId;



                    requisitionItem.IsFullyIssued = true;                    
                }
                await _requisitionItemRepo.SaveAsync();

                await _repository.AddAsync(model);
                await _repository.SaveAsync();

                return CreatedAtRoute("GetPurchaseRequisition",
                    new { id = model.PurchaseRequisitionId },
                    new
                    {
                        id = model.PurchaseRequisitionId,
                        number = model.PurchaseRequisitionNumber,
                        message = "Purchase requisition created successfully"
                    });
            }
            catch (Exception ex)
            {
                // Log the full error
                Console.WriteLine($"Error: {ex}");
                return StatusCode(500, new
                {
                    Message = "Internal server error",
                    Detail = ex.Message
                });
            }
        }

        // GET: api/PurchaseRequisition/available-requisition-items
        [HttpGet("available-requisition-items")]
        public async Task<IActionResult> GetAvailableRequisitionItems()
        {         
            var items = await _repository.GetPendingAndPartiallyIssuedItemsAsync();
            return Ok(items);        
        }

        private async Task<string> GeneratePurchaseRequisitionNumberAsync()
        {
            var today = DateTime.Today;
            var datePart = today.ToString("yyyyMMdd");

            // Get the max PR number for today
            var lastPRNumber = await _context.PurchaseRequisitions
                .Where(pr => pr.Date.Date == today)
                .OrderByDescending(pr => pr.PurchaseRequisitionNumber)
                .Select(pr => pr.PurchaseRequisitionNumber)
                .FirstOrDefaultAsync();

            int nextSerial = 1;
            if (!string.IsNullOrEmpty(lastPRNumber))
            {
                var lastNumberParts = lastPRNumber.Split('-');
                if (lastNumberParts.Length == 3 && int.TryParse(lastNumberParts[2], out int lastSerial))
                {
                    nextSerial = lastSerial + 1;
                }
            }

            return $"PR-{datePart}-{nextSerial.ToString("D4")}"; // D4 ensures 4-digit with leading zeros
        }

        // PUT: api/PurchaseRequisition/5
        [HttpPut("{id}")]
        public async Task<IActionResult> Update(int id, [FromBody] PurchaseRequisition model)
        {
            if (id != model.PurchaseRequisitionId)
                return BadRequest("ID mismatch.");

            if (!ModelState.IsValid)
                return BadRequest(ModelState);

            // পুরোনো রেকর্ড + আইটেমসমূহ সহ লোড
            var existing = await _context.PurchaseRequisitions
                        .Include(pr => pr.PurchaseRequisitionItems)
                        .FirstOrDefaultAsync(pr => pr.PurchaseRequisitionId == id);

            if (existing is null) return NotFound();

            /* ---------- হেডার আপডেট ---------- */
            existing.Remarks = model.Remarks;
            existing.Date = model.Date;               // চাইলে Date.UtcNow দিন
                                                      // PR নম্বর সাধারণত অপরিবর্তনীয়; চাইলে আলাদা নীতি ব্যবহার করুন।

            /* ---------- আইটেম আপডেট ---------- */
            // 1) পুরোনো আইটেমগুলোকে ডিকশনারি বানাই
            var currentItems = existing.PurchaseRequisitionItems
                              .ToDictionary(i => i.PurchaseRequisitionItemId);

            // 2) রিকোয়েস্ট‑এর প্রতিটি আইটেম প্রসেস করি
            foreach (var dto in model.PurchaseRequisitionItems ?? Enumerable.Empty<PurchaseRequisitionItem>())
            {
                // নতুন আইটেম (Id == 0) ‑‑> যোগ
                if (dto.PurchaseRequisitionItemId == 0)
                {
                    // রিলেটেড RequisitionItem খুঁজি
                    var reqItem = await _requisitionItemRepo.GetByIdAsync(dto.RequisitionItemId);
                    if (reqItem is null)
                        return NotFound($"RequisitionItem {dto.RequisitionItemId} not found");

                    var newEntity = new PurchaseRequisitionItem
                    {
                        ItemId = reqItem.ItemId,
                        UnitId = reqItem.UnitId,
                        Quantity = dto.Quantity,
                        Remarks = dto.Remarks,
                        RequisitionItemId = dto.RequisitionItemId
                    };
                    existing.PurchaseRequisitionItems.Add(newEntity);

                    reqItem.IsFullyIssued = true;
                }
                // বিদ্যমান আইটেম ‑‑> আপডেট
                else if (currentItems.TryGetValue(dto.PurchaseRequisitionItemId, out var oldEntity))
                {
                    oldEntity.Quantity = dto.Quantity;
                    oldEntity.Remarks = dto.Remarks;
                    currentItems.Remove(dto.PurchaseRequisitionItemId);   // “অপরিবর্তিত বা আপডেটেড” থেকে বাদ দিই
                }
                else
                {
                    return BadRequest($"Item id {dto.PurchaseRequisitionItemId} is not part of this PR");
                }
            }

            // 3) currentItems variable‑এ এখনও যা রইল, সেগুলো রিকোয়েস্টে নেই = মুছে ফেলব
            foreach (var orphan in currentItems.Values)
            {
                _context.PurchaseRequisitionItems.Remove(orphan);

                // সংশ্লিষ্ট RequisitionItem‑এর IsFullyIssued ফের false করতে চাইলে এখানে করুন
                var reqItem = await _requisitionItemRepo.GetByIdAsync(orphan.RequisitionItemId);
                if (reqItem is not null) reqItem.IsFullyIssued = false;
            }

            /* ---------- সেভ ---------- */
            await _context.SaveChangesAsync();
            return NoContent();          // 204; চাইলে OK(...) রিটার্ন করুন
        }

        [HttpGet("items-by-requisition/{requisitionId:int}")]
        public async Task<IActionResult> GetItemsByRequisition(int requisitionId)
        {
            var items = await _context.RequisitionItems
                .Include(ri => ri.Item)
                .Include(ri => ri.Unit)
                .Include(ri => ri.Requisition)
                .Where(ri => ri.RequisitionId == requisitionId && !ri.IsFullyIssued)
                .ToListAsync();

            return Ok(items);
        }

        // GET api/PurchaseRequisition/{prId}/items
        [HttpGet("{prId:int}/items")]
        public async Task<IActionResult> GetPrItems(int prId)
        {
            // যেসব PR-item ইতিমধ্যে কোনো PO-তে যুক্ত হয়েছে সেগুলো বাদ
            var usedIds = await _context.PurchaseOrderItems
                        .Where(po => po.PurchaseRequisitionItemId != null)
                        .Select(po => po.PurchaseRequisitionItemId!.Value)
                        .ToListAsync();

            var list = await _context.PurchaseRequisitionItems
                        .Include(i => i.Item)
                        .Include(i => i.Unit)
                        .Where(i => i.PurchaseRequisitionId == prId
                                 && !usedIds.Contains(i.PurchaseRequisitionItemId))
                        .ToListAsync();

            return Ok(list);
        }
    }
}


//POST
//{
//    "requisitionId": 1,
//  "remarks": "Urgent purchase needed for new employees",
//  "purchaseRequisitionItems": [
//    {
//        "requisitionItemId": 1,
//      "quantity": 5,
//      "remarks": "For HR department"
//    },
//    {
//        "requisitionItemId": 2,
//      "quantity": 3,
//      "remarks": "For managers"
//    }
//  ]
//}

//PUT
//{
//    "purchaseRequisitionId":2,
//    "requisitionId": 1,
//  "remarks": "Urgent purchase needed for new employees",
//  "purchaseRequisitionItems": [
//    {
//        "requisitionItemId": 1,
//      "quantity": 10,
//      "remarks": "For HR department"
//    },
//    {
//        "requisitionItemId": 2,
//      "quantity": 5,
//      "remarks": "For managers"
//    }
//  ]
//}
