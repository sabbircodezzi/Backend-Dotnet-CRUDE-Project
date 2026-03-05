using CRUDE_Project.DB;
using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Mvc;

namespace CRUDE_Project.Controllers
{
    [Route("api/[controller]")]
    [ApiController]
    public class DropdownController : ControllerBase
    {
        private readonly StudentDbContext _context;

        public DropdownController(StudentDbContext context)
        {
            _context = context;
        }

        [HttpGet("division")]
        public IActionResult GetDivision() { 

            return Ok(_context.Division.ToList());
        }

        [HttpGet("districts/{divisionId}")]
        public IActionResult GetDistricts(int divisionId)
        {
            var districts = _context.District
                .Where( d => d.DivisionID == divisionId)
                .ToList();

            return Ok(districts);
        }
    }
}
