using Eletronic_Api.Data;
using Eletronic_Api.Model;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;

namespace Eletronic_Api.Controllers
{
    [Route("api/[controller]")]
    [ApiController]
    public class OpeningCashController : ControllerBase
    {
        private readonly APIContext _context;

        public OpeningCashController(APIContext context)
        {
            _context = context;
        }

        [HttpGet]
        public IActionResult GetAll()
        {
            var records = _context.OpeningCashes
                .Include(x => x.Employee)
                .Include(x => x.CashSession)
                .OrderByDescending(x => x.OpenedAt)
                .ToList();

            return Ok(records);
        }

        [HttpGet("active")]
        public IActionResult GetActive()
        {
            var active = _context.OpeningCashes
                .Include(x => x.Employee)
                .Include(x => x.CashSession)
                .FirstOrDefault(x => x.ClosedAt == null);

            if (active == null)
            {
                return Ok(new { isOpen = false, message = "No active cash drawer" });
            }

            return Ok(new { isOpen = true, message = "Cash drawer is open", data = active });
        }

        [HttpPost("open")]
        public IActionResult OpenCash([FromBody] OpeningCashRequest request)
        {
            if (request == null)
            {
                return BadRequest(new { message = "Request body is required." });
            }

            var hasOpenCash = _context.OpeningCashes.Any(x => x.ClosedAt == null);
            if (hasOpenCash)
            {
                var current = _context.OpeningCashes
                    .Include(x => x.Employee)
                    .FirstOrDefault(x => x.ClosedAt == null);

                return Conflict(new
                {
                    message = "Cash drawer is already open.",
                    openCash = current
                });
            }

            var openingCash = new OpeningCash
            {
                EmployeeID = request.EmployeeID,
                OpenedAt = DateTime.Now,
                Notes = request.Notes,
                OpenCashBy = request.OpenCashBy,
                ClosedAt = null
            };

            _context.OpeningCashes.Add(openingCash);
            _context.SaveChanges();

            var session = new CashSession
            {
                OpeningCashID = openingCash.OpeningCashID,
                TotalOrderCount = 0,
                TotalAmount = 0,
                StartedAt = DateTime.Now,
                EndedAt = null,
                IsClosed = false,
                Notes = request.Notes
            };

            _context.CashSessions.Add(session);
            _context.SaveChanges();

            return Ok(new
            {
                message = "Cash drawer opened successfully.",
                openingCash,
                cashSession = session
            });
        }

        [HttpPost("close")]
        public IActionResult CloseCash([FromBody] CloseCashRequest request)
        {
            if (request == null)
            {
                return BadRequest(new { message = "Request body is required." });
            }

            var openingCash = _context.OpeningCashes
                .FirstOrDefault(x => x.ClosedAt == null);

            if (openingCash == null)
            {
                return BadRequest(new { message = "There is no active cash drawer to close." });
            }

            var activeSession = _context.CashSessions
                .Where(x => x.OpeningCashID == openingCash.OpeningCashID && !x.IsClosed)
                .OrderByDescending(x => x.StartedAt)
                .FirstOrDefault();

            if (activeSession != null)
            {
                activeSession.TotalAmount = request.ActualAmount; // Keep actual amount for total if that's what's sent
                activeSession.TotalOrderCount = request.TotalOrderCount;
                activeSession.CloseBy = request.CloseBy;
                activeSession.EndedAt = DateTime.Now;
                activeSession.IsClosed = true;
                activeSession.Notes = request.Notes ?? activeSession.Notes;
            }

            openingCash.ClosedAt = DateTime.Now;
            openingCash.Notes = request.Notes ?? openingCash.Notes;

            _context.SaveChanges();

            return Ok(new
            {
                message = "Cash drawer closed successfully.",
                openingCash,
                closedSession = activeSession
            });
        }
    }
}
