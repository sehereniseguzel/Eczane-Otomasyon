using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Eczane_Otomasyon
{
    [Table("Hasta_Tablosu")]
    internal class Hasta
    {
        [Key]
        public int hasta_id { get; set; }

        [Required]
        [MaxLength(100)]
        public string hasta_AdıSoyadı { get; set; }

        [MaxLength(50)]
        public string hasta_telefonNo { get; set; }

        [ForeignKey("Ilac")]
        public int? Ilac_id { get; set; }

        public virtual Ilac Ilac { get; set; }

        public virtual ICollection<Satıs> Satıss { get; set; }
    }
}
