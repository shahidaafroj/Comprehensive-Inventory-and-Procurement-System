using FinalProject_R62_GA.Data;
using FinalProject_R62_GA.Models;
using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;

namespace FinalProject_R62_GA.Controllers
{
    [Route("api/[controller]")]
    [ApiController]
    public class GRNController : ControllerBase
    {
        private readonly ApplicationDbContext _context;

        public GRNController(ApplicationDbContext context)
        {
            _context = context;
        }

        // GET: api/GRNApi
        [HttpGet]
        public async Task<IActionResult> GetGRNs()
        {
            var grns = await _context.GRNs
                .Include(g => g.Supplier)
                .Include(g => g.PurchaseOrder)
                .Include(g => g.Warehouse)
                .OrderByDescending(g => g.ReceivedDate)
                .ToListAsync();

            return Ok(grns);
        }

        // GET: api/GRNApi/{id}
        [HttpGet("{id}")]
        public async Task<IActionResult> GetGRN(int id)
        {
            var grn = await _context.GRNs
                .Include(g => g.Supplier)
                .Include(g => g.PurchaseOrder).ThenInclude(po => po.Warehouse)
                .Include(g => g.GRNItems).ThenInclude(i => i.Item)
                .FirstOrDefaultAsync(g => g.GRNId == id);

            if (grn == null) return NotFound();

            return Ok(grn);
        }

        // POST: api/GRNApi
        [HttpPost]
        public async Task<IActionResult> CreateGRN([FromBody] GRNViewModel model)
        {
            if (model.GRNItems == null || !model.GRNItems.Any())
                return BadRequest("At least one item must be included.");

            if (model.PurchaseOrderId > 0)
            {
                var po = await _context.PurchaseOrders
                    .FirstOrDefaultAsync(p => p.PurchaseOrderId == model.PurchaseOrderId);

                if (po != null)
                {
                    var count = await _context.GRNs
                        .CountAsync(g => g.GRNNumber.StartsWith($"GRN-{po.PONo}/"));
                    var serial = (count + 1).ToString("D2");
                    model.GRNNumber = $"GRN-{po.PONo}/{serial}";
                }
            }

            var grn = new GRN
            {
                GRNNumber = model.GRNNumber,
                SupplierId = model.SupplierId,
                PurchaseOrderId = model.PurchaseOrderId,
                WarehouseId = model.WarehouseId,
                ReceivedDate = model.ReceivedDate,
                InvoiceDate = model.InvoiceDate ?? DateTime.Now,
                InvoiceNo = model.InvoiceNo,
                ReceivedBy = model.ReceivedBy,
                GRNItems = new List<GRNItem>()
            };

            foreach (var item in model.GRNItems)
            {
                var itemEntity = await _context.Items.FirstOrDefaultAsync(i => i.ItemId == item.ItemId);
                if (itemEntity == null) continue;

                var totalReceived = await _context.GRNs
                    .Where(g => g.PurchaseOrderId == model.PurchaseOrderId)
                    .SelectMany(g => g.GRNItems)
                    .Where(i => i.ItemId == item.ItemId)
                    .SumAsync(i => (decimal?)i.QuantityReceived) ?? 0;

                var remainingQty = item.Quantity - totalReceived - item.QuantityReceived;
                if (remainingQty < 0) remainingQty = 0;

                grn.GRNItems.Add(new GRNItem
                {
                    ItemId = item.ItemId,
                    ItemName = item.ItemName,
                    Quantity = item.Quantity,
                    QuantityReceived = item.QuantityReceived,
                    RemainingQuantity = remainingQty,
                    NameOfUnit = item.NameOfUnit,
                    LocationComponentId = item.LocationComponentId,
                    Inspection = (bool)item.Inspection
                });

                var location = await _context.LocationComponents
                    .FirstOrDefaultAsync(l => l.LocationComponentId == item.LocationComponentId);

                var warehouseId = location?.WarehouseId ?? model.WarehouseId;

                var stock = await _context.Stocks.FirstOrDefaultAsync(s =>
                    s.ItemId == item.ItemId && s.LocationComponentId == item.LocationComponentId);

                if (stock != null)
                {
                    stock.Quantity += item.QuantityReceived;
                    stock.UnitId = itemEntity.UnitId;
                    stock.WarehouseId = warehouseId;
                    _context.Stocks.Update(stock);
                }
                else
                {
                    _context.Stocks.Add(new Stock
                    {
                        ItemId = item.ItemId,
                        Quantity = item.QuantityReceived,
                        UnitId = itemEntity.UnitId,
                        WarehouseId = warehouseId,
                        LocationComponentId = item.LocationComponentId
                    });
                }
            }

            _context.GRNs.Add(grn);
            await _context.SaveChangesAsync();

            return CreatedAtAction(nameof(GetGRN), new { id = grn.GRNId }, grn);
        }

        // PUT: api/GRN/{id}
        [HttpPut("{id}")]
        public async Task<IActionResult> UpdateGRN(int id, [FromBody] GRNViewModel model)
        {
            if (id != model.GRNId)
                return BadRequest("ID mismatch");

            var existingGrn = await _context.GRNs
                .Include(g => g.GRNItems)
                .FirstOrDefaultAsync(g => g.GRNId == id);

            if (existingGrn == null)
                return NotFound();

            // Rollback existing stock quantities
            foreach (var oldItem in existingGrn.GRNItems)
            {
                var stock = await _context.Stocks
                    .FirstOrDefaultAsync(s => s.ItemId == oldItem.ItemId
                        && s.LocationComponentId == oldItem.LocationComponentId);
                if (stock != null)
                {
                    stock.Quantity -= oldItem.QuantityReceived;
                }
            }

            // Remove old GRN items
            _context.GRNItems.RemoveRange(existingGrn.GRNItems);

            // Update header fields
            existingGrn.SupplierId = model.SupplierId;
            existingGrn.PurchaseOrderId = model.PurchaseOrderId;
            existingGrn.WarehouseId = model.WarehouseId;
            existingGrn.ReceivedDate = model.ReceivedDate;
            existingGrn.InvoiceDate = model.InvoiceDate;
            existingGrn.InvoiceNo = model.InvoiceNo;
            existingGrn.ReceivedBy = model.ReceivedBy;

            // Add/update new GRNItems and adjust stocks
            var newItems = new List<GRNItem>();
            foreach (var item in model.GRNItems)
            {
                var totalReceived = await _context.GRNs
                    .Where(g => g.PurchaseOrderId == model.PurchaseOrderId && g.GRNId != id)
                    .SelectMany(g => g.GRNItems)
                    .Where(i => i.ItemId == item.ItemId)
                    .SumAsync(i => (decimal?)i.QuantityReceived) ?? 0;

                var remainingQty = item.Quantity - totalReceived - item.QuantityReceived;
                if (remainingQty < 0) remainingQty = 0;

                var grnItem = new GRNItem
                {
                    ItemId = item.ItemId,
                    ItemName = item.ItemName,
                    Quantity = item.Quantity,
                    QuantityReceived = item.QuantityReceived,
                    RemainingQuantity = remainingQty,
                    NameOfUnit = item.NameOfUnit,
                    LocationComponentId = item.LocationComponentId,
                    Inspection = (bool)item.Inspection
                };
                newItems.Add(grnItem);

                // Stock adjustment
                var stock = await _context.Stocks.FirstOrDefaultAsync(s =>
                    s.ItemId == item.ItemId && s.LocationComponentId == item.LocationComponentId);

                var location = await _context.LocationComponents
                    .FirstOrDefaultAsync(l => l.LocationComponentId == item.LocationComponentId);

                var warehouseId = location?.WarehouseId ?? model.WarehouseId;

                if (stock != null)
                {
                    stock.Quantity += item.QuantityReceived;
                    stock.WarehouseId = warehouseId;
                }
                else
                {
                    _context.Stocks.Add(new Stock
                    {
                        ItemId = item.ItemId,
                        Quantity = item.QuantityReceived,
                        UnitId = item.UnitId,
                        WarehouseId = warehouseId,
                        LocationComponentId = item.LocationComponentId
                    });
                }
            }

            // Replace items in DB
            existingGrn.GRNItems = newItems;
            _context.GRNs.Update(existingGrn);
            await _context.SaveChangesAsync();

            return NoContent(); // 204
        }


        // DELETE: api/GRNApi/{id}
        [HttpDelete("{id}")]
        public async Task<IActionResult> DeleteGRN(int id)
        {
            var grn = await _context.GRNs
                .Include(g => g.GRNItems)
                .FirstOrDefaultAsync(g => g.GRNId == id);

            if (grn == null) return NotFound();

            _context.GRNItems.RemoveRange(grn.GRNItems);
            _context.GRNs.Remove(grn);
            await _context.SaveChangesAsync();

            return NoContent();
        }

        // GET: api/GRNApi/GetPurchaseOrdersBySupplier/5
        [HttpGet("GetPurchaseOrdersBySupplier/{supplierId}")]
        public IActionResult GetPurchaseOrdersBySupplier(int supplierId)
        {
            var pos = _context.PurchaseOrders
                .Where(po => po.SupplierId == supplierId)
                .Select(po => new { po.PurchaseOrderId, po.PONo })
                .ToList();

            return Ok(pos);
        }

        // GET: api/GRNApi/GetPOItems/5
        [HttpGet("GetPOItems/{purchaseOrderId}")]
        public IActionResult GetPOItems(int purchaseOrderId)
        {
            var items = _context.PurchaseOrderItems
                .Include(poi => poi.Item)
                .Include(poi => poi.Unit)
                .Where(poi => poi.PurchaseOrderId == purchaseOrderId)
                .ToList()
                .Select(poi =>
                {
                    var totalReceived = _context.GRNs
                        .Where(g => g.PurchaseOrderId == purchaseOrderId)
                        .SelectMany(g => g.GRNItems)
                        .Where(i => i.ItemId == poi.ItemId)
                        .Sum(i => (decimal?)i.QuantityReceived) ?? 0;

                    var remainingQuantity = poi.Quantity - totalReceived;

                    return new
                    {
                        poi.ItemId,
                        ItemName = poi.Item.ItemName,
                        poi.Quantity,
                        UnitName = poi.Unit.NameOfUnit,
                        QuantityReceived = totalReceived,
                        RemainingQuantity = remainingQuantity
                    };
                })
                .Where(item => item.RemainingQuantity > 0)
                .ToList();

            return Ok(items);
        }

        // GET: api/GRNApi/GetWarehouseByPO/5
        [HttpGet("GetWarehouseByPO/{purchaseOrderId}")]
        public IActionResult GetWarehouseByPO(int purchaseOrderId)
        {
            var warehouse = _context.PurchaseOrders
                .Where(p => p.PurchaseOrderId == purchaseOrderId)
                .Select(p => new {
                    p.WarehouseId,
                    WarehouseName = p.Warehouse.Name
                })
                .FirstOrDefault();

            return Ok(warehouse);
        }

        // GET: api/GRNApi/GetLocationComponentsByWarehouse/5
        [HttpGet("GetLocationComponentsByWarehouse/{warehouseId}")]
        public IActionResult GetLocationComponentsByWarehouse(int warehouseId)
        {
            var locations = _context.LocationComponents
                .Where(l => l.WarehouseId == warehouseId)
                .Select(l => new {
                    l.LocationComponentId,
                    l.Location
                }).ToList();

            return Ok(locations);
        }

        // GET: api/GRNApi/GenerateGRNNumber/5
        [HttpGet("GenerateGRNNumber/{purchaseOrderId}")]
        public async Task<IActionResult> GenerateGRNNumber(int purchaseOrderId)
        {
            var po = await _context.PurchaseOrders.FirstOrDefaultAsync(p => p.PurchaseOrderId == purchaseOrderId);
            if (po == null)
                return NotFound();

            var count = await _context.GRNs
                .CountAsync(g => g.GRNNumber.StartsWith($"GRN-{po.PONo}/"));
            var serial = (count + 1).ToString("D2");
            var grnNumber = $"GRN-{po.PONo}/{serial}";

            return Ok(grnNumber);
        }
    }
}

//Post
//{

//    "supplierId": 1,
//  "purchaseOrderId": 2,
//  "warehouseId": 1,
//  "receivedDate": "2025-05-30T00:00:00",
//  "invoiceDate": "2025-05-30T00:00:00",
//  "invoiceNo": "INV-001",
//  "receivedBy": "John Doe",
//  "grnItems": [
//    {
//        "itemId": 1,
//      "itemName": "Samsung Laptops Small",
//      "quantity": 100,
//      "quantityReceived": 20,
//      "nameOfUnit": "Bag",
//      "locationComponentId": 1,
//      "inspection": true
//    },
//    {
//    "itemId": 2,
//     "itemName": "Apple Mobile Phone Medium",
//      "quantity": 50,
//      "quantityReceived": 10,
//      "nameOfUnit": "Ton",
//      "locationComponentId": 2,
//      "inspection": false
//    }
//  ]
//}


//PUT
//{
//    "grnId": 3,
//  "supplierId": 1,
//  "purchaseOrderId": 2,
//  "warehouseId": 1,
//  "receivedDate": "2025-05-30T00:00:00",
//  "invoiceDate": "2025-05-30T00:00:00",
//  "invoiceNo": "INV-001",
//  "receivedBy": "John Doe",
//  "grnItems": [
//    {
//        "itemId": 1,
//      "itemName": "Samsung Laptops Small",
//      "quantity": 110,
//      "quantityReceived": 20,
//      "nameOfUnit": "Bag",
//      "locationComponentId": 1,
//      "inspection": true
//    },
//    {
//        "itemId": 3,
//     "itemName": "Apple Mobile Phone Medium",
//      "quantity": 50,
//      "quantityReceived": 10,
//      "nameOfUnit": "Ton",
//      "locationComponentId": 2,
//      "inspection": false
//    }
//  ]
//}

