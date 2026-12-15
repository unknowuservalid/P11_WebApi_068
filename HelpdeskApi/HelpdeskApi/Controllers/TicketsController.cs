using HelpdeskApi.Dtos;
using HelpdeskApi.Models;
using HelpdeskApi.Services;
using Microsoft.AspNetCore.Mvc;

namespace HelpdeskApi.Controllers
{
    [ApiController]
    [Route("api/[controller]")]
    public class TicketsController : ControllerBase
    {
        private readonly ITicketService _ticketService;

        public TicketsController(ITicketService ticketService)
        {
            _ticketService = ticketService;
        }

        // GET: api/tickets?status=Open&priority=High&category=Software
        [HttpGet]
        public async Task<ActionResult<List<Ticket>>> GetAll(
            [FromQuery] string? status,
            [FromQuery] string? priority,
            [FromQuery] string? category)
        {
            List<Ticket> tickets = await _ticketService.GetAllAsync(status, priority, category);
            return Ok(tickets);
        }

        // Tugas b -> GET: api/tickets/summary
        [HttpGet("summary")]
        public async Task<ActionResult<TicketSummaryDto>> GetSummary()
        {
            TicketSummaryDto summary = await _ticketService.GetSummaryAsync();
            return Ok(summary);
        }

        // GET: api/tickets/1
        [HttpGet("{id:int}")]
        public async Task<ActionResult<Ticket>> GetById(int id)
        {
            Ticket? ticket = await _ticketService.GetByIdAsync(id);
            if (ticket == null)
            {
                return NotFound(new { message = $"Ticket dengan id {id} tidak ditemukan." });
            }

            return Ok(ticket);
        }

        // POST: api/tickets
        [HttpPost]
        public async Task<ActionResult<Ticket>> Create([FromBody] CreateTicketDto dto)
        {
            Ticket ticket = await _ticketService.CreateAsync(dto);
            return CreatedAtAction(nameof(GetById), new { id = ticket.Id }, ticket);
        }

        // Tugas a -> PUT: api/tickets/1
        [HttpPut("{id:int}")]
        public async Task<ActionResult<Ticket>> Update(int id, [FromBody] UpdateTicketDto dto)
        {
            Ticket? ticket = await _ticketService.UpdateAsync(id, dto);
            if (ticket == null)
            {
                return NotFound(new { message = $"Ticket dengan id {id} tidak ditemukan." });
            }

            return Ok(ticket);
        }

        // PUT: api/tickets/1/status
        [HttpPut("{id:int}/status")]
        public async Task<ActionResult<Ticket>> UpdateStatus(int id, [FromBody] UpdateStatusDto dto)
        {
            Ticket? ticket = await _ticketService.UpdateStatusAsync(id, dto.Status);
            if (ticket == null)
            {
                return NotFound(new { message = $"Ticket dengan id {id} tidak ditemukan." });
            }

            return Ok(ticket);
        }

        // Tugas d -> PUT: api/tickets/1/assign
        [HttpPut("{id:int}/assign")]
        public async Task<ActionResult<Ticket>> Assign(int id, [FromBody] AssignTicketDto dto)
        {
            Ticket? ticket = await _ticketService.AssignAsync(id, dto.AssignedTo);
            if (ticket == null)
            {
                return NotFound(new { message = $"Ticket dengan id {id} tidak ditemukan." });
            }

            return Ok(ticket);
        }

        // DELETE: api/tickets/1
        [HttpDelete("{id:int}")]
        public async Task<IActionResult> Delete(int id)
        {
            bool deleted = await _ticketService.DeleteAsync(id);
            if (!deleted)
            {
                return NotFound(new { message = $"Ticket dengan id {id} tidak ditemukan." });
            }

            return NoContent();
        }
    }
}