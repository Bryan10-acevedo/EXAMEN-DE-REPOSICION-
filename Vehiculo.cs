using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;
using System.Text.Json.Serialization;

namespace ParqueVehicularAcevedoBryan.Models
{
    [Table("tbl_vehiculos")]
    public class Vehiculo
    {
        [Key]
        [Column("idVehiculo")]
        public int idVehiculo { get; set; }

        [Required]
        [StringLength(25)]
        [Column("marca")]
        public string marca { get; set; } = string.Empty;

        [Required]
        [StringLength(25)]
        [Column("modelo")]
        public string modelo { get; set; } = string.Empty;

        [Required]
        [Column("year")]
        public int year { get; set; }

        [Required]
        [StringLength(25)]
        [Column("num_motor")]
        public string num_motor { get; set; } = string.Empty;

        [Required]
        [StringLength(25)]
        [Column("Num_chasis")]
        [JsonPropertyName("Num_chasis")]
        public string Num_chasis { get; set; } = string.Empty;
    }
}
