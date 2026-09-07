namespace Eletronic_Api.Model
{
    public class PurchaseRequest
    {
        public int VendorID { get; set; }
        public int StaffID { get; set; }
       public string? InvoiceNo { get; set; }
        public DateTime? PaymentDate { get; set; }
        public string? PaymentMethod { get; set; }
        public bool IsPay { get; set; }
        public string? Note { get; set; }
        public List<PurchaseDetailRequest>? Details
        {
            get; set;
        }
    }
}
