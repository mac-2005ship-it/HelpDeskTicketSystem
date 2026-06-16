using System;

namespace App.Core.Models
{
    public class Response
    {
        public Response()
        {
            Id = "R-" + Guid.NewGuid().ToString("N").Substring(0, 9);
        }

        public string Id { get; set; }
        public string TicketId { get; set; } = string.Empty;
        public string AdminId { get; set; } = string.Empty;
        public string AdminName { get; set; } = string.Empty;
        public string TicketSubject { get; set; } = string.Empty;
        public string Message { get; set; } = string.Empty;
        public DateTime ResponseDate { get; set; } = DateTime.Now;
    }
}
