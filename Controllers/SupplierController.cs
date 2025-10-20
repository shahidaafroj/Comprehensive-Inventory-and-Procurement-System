using FinalProject_R62_GA.DAL.Interfaces;
using FinalProject_R62_GA.DTOs;
using FinalProject_R62_GA.Models;
using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Mvc;
using NuGet.Protocol.Core.Types;

namespace FinalProject_R62_GA.Controllers
{
    [Route("api/[controller]")]
    [ApiController]
    public class SupplierController : ControllerBase
    {
        private readonly IGenericRepository<Supplier> _supplierRepository;

        public SupplierController(IGenericRepository<Supplier> supplierRepository)
        {
            _supplierRepository = supplierRepository;
        }

        // GET: api/Suppliers
        [HttpGet("GetSuppliers")]
        public async Task<ActionResult<IEnumerable<Supplier>>> GetSuppliers()
        {
            var suppliers = await _supplierRepository.GetAllAsync();
            return Ok(suppliers);
        }

        // GET: api/Suppliers/5
        [HttpGet("GetSupplierById/{id}")]
        public async Task<ActionResult<Supplier>> GetSupplier(int id)
        {
            var supplier = await _supplierRepository.GetByIdAsync(id);

            if (supplier == null)
                return NotFound();

            return Ok(supplier);
        }

        // POST: api/Suppliers
        [HttpPost("InsertSupplier")]
        public async Task<ActionResult<Supplier>> CreateSupplier(Supplier supplier)
        {
            await _supplierRepository.AddAsync(supplier);
            await _supplierRepository.SaveAsync();

            return CreatedAtAction(nameof(GetSupplier), new { id = supplier.SupplierId }, supplier);
        }

        // PUT: api/Suppliers/5
        [HttpPut("UpdateSupplier/{id}")]
        public async Task<IActionResult> UpdateSupplier(int id, Supplier supplier)
        {
            if (id != supplier.SupplierId)
                return BadRequest("Supplier ID mismatch");

            var existing = await _supplierRepository.GetByIdAsync(id);
            if (existing == null)
                return NotFound();
            
            existing.SupplierName = supplier.SupplierName;
            existing.ContactNo = supplier.ContactNo;
            existing.EmailAddress = supplier.EmailAddress;            

            _supplierRepository.Update(existing);
            await _supplierRepository.SaveAsync();

            return NoContent();
        }

        // DELETE: api/Suppliers/5
        [HttpDelete("DeleteSupplier/{id}")]
        public async Task<IActionResult> DeleteSupplier(int id)
        {
            var supplier = await _supplierRepository.GetByIdAsync(id);
            if (supplier == null)
                return NotFound();

            _supplierRepository.Delete(supplier);
            await _supplierRepository.SaveAsync();

            return NoContent();
        }

        [HttpGet("paged")]
        public async Task<IActionResult> GetPaged(int page = 1, int pageSize = 10)
        {
            var all = await _supplierRepository.GetAllAsync();
            var paged = all.Skip((page - 1) * pageSize).Take(pageSize);
            return Ok(paged);
        }
        [HttpGet("search")]
        public async Task<IActionResult> Search([FromQuery] string name)
        {
            var suppliers = await _supplierRepository.FindAsync(s => s.SupplierName!.Contains(name));
            return Ok(suppliers.Select(s => new SupplierDto
            {
                SupplierId = s.SupplierId,
                SupplierName = s.SupplierName,
                ContactNo = s.ContactNo,
                EmailAddress = s.EmailAddress
            }));
        }

    }
}
