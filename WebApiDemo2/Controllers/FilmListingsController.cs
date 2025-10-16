using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;
using Business.Abstract;
using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using Entities;
using Business;
using Entities.DTOs;
//using WebApiDemo2.Business;
//using WebApiDemo2.Models;

namespace WebApi.Controllers
{
    [Route("api/FilmListings")]
    [ApiController]
    public class FilmListingsController : ControllerBase
    {

        private readonly IFilmService _filmService;

        public FilmListingsController(IFilmService filmService)
        {

            _filmService = filmService;
        }

        // GET: api/FilmListings
        [HttpGet]
        public async Task<ActionResult<IEnumerable<FilmListingDTO>>> GetFilmListings()
        {
            return Ok(await _filmService.GetAllFilmsAsync());
        }

        // GET: api/FilmListings/5
        [HttpGet("{id}")]
        public async Task<ActionResult<FilmListingDTO>> GetFilmListing(long id)
        {
            var filmListing = await _filmService.GetFilmByIdAsync(id);
            if (filmListing == null)
            {
                return NotFound();
            }

            return Ok(filmListing);
        }
        [HttpGet("{Genre}")]
        public async Task<ActionResult<FilmListingDTO>> GetFilmListingByGenre(string Genre)
        {
            var filmListing =  await _filmService.GetFilmsByGenreAsync(Genre);
            if (filmListing == null)
            {
                return NotFound();
            }

            return Ok(filmListing);
        }

        // PUT: api/FilmListings/5
        // To protect from overposting attacks, see https://go.microsoft.com/fwlink/?linkid=2123754
        [HttpPut("{id}")]
        public async Task<IActionResult> PutFilmListing(long id, FilmListingDTO filmListingDTO)
        {
            if (id != filmListingDTO.FilmId)
            {
                return BadRequest();
            }

            var result= await _filmService.UpdateFilm(filmListingDTO);
            if (!result) { return NoContent(); }

            return NoContent();
        }

        // POST: api/FilmListings
        // To protect from overposting attacks, see https://go.microsoft.com/fwlink/?linkid=2123754
        [HttpPost]
        public async Task<ActionResult<FilmListingDTO>> PostFilmListing(FilmListingPostDTO filmListingPostDTO)
        {
            var success = await _filmService.PostFilm(filmListingPostDTO);
            if (!success) { return BadRequest(); }
            return Ok();
        }

        // DELETE: api/FilmListings/5
        [HttpDelete("{id}")]
        public async Task<IActionResult> DeleteFilmListing(long id)
        {


            await _filmService.DeleteFilm(id);


            return NoContent();
        }

      
    }
}
