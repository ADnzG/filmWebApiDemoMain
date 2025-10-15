using Entities;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace DataAccess.Abstract
{
    public interface IFilmListingsDal
    {
        Task<IEnumerable<FilmListing>> GetAllAsync();
        Task<bool> PostFilmListing(FilmListing filmListing);
        Task<bool> DeleteFilmListing(long id);
        Task<bool> UpdateFilmListing(FilmListing filmListing);
    }
}
