using System.Reflection.Metadata.Ecma335;
using System.Runtime.CompilerServices;
using API.Entities;
using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Mvc;
using Microsoft.CodeAnalysis.CSharp.Syntax;
using Microsoft.EntityFrameworkCore;

namespace API.Controllers
{
    [Route("api/[controller]")]// localhost:7287/api/Candidates
    [ApiController]
    public class CandidatesController(AppDbContext context) : ControllerBase
    {
        [HttpGet]
        public async Task<ActionResult<List<AppUser>>> GetCandiates()
        {
            var members = await context.Users.ToListAsync();
            return members;
        }
         [HttpGet("{Id}")]
        public async Task<ActionResult<AppUser>> GetCandiate(String Id)
        {
            var member = await context.Users.FindAsync(Id);
            if (member == null) return NotFound();
             return member;
            
        
        }

    }
}
