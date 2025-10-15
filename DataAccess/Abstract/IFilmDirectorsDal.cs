using Entities;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace DataAccess.Abstract
{
    public interface IFilmDirectorsDal
    {
        Task<IEnumerable<FilmDirector>> GetAllAsync();
        Task<bool> PostFilmDirector(FilmDirector filmDirector);
        Task<bool> DeleteFilmDirector(long id);
        Task<bool> UpdateFilmDirector(FilmDirector filmDirector);
    }
}
