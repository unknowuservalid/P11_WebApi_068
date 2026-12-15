using HelpdeskApi.Dtos;
using HelpdeskApi.Models;

namespace HelpdeskApi.Services
{
    public interface ITicketService
    {
        Task<List<Ticket>> GetAllAsync(string? status, string? priority, string? category);
        Task<Ticket?> GetByIdAsync(int id);
        Task<Ticket> CreateAsync(CreateTicketDto dto);
        Task<Ticket?> UpdateAsync(int id, UpdateTicketDto dto);
        Task<Ticket?> UpdateStatusAsync(int id, string status);
        Task<Ticket?> AssignAsync(int id, string assignedTo);
        Task<TicketSummaryDto> GetSummaryAsync();
        Task<bool> DeleteAsync(int id);
    }
}