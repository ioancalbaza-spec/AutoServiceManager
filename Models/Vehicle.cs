
using System.ComponentModel.DataAnnotations;

namespace AutoServiceManager.Models
{
    public class Vehicle
    {
        public int ID { get; set; }

        [Required(ErrorMessage = "Marca este obligatorie.")]
        [StringLength(50)]
        public string Brand { get; set; } = string.Empty;

        [Required(ErrorMessage = "Modelul este obligatoriu.")]
        [StringLength(50)]
        public string Model { get; set; } = string.Empty;

        [Required(ErrorMessage = "Numarul de inmatriculare este obligatoriu.")]
        [StringLength(15)]
        public string LicensePlate { get; set; } = string.Empty;

        [Range(1950, 2100, ErrorMessage = "Introduceti un an valid.")]
        public int Year { get; set; }

        public int ClientID { get; set; }

        public Client? Client { get; set; }

        public ICollection<Appointment> Appointments { get; set; } = new List<Appointment>();
    }
}
