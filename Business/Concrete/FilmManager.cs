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
    public class FilmManager : IFilmService
    {
        private readonly IFilmListingsDal _filmRepo;
        private readonly IMapper _autoMapper;
        private readonly IFilmDirectorsDal _directorRepo;
        public FilmManager(IFilmListingsDal filmRepo, IMapper autoMapper, IFilmDirectorsDal directorRepo)
        {

            _filmRepo = filmRepo;
            _autoMapper = autoMapper;
            _directorRepo = directorRepo;

        }

        public async Task<IEnumerable<FilmListingDTO>> GetAllFilmsAsync()
        {
            var filmListings = await _filmRepo.GetAllAsync();


            var filmListingDTOs = _autoMapper.Map<IEnumerable<FilmListingDTO>>(filmListings);

            return filmListingDTOs;

        }
        public async Task<IEnumerable<FilmListingDTO>> GetFilmByIdAsync(long id)
        {
            var filmListings = await _filmRepo.GetAllAsync();
        
            var filmListing = filmListings.Where(f => f.FilmId == id);
            var filmListingDTO = _autoMapper.Map<IEnumerable<FilmListingDTO>>(filmListing);
            return filmListingDTO;
        }

        public async Task<List<FilmListingDTO>> GetFilmsByGenreAsync(string Genre)
        {
            var result = await _filmRepo.GetAllAsync();
            var filmListings = result.ToList();
            //var filmListings = result.Result.ToList();
            var topFilmListings = filmListings
                .Where(f => f.Genre == Genre && f.Rating > 8)
                .OrderByDescending(f => f.Rating)
                .ToList();
            var topFilmListingDTOs = _autoMapper.Map<List<FilmListingDTO>>(topFilmListings);
            return topFilmListingDTOs;

        }
        public async Task<bool> UpdateFilm(FilmListingDTO filmListingDTO)
        {
            var filmListings = _filmRepo.GetAllAsync().Result.ToList();
            var selectedFilm = filmListings.Find(f => f.FilmId == filmListingDTO.FilmId);
            if (selectedFilm == null)
            {
                return false;
            }
            _autoMapper.Map(filmListingDTO, selectedFilm);
            return await _filmRepo.UpdateFilmListing(selectedFilm);

        }
        public async Task<bool> PostFilm(FilmListingPostDTO filmListingPostDTO)
        {
            
            var directors = await _directorRepo.GetAllAsync();
            var director = directors.ToList().Find(d => d.FilmDirectorId == filmListingPostDTO.DirectorId);
            if (director == null)
            {
                return false;
            }
            
            var filmListing = _autoMapper.Map<FilmListing>(filmListingPostDTO);
            filmListing.CreatedAt = DateTime.Now;
            filmListing.UpdatedAt = DateTime.Now;
            filmListing.TotalRevenue = 0;
            filmListing.FilmDirector = director;
            return await _filmRepo.PostFilmListing(filmListing);
        }
        public async Task<bool> DeleteFilm(long id)
        {
            var filmListings = await _filmRepo.GetAllAsync();
            var selectedFilm = filmListings.ToList().Find(f => f.FilmId == id);
            if (selectedFilm.IsArchived == false || selectedFilm == null)
            {
                return false;
            }
            return await _filmRepo.DeleteFilmListing(id);
        }
    }
}
