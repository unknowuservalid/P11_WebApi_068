using System.ComponentModel.DataAnnotations;

namespace HelpdeskApi.Models
{
    public class Category
    {
        public int Id { get; set; }

        [MaxLength(50)]
        public string Name { get; set; } = string.Empty;
    }
}
