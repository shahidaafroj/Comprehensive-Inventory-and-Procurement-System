using FinalProject_R62_GA.DAL.Interfaces;
using FinalProject_R62_GA.Models;
using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Mvc;

namespace FinalProject_R62_GA.Controllers
{
    [Route("api/[controller]")]
    [ApiController]
    public class WarehouseController : ControllerBase
    {
        private readonly IGenericRepository<Warehouse> _warehouseRepository;

        public WarehouseController(IGenericRepository<Warehouse> warehouseRepository)
        {
            _warehouseRepository = warehouseRepository;
        }

        // GET: api/Warehouse
        [HttpGet("GetWarehouses")]
        public async Task<ActionResult<IEnumerable<Warehouse>>> GetAll()
        {
            var warehouses = await _warehouseRepository.GetAllAsync();
            return Ok(warehouses);
        }

        // GET: api/Warehouse/5
        [HttpGet("GetWarehouseById/{id}")]
        public async Task<ActionResult<Warehouse>> Get(int id)
        {
            var warehouse = await _warehouseRepository.GetByIdAsync(id);
            if (warehouse == null)
                return NotFound();

            return Ok(warehouse);
        }

        // POST: api/Warehouse
        [HttpPost("InsertWarehouse")]
        public async Task<ActionResult> Post([FromBody] Warehouse warehouse)
        {
            if (!ModelState.IsValid)
                return BadRequest(ModelState);

            await _warehouseRepository.AddAsync(warehouse);
            await _warehouseRepository.SaveAsync();

            return CreatedAtAction(nameof(Get), new { id = warehouse.WarehouseId }, warehouse);
        }

        // PUT: api/Warehouse/5
        [HttpPut("UpdateWarehouse/{id}")]
        public async Task<ActionResult> Put(int id, [FromBody] Warehouse warehouse)
        {
            if (id != warehouse.WarehouseId)
                return BadRequest("ID mismatch.");

            if (!ModelState.IsValid)
                return BadRequest(ModelState);

            var existing = await _warehouseRepository.GetByIdAsync(id);
            if (existing == null)
                return NotFound();

            // Manually update the existing entity's properties
            existing.Name = warehouse.Name;
            existing.Address = warehouse.Address;

            // Do NOT attach the new warehouse object
            _warehouseRepository.Update(existing); // update the existing entity
            await _warehouseRepository.SaveAsync();

            return NoContent();
        }


        // DELETE: api/Warehouse/5
        [HttpDelete("DeleteWarehouse/{id}")]
        public async Task<ActionResult> Delete(int id)
        {
            var warehouse = await _warehouseRepository.GetByIdAsync(id);
            if (warehouse == null)
                return NotFound();

            _warehouseRepository.Delete(warehouse);
            await _warehouseRepository.SaveAsync();

            return NoContent();
        }
    }
}
