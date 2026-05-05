namespace APBD_TEST_TEMPLATE.DTOs
{
    public class GetManufacturer
    {
        public int IdManufacturer { get; set;  }
        public string Name { get; set; } = string.Empty;
        public List<GetProduct> Products { get; set; } = new();
    }
}
