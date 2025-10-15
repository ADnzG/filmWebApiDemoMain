using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;

namespace Entities
{
    public class FilmListing
    {


        [Key]
        public long FilmId { get; set; }
        public string? Name { get; set; }
        public string? Description { get; set; }
        public string? Genre { get; set; }
        public string? DurationMinutes { get; set; }
        public float? Rating { get; set; }
        public float? Price { get; set; }
        [ForeignKey("FilmDirector")]
        public long FilmDirectorId { get; set; }
        public FilmDirector? FilmDirector { get; set; }
        public bool IsArchived { get; set; } = false;
        public DateTime CreatedAt { get; set; } = DateTime.UtcNow;
        public DateTime UpdatedAt { get; set; } = DateTime.UtcNow;
        public long TotalRevenue { get; set; } = 0;


    }
}
