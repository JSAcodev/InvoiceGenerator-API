using System.ComponentModel.DataAnnotations;

namespace InvoiceGenerator.Models.Request
{
    public class InvoiceRequest
    {
        [Required(ErrorMessage = "Invoice is required.")]
        public required string id { get; set; }
    }
}
