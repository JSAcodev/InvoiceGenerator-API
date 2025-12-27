using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.Text;

namespace Domain.Entities
{
    public class Template
    {
        public string id { get; set; }
        public string name { get; set; } = string.Empty;
        public string pattern { get; set; } = string.Empty;
        public string? description { get; set; } = string.Empty;
    }
}
