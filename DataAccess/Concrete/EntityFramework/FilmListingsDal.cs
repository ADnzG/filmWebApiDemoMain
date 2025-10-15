using AutoMapper;
using DataAccess.Abstract;
using DataAccess.Concrete.EntityFramework.Contexts;
using Entities;
using Microsoft.EntityFrameworkCore;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace DataAccess.Concrete.EntityFramework
{
    public class FilmListingsDal : IFilmListingsDal
    {
        private readonly IMapper _autoMapper;
        private readonly FilmContext _context;

        public FilmListingsDal(FilmContext context, IMapper autoMapper)
        {
            _context = context;
            _autoMapper = autoMapper;
        }

        public async Task<IEnumerable<FilmListing>> GetAllAsync()
        {
            return await _context.FilmListings.Include(x => x.FilmDirector).ToListAsync();
        }

        public async Task<bool> PostFilmListing(FilmListing filmListing)
        {
            //_context.Database.ExecuteSqlRaw("SET IDENTITY_INSERT FilmListings ON");
            _context.FilmListings.Add(filmListing);
            await _context.SaveChangesAsync();

            //return CreatedAtAction("GetFilmListing", new { id = filmListing.Id }, filmListing);
            return true;
        }



        public async Task<bool> DeleteFilmListing(long id)
        {
            var filmListing = await _context.FilmListings.FindAsync(id);
            if (filmListing == null)
            {
                return false;
            }

            _context.FilmListings.Remove(filmListing);
            await _context.SaveChangesAsync();

            return true;
        }

        public async Task<bool> UpdateFilmListing(FilmListing filmListing)
        {
            var filmListings = _context.FilmListings.ToListAsync().Result;
            var selectedFilm = filmListings.Find(f => f.FilmId == filmListing.FilmId);
            if (selectedFilm == null)
            {
                return false;
            }
            _autoMapper.Map(filmListing, selectedFilm);
            filmListing.UpdatedAt = DateTime.Now;
            await _context.SaveChangesAsync();
            return true;
        }
    }
}
