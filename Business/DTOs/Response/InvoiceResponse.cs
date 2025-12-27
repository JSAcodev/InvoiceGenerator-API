using System.Text.RegularExpressions;

namespace InvoiceGenerator.Models.Response
{
    public class InvoiceResponse
    {
        public string name { get; set; }
        public string invoiceNumber { get; set; }
        public string nextInvoice { get; set; }
        public string date { get; set; }
        public int currentValue { get; set; }
    }
}
