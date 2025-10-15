using Business.Abstract;
using DataAccess.Concrete.EntityFramework.Contexts;
using Entities;
using Entities.DTOs;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using System.Diagnostics.Eventing.Reader;
using System.Threading.Tasks;
//using WebApiDemo2.Models;
// For more information on enabling Web API for empty projects, visit https://go.microsoft.com/fwlink/?LinkID=397860

namespace WebApi.Controllers
{
    [Route("api/filmDirectors")]
    [ApiController]
    public class DirectorController : ControllerBase
    {
        private readonly IDirectorService _directorService;

        public DirectorController(IDirectorService directorService)
        {
            _directorService = directorService;
        }
        // GET: api/<DirectorController>
        [HttpGet]
        public async Task<ActionResult<IEnumerable<FilmDirector>>> GetFilmDirectors()
        {
            var filmDirectors = await _directorService.GetAllDirectorsAsync();
            return Ok(filmDirectors);
        }

        // GET api/<DirectorController>/5
        [HttpGet("{id}")]
        public async Task<ActionResult<FilmDirector>> GetFilmDirector(int id)
        {
            var FilmDirector = await _directorService.GetDirectorByIdAsync(id);
            if (FilmDirector == null) { 
                return NotFound();
            }

            return Ok(FilmDirector);
        }

        // POST api/<DirectorController>
        [HttpPost]
        public async Task<ActionResult<FilmDirector>> PostFilmDirector(FilmDirectorPostDTO filmDirector)
        {
            await _directorService.PostDirector(filmDirector);
            return Ok();
        }

        // PUT api/<DirectorController>/5
        [HttpPut("{id}")]
        public async Task<IActionResult> PutFilmDirector(long id, FilmDirectorDTO filmDirector)
        {
            if (id != filmDirector.FilmDirectorId)
            {
                return BadRequest();
            }

            //_context.Entry(filmDirector).State = EntityState.Modified;

            await _directorService.UpdateDirector(filmDirector);
            return NoContent();
        }

        // DELETE api/<DirectorController>/5
        [HttpDelete("{id}")]
        public async Task<IActionResult> DeleteFilmDirector(long id)
        {
            var filmDirector = await _directorService.GetDirectorByIdAsync(id);
            if (filmDirector == null)
            {
                return NotFound();
            }

            await _directorService.DeleteDirector(id);

            return NoContent();
        }

        private async Task<bool> FilmDirectorExists(long id)
        {
            var directors = await _directorService.GetAllDirectorsAsync();
            return directors.Any(e => e.FilmDirectorId == id);
        }
    }
}
