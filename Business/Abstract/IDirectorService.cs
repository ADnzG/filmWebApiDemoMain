using Entities;
using Entities.DTOs;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Business.Abstract
{
    public interface IDirectorService
    {
        Task<IEnumerable<FilmDirectorDTO>> GetAllDirectorsAsync();
        Task<IEnumerable<FilmDirectorDTO>> GetDirectorByIdAsync(long id);
        Task<bool> UpdateDirector(FilmDirectorDTO filmDirectorDTO);
        Task<bool> PostDirector(FilmDirectorPostDTO filmDirectorPost);
        Task<bool> DeleteDirector(long id);
    }
}
