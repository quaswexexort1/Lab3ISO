using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;

namespace Kursa4API.Models
{

    public partial class AbonimentnieKartochki
    {
        [Key]
        public int Id { get; set; }
        public int ChitatelId { get; set; }
        public string Surname { get; set; }
        public DateTime? DataAbonimenta { get; set; }
        public DateTime? DataVozvrataAbonimenta { get; set; }

        public virtual Chitateli Chitatel { get; set; }
    }
}