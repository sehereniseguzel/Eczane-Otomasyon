using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;
using System.Data.Entity;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Eczane_Otomasyon
{
    [Table("Satıs_Tablosu")]
    internal class Satıs
    {
        [Key]
        public int satıs_id { get; set; }

        [ForeignKey("Hasta")]
        public int hasta_id { get; set; }

        [ForeignKey("Ilac")]
        public int ilac_id { get; set; }

        [Required]
        public int adet { get; set; }

        [Required]
        public decimal toplam_tutar { get; set; }

        [Required]
        public DateTime tarih { get; set; }

        [Required]
        public decimal fiyat { get; set; }

        public virtual Hasta Hasta { get; set; }

        public virtual Ilac Ilac { get; set; }
    }
}
