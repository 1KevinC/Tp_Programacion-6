using Microsoft.AspNetCore.Mvc;
using TrabajoPractico.Models;
using TrabajoPractico.Repositories;

namespace TrabajoPractico.Controllers
{
    [ApiController]
    [Route("api/clubes")]
    public class ClubesController : ControllerBase
    {
        private readonly ClubRepository _repo;
        public ClubesController(ClubRepository repo) => _repo = repo;

        [HttpGet]
        public async Task<ActionResult<IEnumerable<Club>>> GetAll()
            => Ok(await _repo.GetAllAsync());

        [HttpGet("{id:int}")]
        public async Task<ActionResult<Club>> GetById(int id)
            => (await _repo.GetByIdAsync(id)) is { } c ? Ok(c) : NotFound();
    }
}
