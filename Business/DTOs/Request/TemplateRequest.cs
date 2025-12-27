using System.ComponentModel.DataAnnotations;

namespace InvoiceGenerator.Models.Request
{
    public class TemplateRequest
    {
        public string? id { get; set; }
        [Required(ErrorMessage = "Name is required.")]
        public required string name { get; set; }
        [Required(ErrorMessage = "Pattern is required.")]
        [MinLength(5, ErrorMessage = "The pattern must have at least 5 characters.")]
        public required string pattern { get; set; }
        public string? description { get; set; } = string.Empty;
    }
}

