using Domain.Entities;
using InvoiceGenerator.Data.Interfaces;
using Microsoft.Extensions.Logging;
using System.Collections.Concurrent;
using System.Text.Json;

namespace InvoiceGenerator.Data
{
    public class JsonRepository : IRepository
    {
        private readonly string _newTemplateFilePath = "Storage/Templates_Invoices.json";
        private readonly string _dataFilePath = "Storage/Invoices.json";
        private static readonly ConcurrentDictionary<string, SemaphoreSlim> _locks = new();
        private readonly ILogger<JsonRepository> _logger;
        private SemaphoreSlim GetLock(string pattern) =>
            _locks.GetOrAdd(pattern, _ => new SemaphoreSlim(1, 1));
        public JsonRepository(ILogger<JsonRepository> logger)
        {
            _logger = logger;
        }
        public async Task NewTemplate(Template template)
        {
            var patternLock = GetLock(template.pattern + template.name);
            await patternLock.WaitAsync();
            try
            {
                _logger.LogInformation("Creating new template: {TemplateName} with pattern: {TemplatePattern}", template.name, template.pattern);
                // Save in Templates_Invoices.json
                var templates = await GetTemplates();
                templates.Add(new Template
                {
                    id = Guid.NewGuid().ToString(),
                    name = template.name,
                    pattern = template.pattern,
                    description = template.description
                });
                await File.WriteAllTextAsync(_newTemplateFilePath, JsonSerializer.Serialize(templates, new JsonSerializerOptions { WriteIndented = true }));
                _logger.LogInformation("Template created successfully: {TemplateName}", template.name);
            }
            finally
            {
                patternLock.Release();
            }
        }

        public async Task<Template> GetTemplateById(string id)
        {
            existFile(_newTemplateFilePath);
            string json = await File.ReadAllTextAsync(_newTemplateFilePath);
            var templates = JsonSerializer.Deserialize<List<Template>>(json) ?? new List<Template>();
            var templateById = templates.FirstOrDefault(t => t.id == id);
            if (templateById == null)
            {
                throw new KeyNotFoundException("Template not found");
            }
            return templateById;
        }

        public async Task<List<Template>> GetTemplates()
        {
            existFile(_newTemplateFilePath);
            string json = await File.ReadAllTextAsync(_newTemplateFilePath);
            var templates = JsonSerializer.Deserialize<List<Template>>(json);
            if (templates == null)
            {
                throw new KeyNotFoundException("No templates found");
            }
            return templates;
        }

        public async Task<List<Invoice>> GetInvoices()
        {
            existFile(_dataFilePath);
            string json = await File.ReadAllTextAsync(_dataFilePath);
            var invoices = JsonSerializer.Deserialize<List<Invoice>>(json);
            if (invoices == null)
            {
                throw new KeyNotFoundException("No invoices found");
            }
            return invoices;
        }

        private async Task<Invoice> GetLastInvoice(string name, string? pattern)
        {
            existFile(_dataFilePath);
            var invoices = await GetInvoices();
            var lastInvoice = invoices
                                        .Where(x => x.name == name)
                                        .OrderByDescending(x => x.date)
                                        .FirstOrDefault();
            if (lastInvoice == null && pattern != null)
            {
                lastInvoice = new Invoice(pattern, 0);
            }
            return lastInvoice;
        }

        public async Task<Invoice> NextInvoice(string id)
        {
            var _lock = GetLock(id);
            await _lock.WaitAsync();
            try
            {
                var templates = await GetTemplates();
                var templateById = templates.FirstOrDefault(t => t.id == id);
                _logger.LogInformation("Generating next invoice for template ID: {TemplateId}", id);
                if (templateById != null)
                {
                    var invoices = await GetInvoices();
                    var lastInvoice = invoices
                                        .Where(x => x.name == templateById.name)
                                        .OrderByDescending(x => x.date)
                                        .FirstOrDefault();
                    if (lastInvoice == null)
                    {
                        lastInvoice = new Invoice(templateById.pattern, 0);
                    }
                    Invoice nextInv = new Invoice(templateById.pattern, lastInvoice.currentValue + 1);
                    nextInv.name = templateById.name;
                    invoices.Add(nextInv);
                    // Save updated invoices list
                    await File.WriteAllTextAsync(_dataFilePath, JsonSerializer.Serialize(invoices, new JsonSerializerOptions { WriteIndented = true }));
                    _logger.LogInformation("Next invoice generated: {InvoiceNumber} for template ID: {TemplateId}", nextInv.invoiceNumber, id);
                    return nextInv;
                }
                else
                {
                    throw new KeyNotFoundException("Template not found");
                }
            }
            finally
            {
                _lock.Release(); // Release the lock
            }
        }

        public async Task<Invoice> GetInvoice(string invoice)
        {
            existFile(_dataFilePath);
            var lastInvoice = await GetLastInvoice(invoice, null);
            if (invoice != null)
            {
                return lastInvoice;
            }
            else
            {
                throw new KeyNotFoundException("Invoice not found");
            }
        }

        public async Task<Invoice> ResetTemplate(Template template)
        {
            var templates = await GetTemplates();
            var templateById = templates.FirstOrDefault(t => t.id == template.id);
            if (templateById != null)
            {

                var lastInvoice = await GetLastInvoice(templateById.name, templateById.pattern);
                Invoice restartInv = new Invoice(templateById.pattern, 0);
                restartInv.name = templateById.name;
                var invoices = await GetInvoices();
                invoices.Add(restartInv);
                await File.WriteAllTextAsync(_dataFilePath, JsonSerializer.Serialize(invoices, new JsonSerializerOptions { WriteIndented = true }));
                return restartInv;
            }
            else
            {
                throw new KeyNotFoundException("Template not found");
            }
        }

        private void existFile(string path)
        {
            var directory = Path.GetDirectoryName(path);
            if (!string.IsNullOrEmpty(directory) && !Directory.Exists(directory))
            {
                Directory.CreateDirectory(directory);
            }
            if (!File.Exists(path))
            {
                File.WriteAllText(path, "[]");
            }
        }
    }
}
