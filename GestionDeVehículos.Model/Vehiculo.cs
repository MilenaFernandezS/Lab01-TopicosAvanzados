using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;

namespace GestionDeVehículos.Model
{
    [Table("Vehiculo")]
    public class Vehiculo
    {
        [Key]
        public int Id { get; set; }

        [Required(ErrorMessage = "El campo Año es requerido")]
        public int Año { get; set; }

        [Required(ErrorMessage = "El campo Modelo es requerido")]
        public string Modelo { get; set; }

        public bool DobleTraccion { get; set; }

        [Required]
        public Marca Marca { get; set; }
    }
}
