using APBD_TEST_TEMPLATE.DTOs;

namespace APBD_TEST_TEMPLATE.Repositories
{
    public interface IManufacturerRepository
    {
        public Task<GetManufacturer> GetManufacturer(int id);
    }
}
