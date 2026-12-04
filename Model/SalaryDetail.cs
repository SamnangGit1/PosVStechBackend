using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;

namespace Eletronic_Api.Model
{
    public class SalaryDetail
    {
        [Key]
        public int SalaryDetailID { get; set; }

        public string uuid { get; set; } = Guid.NewGuid().ToString();

        public int EmployeeID { get; set; }

        [ForeignKey("EmployeeID")]
        public Staff? Employee { get; set; }

        public decimal Bonus { get; set; }
        public int Month { get; set; }
        public int Year { get; set; }
        public decimal SalaryOfMonth { get; set; }
        public decimal TotalSalary { get; set; }
        public string? Note { get; set; }

        public DateTime CreatedDate { get; set; } = DateTime.Now;
        public DateTime UpdatedDate { get; set; } = DateTime.Now;
    }
}
