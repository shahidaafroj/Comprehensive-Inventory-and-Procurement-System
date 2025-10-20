using FinalProject_R62_GA.DAL.Interfaces;
using FinalProject_R62_GA.Data;
using FinalProject_R62_GA.Models;
using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using System.Text.RegularExpressions;

namespace FinalProject_R62_GA.Controllers
{
    [Route("api/[controller]")]
    [ApiController]
    public class PurchaseOrderController : ControllerBase
    {
        private readonly IGenericRepository<PurchaseOrder> _purchaseOrderRepo;
        private readonly IGenericRepository<PurchaseOrderItem> _purchaseOrderItemRepo;
        private readonly IGenericRepository<Supplier> _supplierRepo;
        private readonly IGenericRepository<Item> _itemRepo;
        private readonly IGenericRepository<Unit> _unitRepo;
        private readonly IGenericRepository<Warehouse> _warehouseRepo;
        private readonly IGenericRepository<Currency> _currencyRepo;
        private readonly IGenericRepository<PurchaseRequisitionItem> _purchaseRequisitionItemRepo;
        private readonly ApplicationDbContext _context;

        public PurchaseOrderController(
            IGenericRepository<PurchaseOrder> purchaseOrderRepo,
            IGenericRepository<PurchaseOrderItem> purchaseOrderItemRepo,
            IGenericRepository<Supplier> supplierRepo,
            IGenericRepository<Item> itemRepo,
            IGenericRepository<Unit> unitRepo,
            IGenericRepository<Warehouse> warehouseRepo,
            IGenericRepository<Currency> currencyRepo,
            IGenericRepository<PurchaseRequisitionItem> purchaseRequisitionItemRepo,
            ApplicationDbContext context)
        {
            _purchaseOrderRepo = purchaseOrderRepo;
            _purchaseOrderItemRepo = purchaseOrderItemRepo;
            _supplierRepo = supplierRepo;
            _itemRepo = itemRepo;
            _unitRepo = unitRepo;
            _warehouseRepo = warehouseRepo;
            _currencyRepo = currencyRepo;
            _purchaseRequisitionItemRepo = purchaseRequisitionItemRepo;
            _context = context;
        }

        // GET: api/PurchaseOrderApi
        [HttpGet]
        public async Task<IActionResult> GetAll()
        {
            var data = await _purchaseOrderRepo.GetAll()
                .Include(po => po.Supplier)
                .Include(po => po.PurchaseOrderItem)
                    .ThenInclude(i => i.Item)
                .Include(po => po.Warehouse)
                .Include(po => po.Currency)
                .Select(po => new {
                    po.PurchaseOrderId,
                    po.PONo,
                    po.POManualNumber,
                    po.OrderDate,
                    po.ExpectedDeliveryDate,
                    po.Remarks,
                    po.DeliveryPoint,
                    //po.TotalAmount,
                    Supplier = po.Supplier != null ? new
                    {
                        po.Supplier.SupplierId,
                        po.Supplier.SupplierName
                    } : null,
                    Warehouse = po.Warehouse != null ? new
                    {
                        po.Warehouse.WarehouseId,
                        po.Warehouse.Name
                    } : null,
                    Currency = po.Currency != null ? new
                    {
                        po.Currency.CurrencyId,
                        po.Currency.NameOfCurrency
                    } : null,
                    PurchaseOrderItem = po.PurchaseOrderItem.Select(poi => new {
                        poi.PurchaseOrderItemId,
                        poi.ItemId,
                        poi.Quantity,
                        poi.Price,
                        poi.UnitId,
                        poi.PurchaseRequisitionItemId,
                        Item = poi.Item != null ? new
                        {
                            poi.Item.ItemId,
                            poi.Item.ItemName
                        } : null,
                        Unit = poi.Unit != null ? new
                        {
                            poi.Unit.UnitId,
                            poi.Unit.NameOfUnit
                        } : null
                    })
                })
                .ToListAsync();

            return Ok(data);
        }

        // GET: api/PurchaseOrderApi/5
        [HttpGet("{id}")]
        public async Task<IActionResult> Get(int id)
        {
            var purchaseOrder = await _purchaseOrderRepo.GetAll()
                .Include(po => po.Supplier)
                .Include(po => po.PurchaseOrderItem).ThenInclude(i => i.Item)
                .Include(po => po.PurchaseOrderItem).ThenInclude(i => i.Unit)
                .Include(po => po.Warehouse)
                .Include(po => po.Currency)
                .FirstOrDefaultAsync(p => p.PurchaseOrderId == id);

            if (purchaseOrder == null)
                return NotFound();

            return Ok(purchaseOrder);
        }

        // GET api/PurchaseOrder/PurchaseRequisition/10/items
        [HttpGet("PurchaseRequisition/{prId:int}/items")]
        public async Task<IActionResult> GetItemsByPurchaseRequisition(int prId)
        {
            var alreadyOrderedIds = await _context.PurchaseOrderItems
                                  .Where(po => po.PurchaseRequisitionItemId != null)
                                  .Select(po => po.PurchaseRequisitionItemId!.Value)
                                  .ToListAsync();

            var list = await _context.PurchaseRequisitionItems
                        .Include(i => i.Item)
                        .Include(i => i.Unit)
                        .Where(i => i.PurchaseRequisitionId == prId &&
                                    !alreadyOrderedIds.Contains(i.PurchaseRequisitionItemId))
                        .ToListAsync();

            return Ok(list);
        }

        [HttpGet("PurchaseRequisitions")]
        public async Task<IActionResult> GetAllPurchaseRequisitions()
        {
            var prList = await _context.PurchaseRequisitions
                            .Select(pr => new {
                                pr.PurchaseRequisitionId,
                                pr.PurchaseRequisitionNumber
                            })
                            .ToListAsync();

            return Ok(prList);
        }

        // POST: api/PurchaseOrderApi
        [HttpPost]
        public async Task<IActionResult> Create([FromBody] PurchaseOrder purchaseOrder)
        {
            if (purchaseOrder == null || purchaseOrder.PurchaseOrderItem == null || !purchaseOrder.PurchaseOrderItem.Any())
                return BadRequest("Invalid purchase order data.");


            /* 2-A : ডুপ্লিকেট PO ব্লক */
            var alreadyOrderedIds = (await _context.PurchaseOrderItems
                                       .Where(po => po.PurchaseRequisitionItemId != null)
                                       .Select(po => po.PurchaseRequisitionItemId!.Value).ToListAsync()).ToHashSet();


            foreach (var row in purchaseOrder.PurchaseOrderItem)
            {
                if (row.PurchaseRequisitionItemId.HasValue)
                {
                    var prItem = await _context.PurchaseRequisitionItems
                                  .FirstOrDefaultAsync(i => i.PurchaseRequisitionItemId == row.PurchaseRequisitionItemId.Value);

                    if (prItem == null)
                        return BadRequest($"PR item {row.PurchaseRequisitionItemId} not found.");

                    if (alreadyOrderedIds.Contains(prItem.PurchaseRequisitionItemId))
                        return BadRequest($"PR item {prItem.PurchaseRequisitionItemId} already ordered.");

                    /* Auto-fill ItemId/UnitId from PR */
                    row.ItemId = prItem.ItemId;
                    row.UnitId = prItem.UnitId;

                    /* Quantity validation */
                    if (row.Quantity <= 0 || row.Quantity < prItem.Quantity)
                        return BadRequest($"PO quantity cannot be less than PR quantity for item {prItem.PurchaseRequisitionItemId}.");
                }
            }

            // Generate PO Number like PO-2025-01
            int year = DateTime.Now.Year;
            int count = _purchaseOrderRepo.GetAll().Count(p => p.PONo!.StartsWith($"PO-{year}-"));
            string serial = (count + 1).ToString("D2");
            purchaseOrder.PONo = $"PO-{year}-{serial}";

            // Default POManualNumber to PONo if empty
            if (string.IsNullOrWhiteSpace(purchaseOrder.POManualNumber))
                purchaseOrder.POManualNumber = purchaseOrder.PONo;

            // Sanitize remarks
            if (!string.IsNullOrWhiteSpace(purchaseOrder.Remarks))
            {
                string remarks = purchaseOrder.Remarks;
                remarks = Regex.Replace(remarks, @"<a[^>]*>(.*?)<\/a>", "", RegexOptions.IgnoreCase);
                remarks = Regex.Replace(remarks, @"(http[s]?://\S+|www\.\S+)", "", RegexOptions.IgnoreCase);
                remarks = Regex.Replace(remarks, "<.*?>", string.Empty);
                purchaseOrder.Remarks = remarks;
            }

            // ✅ Auto-fill DeliveryPoint from Warehouse
            if (purchaseOrder.WarehouseId != null)
            {
                var warehouse = await _warehouseRepo.GetByIdAsync(purchaseOrder.WarehouseId.Value);
                if (warehouse != null)
                {
                    purchaseOrder.DeliveryPoint = warehouse.Address;
                }
            }

            await _purchaseOrderRepo.AddAsync(purchaseOrder);
            await _purchaseOrderRepo.SaveAsync();

            return CreatedAtAction(nameof(Get), new { id = purchaseOrder.PurchaseOrderId }, purchaseOrder);
        }

        // PUT: api/PurchaseOrderApi
        [HttpPut("{id}")]
        public async Task<IActionResult> PutPurchaseOrder(int id, PurchaseOrder purchaseOrder)
        {
            if (id != purchaseOrder.PurchaseOrderId)
            {
                return BadRequest("PurchaseOrder ID mismatch.");
            }

            using var transaction = await _context.Database.BeginTransactionAsync();

            try
            {
                // Get existing order with items
                var existingOrder = await _context.PurchaseOrders
                    .Include(po => po.PurchaseOrderItem)
                    .FirstOrDefaultAsync(po => po.PurchaseOrderId == id);

                if (existingOrder == null)
                {
                    return NotFound();
                }

                // Update scalar properties
                _context.Entry(existingOrder).CurrentValues.SetValues(purchaseOrder);

                // Handle warehouse delivery point
                if (purchaseOrder.WarehouseId != null)
                {
                    var warehouse = await _warehouseRepo.GetByIdAsync(purchaseOrder.WarehouseId.Value);
                    existingOrder.DeliveryPoint = warehouse?.Address;
                }

                // Process items
                foreach (var item in purchaseOrder.PurchaseOrderItem)
                {
                    var existingItem = existingOrder.PurchaseOrderItem
                        .FirstOrDefault(i => i.PurchaseOrderItemId == item.PurchaseOrderItemId && i.PurchaseOrderItemId != 0);

                    if (existingItem != null)
                    {
                        // Update existing item
                        _context.Entry(existingItem).CurrentValues.SetValues(item);
                    }
                    else
                    {
                        // Add new item
                        item.PurchaseOrderId = id;
                        _context.PurchaseOrderItems.Add(item);
                    }
                }

                // Remove items not in the incoming list
                foreach (var existingItem in existingOrder.PurchaseOrderItem.ToList())
                {
                    if (!purchaseOrder.PurchaseOrderItem.Any(i => i.PurchaseOrderItemId == existingItem.PurchaseOrderItemId && i.PurchaseOrderItemId != 0))
                    {
                        _context.PurchaseOrderItems.Remove(existingItem);
                    }
                }

                await _context.SaveChangesAsync();
                await transaction.CommitAsync();

                return NoContent();
            }
            catch (DbUpdateException ex)
            {
                await transaction.RollbackAsync();
                return StatusCode(500, $"Database error: {ex.InnerException?.Message}");
            }
            catch (Exception ex)
            {
                await transaction.RollbackAsync();
                return StatusCode(500, $"An error occurred: {ex.Message}");
            }
        }

        // DELETE: api/PurchaseOrderApi/5
        [HttpDelete("{id}")]
        public async Task<IActionResult> Delete(int id)
        {
            var po = await _purchaseOrderRepo.GetByIdAsync(id);
            if (po == null)
                return NotFound();

            _purchaseOrderRepo.Delete(po);
            await _purchaseOrderRepo.SaveAsync();

            return NoContent();
        }
    }
}


//POST
//{
//  "supplierId": 1,
//  "orderDate": "2025-05-22",
//  "remarks": "Urgent order",
//  "expectedDeliveryDate": "2025-05-26",
//  "warehouseId": 1,
//  "currencyId": 1,
//  "purchaseRequisitionId": 13,
//  "purchaseOrderItem": [
//    {
//      "purchaseRequisitionItemId": 52,
//      "quantity": 100,
//      "price": 50
//    }
//  ]
//}



//PUT
//{
//  "purchaseOrderId": 4,
//  "PONo": "PO-2025-04",
//  "supplierId": 2,
//  "poManualNumber": "PO-Manual-002",
//  "orderDate": "2025-05-22",
//  "remarks": "Urgent order",
//  "expectedDeliveryDate": "2025-05-26",
//  "warehouseId": 2,
//  "currencyId": 1,
//  "purchaseRequisitionId": 3,
//  "purchaseOrderItem": [
//    {
//      "purchaseRequisitionItemId": 4,
//      "quantity": 110,
//      "price": 50
//    }
//  ]
//}



