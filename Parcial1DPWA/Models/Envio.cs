using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;

namespace Parcial1DPWA.Models
{
    public class Envio
    {
        [Key]
        public int Id { get; set; }

        [Required]
        public string Costo { get; set; }

        [Required]
        public int ClienteId { get; set; }

        [ForeignKey("ClienteId")]
        public Cliente Cliente { get; set; }

        [Required]
        public int DestinatarioId { get; set; }

        [ForeignKey("DestinatarioId")]
        public Destinatario Destinatario { get; set; }

        [Required]
        public int EstadosEnvioId { get; set; }

        [ForeignKey("EstadosEnvioId")]
        public EstadosEnvio EstadosEnvio { get; set; }

        [InverseProperty("Envio")]
        public ICollection<Paquete> Paquetes { get; set; }
    }
}
