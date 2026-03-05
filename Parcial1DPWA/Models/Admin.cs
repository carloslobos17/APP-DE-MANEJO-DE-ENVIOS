using System.ComponentModel;
using System.ComponentModel.DataAnnotations;

namespace Parcial1DPWA.Models
{
    public class Admin
    {
        [Key]
        public int Id { get; set; }

        [Required]
        [StringLength(100)]
        public string Nombre { get; set; }

        [Required]
        [StringLength(50)]
        public string Telefono { get; set; }

        [Required]
        [EmailAddress]
        [StringLength(150)]
        public string Email { get; set; }

        [Required]
        [PasswordPropertyText]
        public string Clave { get; set; }
    }
}
