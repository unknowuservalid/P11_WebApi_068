using System.ComponentModel.DataAnnotations;

namespace HelpdeskApi.Dtos
{
    public class AssignTicketDto
    {
        [Required(ErrorMessage = "Nama teknisi harus diisi.")]
        [MaxLength(100, ErrorMessage = "Nama teknisi maksimal 100 karakter.")]
        public string AssignedTo { get; set; } = string.Empty;
    }
}