using System.ComponentModel.DataAnnotations;

namespace Eletronic_Api.Model
{
    public class CashSession
    {
        [Key]
        public int CashSessionID { get; set; }

        public int OpeningCashID { get; set; }
        public OpeningCash? OpeningCash { get; set; }

        public string? CloseBy { get; set; }
        public int TotalOrderCount { get; set; }
        public decimal TotalAmount { get; set; }

        public DateTime StartedAt { get; set; } = DateTime.Now;
        public DateTime? EndedAt { get; set; }
        public bool IsClosed { get; set; }
        public string? Notes { get; set; }
    }
}
