namespace Eletronic_Api.Model
{
    public class CloseCashRequest
    {
        public decimal ActualAmount { get; set; }
        public int TotalOrderCount { get; set; }
        public string? CloseBy { get; set; }
        public string? Notes { get; set; }
    }
}
