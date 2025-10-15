using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Text.Json.Serialization;
using System.Threading.Tasks;

namespace Entities.DTOs
{
    public class FilmDirectorDTO
    {
        public long FilmDirectorId { get; set; }
        public string? FirstName { get; set; }
        public string? LastName { get; set; }
        public string? DateOfBirth { get; set; }
        [JsonIgnore]
        public List<FilmListingDTO>? FilmsDirected { get; set; }
    }
}
