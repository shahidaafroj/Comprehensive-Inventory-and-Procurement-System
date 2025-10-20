using FinalProject_R62_GA.DAL.Interfaces;
using FinalProject_R62_GA.Data;
using FinalProject_R62_GA.Models;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using System.Text.RegularExpressions;

namespace FinalProject_R62_GA.Controllers
{
    [Route("api/[controller]")]
    [ApiController]
    public class LocationComponentController : ControllerBase
    {
        private readonly IGenericRepository<LocationComponent> _locationRepo;
        private readonly ApplicationDbContext _context;

        public LocationComponentController(IGenericRepository<LocationComponent> locationRepo, ApplicationDbContext context)
        {
            _locationRepo = locationRepo;
            _context = context;
        }

        // ✅ GET: api/LocationComponent
        [HttpGet("GetLocationComponents")]
        public async Task<IActionResult> GetAll()
        {
            var locations = await _context.LocationComponents
                .Include(l => l.Warehouse)
                .Include(l => l.Aisle)
                .Include(l => l.Zone)
                .Include(l => l.Rack)
                .Include(l => l.Shelf)
                .Include(l => l.Bin)
                .ToListAsync();

            return Ok(locations);
        }

        // ✅ GET: api/LocationComponent/5
        [HttpGet("GetLocationComponentById/{id}")]
        public async Task<IActionResult> GetById(int id)
        {
            var location = await _context.LocationComponents
                .Include(l => l.Warehouse)
                .Include(l => l.Aisle)
                .Include(l => l.Zone)
                .Include(l => l.Rack)
                .Include(l => l.Shelf)
                .Include(l => l.Bin)
                .FirstOrDefaultAsync(l => l.LocationComponentId == id);

            if (location == null)
                return NotFound();

            return Ok(location);
        }

        // ✅ POST: api/LocationComponent
        //[HttpPost("InsertLocationComponent")]
        //public async Task<IActionResult> Create([FromBody] LocationComponent model)
        //{
        //    if (!ModelState.IsValid)
        //        return BadRequest(ModelState);

        //    bool duplicate = await _context.LocationComponents.AnyAsync(l =>
        //        l.WarehouseId == model.WarehouseId &&
        //            l.AisleId == model.AisleId &&
        //            l.ZoneId == model.ZoneId &&
        //            l.RackId == model.RackId &&
        //            l.ShelfId == model.ShelfId &&
        //            l.BinId == model.BinId
        //    //(l.AisleId ?? 0) == (model.AisleId ?? 0) &&
        //    //(l.ZoneId ?? 0) == (model.ZoneId ?? 0) &&
        //    //(l.RackId ?? 0) == (model.RackId ?? 0) &&
        //    //(l.ShelfId ?? 0) == (model.ShelfId ?? 0) &&
        //    //(l.BinId ?? 0) == (model.BinId ?? 0)
        //    );

        //    if (duplicate)
        //        return Conflict("This location already exists.");

        //    // 🔧 Build location string from parts
        //    var parts = new List<string>
        //    {
        //        _context.Aisles.FirstOrDefault(a => a.AisleId == model.AisleId)?.AisleName is string a ? $"Aisle {a}" : null,
        //        _context.Zones.FirstOrDefault(z => z.ZoneId == model.ZoneId)?.ZoneName is string z ? $"Zone {z}" : null,
        //        _context.Racks.FirstOrDefault(r => r.RackId == model.RackId)?.RackName is string r ? $"Rack {r}" : null,
        //        _context.Shelves.FirstOrDefault(s => s.ShelfId == model.ShelfId)?.ShelfName is string s ? $"Shelf {s}" : null,
        //        _context.Bins.FirstOrDefault(b => b.BinId == model.BinId)?.BinName is string b ? $"Bin {b}" : null
        //    };

        //    model.Location = string.Join(" > ", parts.Where(p => !string.IsNullOrWhiteSpace(p)));

        //    //await _locationRepo.AddAsync(model);
        //    //await _locationRepo.SaveAsync();
        //    try
        //    {
        //        await _locationRepo.AddAsync(model);
        //        await _locationRepo.SaveAsync();
        //    }
        //    catch (DbUpdateException ex)
        //    {
        //        return Conflict(new
        //        {
        //            error = "DB_CONFLICT",
        //            detail = ex.InnerException?.Message ?? ex.Message
        //        });
        //    }

        //    return CreatedAtAction(nameof(GetById), new { id = model.LocationComponentId }, model);
        //}

        [HttpPost("InsertLocationComponent")]
        public async Task<IActionResult> Create([FromBody] LocationComponent model)
        {
            if (!ModelState.IsValid) return BadRequest(ModelState);

            model.Location = BuildLocation(model);      // 🆕 helper

            bool duplicate = await _context.LocationComponents
                                 .AnyAsync(l => l.Location == model.Location);
            if (duplicate) return Conflict("This location already exists.");

            try
            {
                await _locationRepo.AddAsync(model);
                await _locationRepo.SaveAsync();
            }
            catch (DbUpdateException ex)
            {
                return Conflict(new { error = "DB_CONFLICT", detail = ex.InnerException?.Message ?? ex.Message });
            }
            return CreatedAtAction(nameof(GetById), new { id = model.LocationComponentId }, model);
        }
        //Helper
        private string BuildLocation(LocationComponent m)
        {
            var parts = new List<string> {
                _context.Aisles .Find(m.AisleId )?.AisleName  is string a ? $"Aisle {a}" : null,
                _context.Zones  .Find(m.ZoneId  )?.ZoneName   is string z ? $"Zone {z}"  : null,
                _context.Racks  .Find(m.RackId  )?.RackName   is string r ? $"Rack {r}"  : null,
                _context.Shelves.Find(m.ShelfId )?.ShelfName  is string s ? $"Shelf {s}" : null,
                _context.Bins   .Find(m.BinId   )?.BinName    is string b ? $"Bin {b}"   : null
            };
            return string.Join(" > ", parts.Where(p => !string.IsNullOrWhiteSpace(p)));
        }


        // ✅ PUT: api/LocationComponent/5
        [HttpPut("UpdateLocationComponent/{id}")]
        public async Task<IActionResult> Update(int id, [FromBody] LocationComponent model)
        {
            if (id != model.LocationComponentId)
                return BadRequest("ID mismatch");

            var existing = await _locationRepo.GetByIdAsync(id);
            if (existing == null)
                return NotFound();
            
            //Duplicate Check
            bool duplicate = await _context.LocationComponents.AnyAsync(l =>
                l.LocationComponentId != id &&                     // ← নিজেরটা বাদ
                l.WarehouseId == model.WarehouseId &&
                l.AisleId == model.AisleId &&
                l.ZoneId == model.ZoneId &&
                l.RackId == model.RackId &&
                l.ShelfId == model.ShelfId &&
                l.BinId == model.BinId
            );
            if (duplicate)
                return Conflict("Another location with the same combination already exists.");

            //Updated Id field
            existing.WarehouseId = model.WarehouseId;
            existing.AisleId = model.AisleId;
            existing.ZoneId = model.ZoneId;
            existing.RackId = model.RackId;
            existing.ShelfId = model.ShelfId;
            existing.BinId = model.BinId;

            //New string line update
            // 🔧 Optional: Recalculate Location string if any component changed
            var parts = new List<string>
            {
                _context.Aisles.FirstOrDefault(a => a.AisleId == model.AisleId)?.AisleName is string a ? $"Aisle {a}" : null,
                _context.Zones.FirstOrDefault(z => z.ZoneId == model.ZoneId)?.ZoneName is string z ? $"Zone {z}" : null,
                _context.Racks.FirstOrDefault(r => r.RackId == model.RackId)?.RackName is string r ? $"Rack {r}" : null,
                _context.Shelves.FirstOrDefault(s => s.ShelfId == model.ShelfId)?.ShelfName is string s ? $"Shelf {s}" : null,
                _context.Bins.FirstOrDefault(b => b.BinId == model.BinId)?.BinName is string b ? $"Bin {b}" : null
            };

            existing.Location = string.Join(" > ", parts.Where(p => !string.IsNullOrWhiteSpace(p)));
           
            await _locationRepo.SaveAsync();
            return NoContent();
        }

        // ✅ DELETE: api/LocationComponent/5
        [HttpDelete("DeleteLocationComponent/{id}")]
        public async Task<IActionResult> Delete(int id)
        {
            var location = await _locationRepo.GetByIdAsync(id);
            if (location == null)
                return NotFound();

            _locationRepo.Delete(location);
            await _locationRepo.SaveAsync();

            return NoContent();
        }

        //// ✅ Check duplicate
        //// GET: api/LocationComponent/check-duplicate?location=Aisle A > Zone B
        //[HttpGet("check-duplicate")]
        //public IActionResult CheckDuplicateLocation(string location)
        //{
        //    if (string.IsNullOrWhiteSpace(location))
        //        return BadRequest("Location string missing.");

        //    string norm = Normalize(location);

        //    bool exists = _context.LocationComponents
        //        .Any(l => Normalize(l.Location) == norm);
        //    return Ok(!exists); // returns true if it's NOT a duplicate
        //}

        private static string Normalize(string input) =>
            Regex.Replace(input?.Trim().ToLowerInvariant() ?? "",
                  @"\s+", " ");

        // ✅ Dropdown endpoints
        [HttpGet("warehouses")]
        public IActionResult GetWarehouses()
        {
            var warehouses = _context.Warehouses
                .Select(w => new { value = w.WarehouseId, text = w.Name })
                .ToList();
            return Ok(warehouses);
        }

        [HttpGet("GetAisles/{warehouseId}")]
        public IActionResult GetAisles(int warehouseId)
        {
            var aisles = _context.Aisles
                .Where(a => a.WarehouseId == warehouseId)
                .Select(a => new { value = a.AisleId, text = a.AisleName })
                .ToList();
            return Ok(aisles);
        }

        [HttpGet("GetZones/{warehouseId}")]
        public IActionResult GetZones(int warehouseId)
        {
            var zones = _context.Zones
                .Where(z => z.WarehouseId == warehouseId)
                .Select(z => new { value = z.ZoneId, text = z.ZoneName })
                .ToList();
            return Ok(zones);
        }

        [HttpGet("GetRacks/{warehouseId}")]
        public IActionResult GetRacks(int warehouseId)
        {
            var racks = _context.Racks
                .Where(r => r.WarehouseId == warehouseId)
                .Select(r => new { value = r.RackId, text = r.RackName })
                .ToList();
            return Ok(racks);
        }

        [HttpGet("GetShelves/{warehouseId}")]
        public IActionResult GetShelves(int warehouseId)
        {
            var shelves = _context.Shelves
                .Where(s => s.WarehouseId == warehouseId)
                .Select(s => new { value = s.ShelfId, text = s.ShelfName })
                .ToList();
            return Ok(shelves);
        }

        [HttpGet("GetBins/{warehouseId}")]
        public IActionResult GetBins(int warehouseId)
        {
            var bins = _context.Bins
                .Where(b => b.WarehouseId == warehouseId)
                .Select(b => new { value = b.BinId, text = b.BinName })
                .ToList();
            return Ok(bins);
        }
    }
}

//Post
//{
//    "warehouseId": 3,
//  "aisleId":    3,
//  "zoneId": 3,
//  "shelfId": 3,
//  "rackId":     3,
//  "binId":      3
//}



//// GET: api/LocationComponent/zones-by-aisle/{aisleId}
//[HttpGet("zones-by-aisle/{aisleId}")]
//public IActionResult GetZonesByAisle(int aisleId)
//{
//    var zones = _context.Zones
//        .Where(z => z.AisleId == aisleId)
//        .Select(z => new { value = z.ZoneId, text = z.ZoneName })
//        .ToList();
//    return Ok(zones);
//}

//// GET: api/LocationComponent/racks-by-zone/{zoneId}
//[HttpGet("racks-by-zone/{zoneId}")]
//public IActionResult GetRacksByZone(int zoneId)
//{
//    var racks = _context.Racks
//        .Where(r => r.ZoneId == zoneId)
//        .Select(r => new { value = r.RackId, text = r.RackName })
//        .ToList();
//    return Ok(racks);
//}

//// GET: api/LocationComponent/shelves-by-rack/{rackId}
//[HttpGet("shelves-by-rack/{rackId}")]
//public IActionResult GetShelvesByRack(int rackId)
//{
//    var shelves = _context.Shelves
//        .Where(s => s.RackId == rackId)
//        .Select(s => new { value = s.ShelfId, text = s.ShelfName })
//        .ToList();
//    return Ok(shelves);
//}

//// GET: api/LocationComponent/bins-by-shelf/{shelfId}
//[HttpGet("bins-by-shelf/{shelfId}")]
//public IActionResult GetBinsByShelf(int shelfId)
//{
//    var bins = _context.Bins
//        .Where(b => b.ShelfId == shelfId)
//        .Select(b => new { value = b.BinId, text = b.BinName })
//        .ToList();
//    return Ok(bins);
//}
