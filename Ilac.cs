using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;

namespace Eczane_Otomasyon
{
    [Table("Ilac_Tablosu")]
    internal class Ilac
    {
        [Key]
        [DatabaseGenerated(DatabaseGeneratedOption.Identity)]
        public int ilac_id { get; set; }

        [Required]
        [MaxLength(100)]
        public string ilac_adı { get; set; }

        [Required]
        [MaxLength(50)]
        public string barkod_no { get; set; }

        [Required]
        public decimal fiyat { get; set; }

        public virtual ICollection<Satıs> Satıss { get; set; }


    }
}
