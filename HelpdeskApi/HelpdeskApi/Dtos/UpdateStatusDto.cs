using System.ComponentModel.DataAnnotations;

namespace HelpdeskApi.Dtos
{
    public class UpdateStatusDto
    {
        [Required(ErrorMessage = "Status harus diisi.")]
        [RegularExpression("^(Open|In Progress|Resolved)$",
            ErrorMessage = "Status harus Open, In Progress, atau Resolved.")]
        public string Status { get; set; } = string.Empty;
    }
}