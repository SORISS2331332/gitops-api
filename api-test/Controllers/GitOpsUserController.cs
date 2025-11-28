using api_test.Data;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;

namespace api_test.Controllers
{
    [ApiController]
    [Route("[controller]")]
    public class GitOpsUserController : ControllerBase
    {
        private readonly DataContext _context;

        public GitOpsUserController(DataContext context)
        {
            _context = context;
        }

        [HttpGet]
        public async Task<ActionResult<IEnumerable<object>>> Get()
        {
            return await _context.GitOpsUsers
                .Select(u => new { u.FirstName , age=u.Age })
                .ToListAsync();
        }
    }
}
