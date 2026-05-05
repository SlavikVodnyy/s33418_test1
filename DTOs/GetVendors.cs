namespace APBD_TEST_TEMPLATE.DTOs
{
    public class GetVendors
    {
        public string Code { get; set; } = string.Empty;
        public string Name { get; set; } = string.Empty;
        public int Amount { get; set; }
        public decimal PricePerUnit { get; set; }
    }
}
