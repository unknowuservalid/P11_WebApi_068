using System.ComponentModel.DataAnnotations;

namespace HelpdeskApi.Dtos
{
    public class CreateCategoryDto
    {
        [Required(ErrorMessage = "Nama kategori harus diisi.")]
        [MaxLength(50, ErrorMessage = "Nama kategori maksimal 50 karakter.")]
        public string Name { get; set; } = string.Empty;
    }
}