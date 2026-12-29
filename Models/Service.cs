
using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;

namespace AutoServiceManager.Models
{
    public class Service
    {
        public int ID { get; set; }

        [Required(ErrorMessage = "Denumirea serviciului este obligatorie.")]
        [StringLength(100, MinimumLength = 3)]
        public string Name { get; set; } = string.Empty;

        [StringLength(500)]
        public string? Description { get; set; }

        [Range(0.01, 10000, ErrorMessage = "Pretul trebuie sa fie intre 0.01 si 10000.")]
        [Column(TypeName = "decimal(10, 2)")]
        public decimal Price { get; set; }

        public ICollection<Appointment> Appointments { get; set; } = new List<Appointment>();
    }
}
