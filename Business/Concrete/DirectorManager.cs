using AutoMapper;
using Business.Abstract;
using DataAccess.Abstract;
using Entities;
using Entities.DTOs;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Business.Concrete
{
    public class DirectorManager : IDirectorService
    {
        private readonly IFilmDirectorsDal _directorRepo;
        private readonly IMapper _autoMapper;
        public DirectorManager(IFilmDirectorsDal directorRepo, IMapper autoMapper)
        {

            _directorRepo = directorRepo;
            _autoMapper = autoMapper;
        }
        public Task<bool> DeleteDirector(long id)
        {
            return _directorRepo.DeleteFilmDirector(id);
        }

        public async Task<IEnumerable<FilmDirectorDTO>> GetDirectorByIdAsync(long id)
        {
            var filmDirectors = await _directorRepo.GetAllAsync();
            var selectedDirector = filmDirectors.Where(f => f.FilmDirectorId==id);
            var selectedDirectorDTOs = _autoMapper.Map<IEnumerable<FilmDirectorDTO>>(selectedDirector);
            return selectedDirectorDTOs;
        }

        public async Task<IEnumerable<FilmDirectorDTO>> GetAllDirectorsAsync()
        {
            var allDirectors = await _directorRepo.GetAllAsync();
            var allDirectorDTOs = _autoMapper.Map<IEnumerable<FilmDirectorDTO>>(allDirectors);
            return allDirectorDTOs;

        }

        public async Task<bool> PostDirector(FilmDirectorPostDTO filmDirectorPost)
        {
            var filmDirector = _autoMapper.Map<FilmDirector>(filmDirectorPost);
            filmDirector.CreatedAt = DateTime.Now;
            filmDirector.UpdatedAt = DateTime.Now;
            return await _directorRepo.PostFilmDirector(filmDirector);
        }

        public async Task<bool> UpdateDirector(FilmDirectorDTO filmDirector)
        {
            var filmDirectors = _directorRepo.GetAllAsync().Result.ToList();
            var selectedDirector = filmDirectors.Find(f => f.FilmDirectorId == filmDirector.FilmDirectorId);
            if (selectedDirector == null)
            {
                return false;
            }
            //selectedDirector.UpdatedAt = DateTime.Now;
            _autoMapper.Map(filmDirector, selectedDirector);
            return await _directorRepo.UpdateFilmDirector(selectedDirector);
        }
    }
}
