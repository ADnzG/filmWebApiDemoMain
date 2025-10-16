using Entities;
using Entities.DTOs;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Business.Abstract
{
    public interface IFilmService
    {
    
        Task<IEnumerable<FilmListingDTO>> GetAllFilmsAsync();
        Task<IEnumerable<FilmListingDTO>> GetFilmByIdAsync(long id);
        Task<List<FilmListingDTO>> GetFilmsByGenreAsync(string Genre);
        Task<bool> UpdateFilm(FilmListingDTO filmListing);
        Task<bool> PostFilm(FilmListingPostDTO filmListing);
        Task<bool> DeleteFilm(long id);
    }

}
