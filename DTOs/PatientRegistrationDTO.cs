using System.ComponentModel.DataAnnotations;

namespace HospitalManagement.DTOs
{
    public class PatientRegistrationDTO
    {
        [Required]
        public string Name { get; set; }

        [Required]
        public string PatientAddress { get; set; }

        [Required]
        [DataType(DataType.Date)]
        public DateTime DOB { get; set; }

        [Required]
        [Phone]
        public string PhoneNumber { get; set; }

        [Required]
        public string Gender { get; set; }
    }
}
