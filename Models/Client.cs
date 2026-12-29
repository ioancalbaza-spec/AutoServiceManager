
using System.ComponentModel.DataAnnotations;

namespace AutoServiceManager.Models
{
    public class Client
    {
        public int ID { get; set; }

        [Required(ErrorMessage = "Numele clientului este obligatoriu.")]
        [StringLength(100, MinimumLength = 3)]
        public string Name { get; set; } = string.Empty;

        [Required(ErrorMessage = "Emailul este obligatoriu.")]
        [EmailAddress(ErrorMessage = "Introduceti o adresa de email valida.")]
        public string Email { get; set; } = string.Empty;

        [Required(ErrorMessage = "Telefonul este obligatoriu.")]
        [Phone(ErrorMessage = "Introduceti un numar de telefon valid.")]
        public string Phone { get; set; } = string.Empty;

        public ICollection<Vehicle> Vehicles { get; set; } = new List<Vehicle>();
    }
}
