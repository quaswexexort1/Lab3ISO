using System;
using System.Collections.Generic;

namespace Kursa4API.Models
{

    public partial class Ekzemplyari
    {
        public int IdKniga { get; set; }

        public string Kolichestvo { get; set; } = null!;

        public string Nazvanie { get; set; } = null!;
    }
}