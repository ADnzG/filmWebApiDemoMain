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
    public class FilmDirectorsDal : IFilmDirectorsDal
    {
        private readonly IMapper _autoMapper;
        private readonly FilmContext _context;

        public FilmDirectorsDal(FilmContext context, IMapper autoMapper)
        {
            _context = context;
            _autoMapper = autoMapper;
        }
        public async Task<bool> DeleteFilmDirector(long id)
        {
            var filmDirector = await _context.FilmDirectors.FindAsync(id);
            if (filmDirector == null)
            {
                return false;
            }
            _context.FilmDirectors.Remove(filmDirector);
            await _context.SaveChangesAsync();
            return true;
        }

        public async Task<IEnumerable<FilmDirector>> GetAllAsync()
        {
            return await _context.FilmDirectors.Include(x => x.FilmsDirected).ToListAsync();
        }

        public async Task<bool> PostFilmDirector(FilmDirector filmDirector)
        {
            _context.FilmDirectors.Add(filmDirector);
            await _context.SaveChangesAsync();

            return true;
        }

        public async Task<bool> UpdateFilmDirector(FilmDirector filmDirector)
        {
            var filmDirectors = _context.FilmDirectors.ToListAsync().Result;
            var selectedDirector= filmDirectors.Find(d => d.FilmDirectorId == filmDirector.FilmDirectorId);
            if(selectedDirector == null)
            {
                return false;
            }
            _autoMapper.Map(filmDirector, selectedDirector);
            selectedDirector.UpdatedAt = DateTime.Now;
            await _context.SaveChangesAsync();
            return true;
        }
    }
}
