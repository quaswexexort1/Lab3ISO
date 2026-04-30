using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;

namespace Kursa4API.Models
{

    public partial class KatalogKnig
    {
        public int IdKniga { get; set; }

        [Required]
        public string Author { get; set; } = null!;

        public int Year { get; set; }
        [Required]
        public string Publisher { get; set; } = null!;
        [Required]
        public string Title { get; set; } = null!;
        [Required]
        public string Genre { get; set; } = null!;

        public virtual ICollection<VidachaKnig> VidachaKnigs { get; set; } = new List<VidachaKnig>();
    }
}