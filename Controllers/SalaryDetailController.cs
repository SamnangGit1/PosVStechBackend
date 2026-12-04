using Eletronic_Api.Data;
using Eletronic_Api.Model;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;

namespace Eletronic_Api.Controllers
{
    [Route("api/[controller]")]
    [ApiController]
    public class SalaryDetailController : ControllerBase
    {
        private readonly APIContext _context;

        public SalaryDetailController(APIContext context)
        {
            _context = context;
        }

        // GET: api/SalaryDetail
        [HttpGet]
        public async Task<IActionResult> GetAll()
        {
            var details = await _context.SalaryDetails
                .Include(s => s.Employee)
                .OrderByDescending(s => s.CreatedDate)
                .ToListAsync();

            return Ok(details);
        }

        // GET: api/SalaryDetail/5
        [HttpGet("{id:int}")]
        public async Task<IActionResult> GetById(int id)
        {
            var detail = await _context.SalaryDetails
                .Include(s => s.Employee)
                .FirstOrDefaultAsync(s => s.SalaryDetailID == id);

            if (detail == null)
            {
                return NotFound(new { message = $"Salary detail with ID {id} not found." });
            }

            return Ok(detail);
        }

        // GET: api/SalaryDetail/employee/1
        [HttpGet("employee/{employeeId:int}")]
        public async Task<IActionResult> GetByEmployeeId(int employeeId)
        {
            var details = await _context.SalaryDetails
                .Include(s => s.Employee)
                .Where(s => s.EmployeeID == employeeId)
                .OrderByDescending(s => s.Year)
                .ThenByDescending(s => s.Month)
                .ToListAsync();

            return Ok(details);
        }

        // POST: api/SalaryDetail
        [HttpPost]
        public async Task<IActionResult> Create([FromBody] SalaryDetail dto)
        {
            if (dto == null)
            {
                return BadRequest(new { message = "Salary detail data is required." });
            }

            if (string.IsNullOrWhiteSpace(dto.uuid))
            {
                dto.uuid = Guid.NewGuid().ToString();
            }

            dto.TotalSalary = dto.SalaryOfMonth + dto.Bonus;
            dto.CreatedDate = DateTime.Now;
            dto.UpdatedDate = DateTime.Now;

            _context.SalaryDetails.Add(dto);
            await _context.SaveChangesAsync();

            return CreatedAtAction(nameof(GetById), new { id = dto.SalaryDetailID }, dto);
        }

        // PUT: api/SalaryDetail/5
        [HttpPut("{id:int}")]
        public async Task<IActionResult> Update(int id, [FromBody] SalaryDetail dto)
        {
            var existing = await _context.SalaryDetails.FindAsync(id);
            if (existing == null)
            {
                return NotFound(new { message = $"Salary detail with ID {id} not found." });
            }

            existing.EmployeeID = dto.EmployeeID;
            existing.Bonus = dto.Bonus;
            existing.Month = dto.Month;
            existing.Year = dto.Year;
            existing.SalaryOfMonth = dto.SalaryOfMonth;
            existing.TotalSalary = dto.SalaryOfMonth + dto.Bonus;
            existing.Note = dto.Note;
            existing.UpdatedDate = DateTime.Now;

            _context.SalaryDetails.Update(existing);
            await _context.SaveChangesAsync();

            return Ok(new { message = "Salary detail updated successfully", data = existing });
        }

        // DELETE: api/SalaryDetail/5
        [HttpDelete("{id:int}")]
        public async Task<IActionResult> Delete(int id)
        {
            var existing = await _context.SalaryDetails.FindAsync(id);
            if (existing == null)
            {
                return NotFound(new { message = $"Salary detail with ID {id} not found." });
            }

            _context.SalaryDetails.Remove(existing);
            await _context.SaveChangesAsync();

            return Ok(new { message = "Salary detail deleted successfully" });
        }
    }
}
