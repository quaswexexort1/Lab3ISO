using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;

namespace Kursa4API.Models
{

    public partial class KnigiVnalichii
    {
        [Key]
        public int Id { get; set; }

        public bool IsAvailable { get; set; }

        public string Nazvanie { get; set; } = null!;
    }
}
