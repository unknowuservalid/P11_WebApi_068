namespace HelpdeskApi.Dtos
{
    public class TicketSummaryDto
    {
        public int Total { get; set; }
        public int Open { get; set; }
        public int InProgress { get; set; }
        public int Resolved { get; set; }
    }
}