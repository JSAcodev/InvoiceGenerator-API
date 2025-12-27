using System.ComponentModel.DataAnnotations;

namespace InvoiceGenerator.Models.Response
{
    public class TemplateResponse
    {
        public string id { get; set; }
        public required string name { get; set; }
        public required string pattern { get; set; }
        public string? description { get; set; } = string.Empty;
    }
}
