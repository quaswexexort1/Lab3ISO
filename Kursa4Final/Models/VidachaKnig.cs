using System;
using System.Collections.Generic;
using System.Text.Json.Serialization;

namespace Kursa4API.Models
{

    public partial class VidachaKnig
    {
        public int Id { get; set; }
        public string Nazvanie { get; set; }

        public DateTime DataVidachi { get; set; }
        public DateTime DataVozvrata { get; set; }

        public int IdKniga { get; set; }
    }
}