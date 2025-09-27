namespace CarteleraApi.Models
{
    public class CarteleraCreateDto
    {
        public string imdbID { get; set; } = default!;
        public string Title { get; set; } = default!;
        public string? Year { get; set; }        // viene como "2013" en tu guía
        public string? Type { get; set; }
        public string? Poster { get; set; }
        public bool? Estado { get; set; }
        public string? Description { get; set; }
        public string? Ubication { get; set; }
    }
}
