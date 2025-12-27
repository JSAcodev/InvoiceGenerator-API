using Domain.Entities;

namespace InvoiceGenerator.Data.Interfaces
{
    public interface IRepository
    {
        // Create a new invoice template
        Task NewTemplate(Template template);
        // Get all invoice templates
        Task<List<Template>> GetTemplates();
        // Get a specific invoice template by ID
        Task<Template> GetTemplateById(string id);
        // Reset the invoice number for a specific template
        Task<Invoice> ResetTemplate(Template template); // Output: Current Invoice => 0001
        // Generate the next invoice number for a specific template
        Task<Invoice> NextInvoice(string id); // Output: Current Invoice => 0001, Next Invoice => 0002
        Task<List<Invoice>> GetInvoices(); // Get all generated invoices
        Task<Invoice> GetInvoice(string invoice); 
    }
}
