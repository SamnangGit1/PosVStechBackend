using System.ComponentModel.DataAnnotations;

namespace Eletronic_Api.Model
{
    public class OpeningCash
    {
        [Key]
        public int OpeningCashID { get; set; }

        public int? EmployeeID { get; set; }
        public Staff? Employee { get; set; }

        public DateTime OpenedAt { get; set; } = DateTime.Now;
        public DateTime? ClosedAt { get; set; }
        public string? Notes { get; set; }
        public string? OpenCashBy { get; set; }

        public ICollection<CashSession>? CashSession { get; set; } = new List<CashSession>();
    }
}
