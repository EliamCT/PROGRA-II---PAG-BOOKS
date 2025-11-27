using System;
using System.ComponentModel.DataAnnotations;

namespace MvcBooks.Models
{
    public class Book
    {
        public int Id { get; set; }

        [Required]
        [Display(Name = "Título")]
        public string Title { get; set; } = string.Empty;

        [Required]
        [Display(Name = "Autor")]
        public string Author { get; set; } = string.Empty;

        [Display(Name = "Género Literario")]
        public string Genre { get; set; } = string.Empty;

        [Display(Name = "Año de Publicación")]
        public int Year { get; set; }

        [Display(Name = "Editorial")]
        public string Publisher { get; set; } = string.Empty;

        [Display(Name = "ISBN")]
        public string ISBN { get; set; } = string.Empty;

        [Display(Name = "Disponible")]
        public bool IsAvailable { get; set; } = true;

        // --- Soft-delete fields ---
        public bool IsDeleted { get; set; } = false;
        public DateTime? DeletedAt { get; set; }

        [Display(Name = "Portada")]
        public string? CoverImage { get; set; }

    }
}


