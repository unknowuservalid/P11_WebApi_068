using System.ComponentModel.DataAnnotations;

namespace HelpdeskApi.Dtos
{
    public class UpdateTicketDto
    {
        [Required(ErrorMessage = "Nama pelapor harus diisi.")]
        [MinLength(3, ErrorMessage = "Nama minimal terdiri dari 3 karakter.")]
        public string Name { get; set; } = string.Empty;

        [Required(ErrorMessage = "Email harus diisi.")]
        [EmailAddress(ErrorMessage = "Format email tidak valid.")]
        public string Email { get; set; } = string.Empty;

        [Required(ErrorMessage = "Kategori harus dipilih.")]
        public string Category { get; set; } = string.Empty;

        [Required(ErrorMessage = "Prioritas harus dipilih.")]
        [RegularExpression("^(Low|Medium|High)$",
            ErrorMessage = "Prioritas harus Low, Medium, atau High.")]
        public string Priority { get; set; } = string.Empty;

        [Required(ErrorMessage = "Judul masalah harus diisi.")]
        [MinLength(10, ErrorMessage = "Judul minimal 10 karakter.")]
        public string Title { get; set; } = string.Empty;

        [Required(ErrorMessage = "Deskripsi harus diisi.")]
        [MinLength(20, ErrorMessage = "Deskripsi minimal 20 karakter.")]
        public string Description { get; set; } = string.Empty;

        [Required(ErrorMessage = "Tanggal kejadian harus diisi.")]
        public DateTime? IncidentDate { get; set; }
    }
}