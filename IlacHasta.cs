using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Eczane_Otomasyon
{
    [Table("IlacHasta_Tablosu")]

    internal class IlacHasta
    {
        [Key]
        public int IlacHasta_id { get; set; }

        [ForeignKey("Hasta")]
        public int Hasta_id { get; set; }

        [ForeignKey("Ilac")]
        public int Ilac_id { get; set; }

        public virtual Hasta Hasta { get; set; }
        public virtual Ilac Ilac { get; set; }
    }
}
