using System.ComponentModel.DataAnnotations;

namespace Backend_Buchverwaltung.Models
{
    public class Book
    {
        public int Id { get; set; }

        [Required(ErrorMessage = "Titel ist pflicht.")]
        [MaxLength(200)]
        public string Title { get; set; } = string.Empty;

        [Required(ErrorMessage = "Autor ist pflicht.")]
        [MaxLength(200)]
        public string Author { get; set; } = string.Empty;

        [Required(ErrorMessage = "ISBN ist pflicht.")]
        [MaxLength(20)]
        public string ISBN { get; set; } = string.Empty;

        public DateTime CreatedAt { get; set; } = DateTime.UtcNow;
    }
}
