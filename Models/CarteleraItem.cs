using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;

namespace CarteleraApi.Models
{
    [Table("Cartelera1890_18_17646")] // nombre exacto de tu tabla
    public class CarteleraItem
    {
        [Key]
        public int Id { get; set; }          // PK IDENTITY(1,1)

        [Required, MaxLength(20)]
        public string imdbID { get; set; } = default!;

        [Required, MaxLength(150)]
        public string Title { get; set; } = default!;

        // En BD la tienes como INT; aquí la mantenemos INT
        public int? Year { get; set; }

        [MaxLength(50)]
        public string? Type { get; set; }

        [MaxLength(255)]
        public string? Poster { get; set; }

        public bool? Estado { get; set; }

        public string? Description { get; set; }

        [MaxLength(100)]
        public string? Ubication { get; set; }
    }
}
