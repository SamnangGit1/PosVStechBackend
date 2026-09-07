namespace Eletronic_Api.Model
{
    public class SaleRequest
    {
        public string? Note { get; set; }
        public int CustomerID { get; set; }
        public int StaffID { get; set; }
        public string? PaymentMethod { get; set; }
        public bool IsPay { get; set; }
        public DateTime? PaymentDate { get; set; }
      
        public List<SaleDetailRequest>? Details { get; set; }
    }
}
