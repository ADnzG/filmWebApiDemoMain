using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Entities.DTOs
{
    public class FilmListingPostDTO
    {
        public string Name { get; set; }
        public string Genre { get; set; }
        public string Description { get; set; }
        public string DurationMin { get; set; }
        public float Price { get; set; }
        public float Rating { get; set; }
        public long DirectorId { get; set; }

    }
}
