using FinalProject_R62_GA.DAL.Interfaces;
using FinalProject_R62_GA.Models;
using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;

namespace FinalProject_R62_GA.Controllers
{
    [Route("api/[controller]")]
    [ApiController]
    public class CurrencyController : ControllerBase
    {
        private readonly IGenericRepository<Currency> _currencyRepository;

        public CurrencyController(IGenericRepository<Currency> currencyRepository)
        {
            _currencyRepository = currencyRepository;
        }

        // GET: api/Currency
        [HttpGet]
        public async Task<ActionResult<IEnumerable<Currency>>> GetAll()
        {
            var currencies = await _currencyRepository.GetAllAsync();
            return Ok(currencies);
        }

        // GET: api/Currency/5
        [HttpGet("{id}")]
        public async Task<ActionResult<Currency>> Get(int id)
        {
            var currency = await _currencyRepository.GetByIdAsync(id);
            if (currency == null)
                return NotFound();

            return Ok(currency);
        }

        // POST: api/Currency
        [HttpPost("InsertCurrency")]
        public async Task<ActionResult> Post([FromBody] Currency currency)
        {
            if (!ModelState.IsValid)
                return BadRequest(ModelState);

            bool isDuplicate = await _currencyRepository.IsDuplicateAsync(
                c => c.NameOfCurrency == currency.NameOfCurrency);

            if (isDuplicate)
            {
                return Conflict("Currency with this name already exists.");
            }

            if (currency.IsBaseCurrency)
            {
                var existingBase = await _currencyRepository.GetBaseCurrencyAsync();
                if (existingBase != null && existingBase.CurrencyId != currency.CurrencyId)
                {
                    return BadRequest("There can only be one base currency");
                }
            }

            await _currencyRepository.AddAsync(currency);
            await _currencyRepository.SaveAsync();

            return CreatedAtAction(nameof(Get), new { id = currency.CurrencyId }, currency);
        }

        // PUT: api/Currency/5
        [HttpPut("UpdateCurrency/{id}")]
        public async Task<ActionResult> Put(int id, [FromBody] Currency currency)
        {
            if (id != currency.CurrencyId)
                return BadRequest("ID mismatch");

            if (!ModelState.IsValid)
                return BadRequest(ModelState);

            var existing = await _currencyRepository.GetByIdAsync(id);
            if (existing == null)
                return NotFound();

            // Only check for duplicates if the name is actually changing
            if (existing.NameOfCurrency != currency.NameOfCurrency)
            {
                bool isDuplicate = await _currencyRepository.IsDuplicateAsync(
                    c => c.NameOfCurrency == currency.NameOfCurrency,
                    id);

                if (isDuplicate)
                {
                    return Conflict("Another currency with this name already exists.");
                }
            }

            if (currency.IsBaseCurrency && !existing.IsBaseCurrency)
            {
                var existingBase = await _currencyRepository.GetBaseCurrencyAsync();
                if (existingBase != null)
                {
                    return BadRequest("There can only be one base currency");
                }
            }

            // Update properties
            existing.NameOfCurrency = currency.NameOfCurrency;
            existing.SymbolOfCurrency = currency.SymbolOfCurrency;
            existing.ExchangeRate = currency.ExchangeRate;
            existing.IsBaseCurrency = currency.IsBaseCurrency;
            existing.Description = currency.Description;
            existing.Remarks = currency.Remarks;

            try
            {
                _currencyRepository.Update(existing);
                await _currencyRepository.SaveAsync();
                return NoContent();
            }
            catch (DbUpdateConcurrencyException)
            {
                if (!await _currencyRepository.ExistsAsync(id))
                    return NotFound();
                throw;
            }
            //_currencyRepository.Update(currency);
            //await _currencyRepository.SaveAsync();

            //return NoContent();
        }

        // DELETE: api/Currency/5
        [HttpDelete("{id}")]
        public async Task<ActionResult> Delete(int id)
        {
            var currency = await _currencyRepository.GetByIdAsync(id);
            if (currency == null)
                return NotFound();

            _currencyRepository.Delete(currency);
            await _currencyRepository.SaveAsync();

            return NoContent();
        }
    }
}
