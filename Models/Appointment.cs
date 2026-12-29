
using System.ComponentModel.DataAnnotations;

namespace AutoServiceManager.Models
{
    public class Appointment
    {
        public int ID { get; set; }

        [Required(ErrorMessage = "Data programarii este obligatorie.")]
        [DataType(DataType.DateTime)]
        [Display(Name = "Data programarii")]
        public DateTime AppointmentDate { get; set; } = DateTime.Now;

        [Required(ErrorMessage = "Statusul este obligatoriu.")]
        [StringLength(30)]
        public string Status { get; set; } = "Programata";

        public int VehicleID { get; set; }

        public Vehicle? Vehicle { get; set; }

        public int ServiceID { get; set; }

        public Service? Service { get; set; }
    }
}
