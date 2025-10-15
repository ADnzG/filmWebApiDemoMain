using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations.Schema;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Entities.DTOs
{
    public class FilmListingDTO
    {
        public long FilmId { get; set; }

        public string? Name { get; set; }
        public string? Description { get; set; }
        public string? Genre { get; set; }
        public string? DurationMinutes { get; set; }
        public float? Rating { get; set; }
        public float? Price { get; set; }
        public long FilmDirectorId { get; set; }
        public FilmDirectorDTO? FilmDirector { get; set; }
    }
}
