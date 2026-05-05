using Microsoft.AspNetCore.Mvc;
using APBD_TEST_TEMPLATE.Repositories;
using APBD_TEST_TEMPLATE.DTOs;

// For more information on enabling Web API for empty projects, visit https://go.microsoft.com/fwlink/?LinkID=397860

namespace APBD_TEST_TEMPLATE.Controllers
{
    [Route("api/makers")]
    [ApiController]
    public class ManufacturerController : ControllerBase
    {
        private readonly IManufacturerRepository _manufacturerRepository;

        public ManufacturerController(IManufacturerRepository manufacturerRepository)
        {
            _manufacturerRepository = manufacturerRepository;
        }

        [HttpGet("{id:int}")]
        public async Task<ActionResult<GetProduct>> GetProduct(int id)
        {
            var manufacturer = await _manufacturerRepository.GetManufacturer(id);
            if (manufacturer == null)
            {
                return NotFound($"Manufacturer {id} was not found");
            }
            return Ok(manufacturer);


        }
    }
}
