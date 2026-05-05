namespace APBD_TEST_TEMPLATE.DTOs
{
    public class GetProduct
    {
        public int IdProduct { get; set; }
        public string Name { get; set; } = string.Empty;
        public string Description { get; set; } = string.Empty;
        public decimal Price { get; set; }
        public List<GetProductType> ProductType { get; set; } = new();
        public List<GetVendors> Vendors { get; set; } = new();
    }
}
