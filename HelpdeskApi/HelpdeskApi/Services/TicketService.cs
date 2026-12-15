using HelpdeskApi.Data;
using HelpdeskApi.Dtos;
using HelpdeskApi.Models;
using Microsoft.EntityFrameworkCore;

namespace HelpdeskApi.Services
{
    public class TicketService : ITicketService
    {
        private readonly AppDbContext _context;

        public TicketService(AppDbContext context)
        {
            _context = context;
        }

        // Tugas c: Filter kombinasi status, priority, dan category
        public async Task<List<Ticket>> GetAllAsync(string? status, string? priority, string? category)
        {
            IQueryable<Ticket> query = _context.Tickets;

            if (!string.IsNullOrWhiteSpace(status))
            {
                query = query.Where(t => t.Status == status);
            }

            if (!string.IsNullOrWhiteSpace(priority))
            {
                query = query.Where(t => t.Priority == priority);
            }

            if (!string.IsNullOrWhiteSpace(category))
            {
                query = query.Where(t => t.Category == category);
            }

            return await query.OrderBy(t => t.Id).ToListAsync();
        }

        public async Task<Ticket?> GetByIdAsync(int id)
        {
            return await _context.Tickets.FindAsync(id);
        }

        public async Task<Ticket> CreateAsync(CreateTicketDto dto)
        {
            Ticket ticket = new Ticket
            {
                Name = dto.Name,
                Email = dto.Email,
                Category = dto.Category,
                Priority = dto.Priority,
                Title = dto.Title,
                Description = dto.Description,
                IncidentDate = dto.IncidentDate!.Value,
                Status = "Open",
                CreatedAt = DateTime.Now
            };

            _context.Tickets.Add(ticket);
            await _context.SaveChangesAsync();

            ticket.TicketNumber = "HD-" + ticket.Id.ToString("D3");
            await _context.SaveChangesAsync();

            return ticket;
        }

        // Tugas a: Update data tiket lengkap
        public async Task<Ticket?> UpdateAsync(int id, UpdateTicketDto dto)
        {
            Ticket? ticket = await _context.Tickets.FindAsync(id);
            if (ticket == null)
            {
                return null;
            }

            ticket.Name = dto.Name;
            ticket.Email = dto.Email;
            ticket.Category = dto.Category;
            ticket.Priority = dto.Priority;
            ticket.Title = dto.Title;
            ticket.Description = dto.Description;
            ticket.IncidentDate = dto.IncidentDate!.Value;

            await _context.SaveChangesAsync();
            return ticket;
        }

        public async Task<Ticket?> UpdateStatusAsync(int id, string status)
        {
            Ticket? ticket = await _context.Tickets.FindAsync(id);
            if (ticket == null)
            {
                return null;
            }

            ticket.Status = status;
            await _context.SaveChangesAsync();
            return ticket;
        }

        // Tugas d: Isi kolom AssignedTo dengan nama teknisi
        public async Task<Ticket?> AssignAsync(int id, string assignedTo)
        {
            Ticket? ticket = await _context.Tickets.FindAsync(id);
            if (ticket == null)
            {
                return null;
            }

            ticket.AssignedTo = assignedTo.Trim();
            await _context.SaveChangesAsync();
            return ticket;
        }

        // Tugas b: Ringkasan tiket menggunakan CountAsync()
        public async Task<TicketSummaryDto> GetSummaryAsync()
        {
            return new TicketSummaryDto
            {
                Total = await _context.Tickets.CountAsync(),
                Open = await _context.Tickets.CountAsync(t => t.Status == "Open"),
                InProgress = await _context.Tickets.CountAsync(t => t.Status == "In Progress"),
                Resolved = await _context.Tickets.CountAsync(t => t.Status == "Resolved")
            };
        }

        public async Task<bool> DeleteAsync(int id)
        {
            Ticket? ticket = await _context.Tickets.FindAsync(id);
            if (ticket == null)
            {
                return false;
            }

            _context.Tickets.Remove(ticket);
            await _context.SaveChangesAsync();
            return true;
        }
    }
}