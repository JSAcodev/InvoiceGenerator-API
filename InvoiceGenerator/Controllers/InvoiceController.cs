using InvoiceGenerator.Models.Request;
using InvoiceGenerator.Services;
using Microsoft.AspNetCore.Mvc;

namespace InvoiceGenerator.Controllers
{
    [ApiController]
    [Route("invoice")]
    public class InvoiceController : ControllerBase
    {
        private readonly InvoiceService _invoiceService;
        public InvoiceController(InvoiceService invoiceService)
        {
            _invoiceService = invoiceService;
        }

        [HttpPost]
        [Route("newtemplate")]
        public async Task<IActionResult> NewTemplate([FromBody] TemplateRequest request)
        {
            await _invoiceService.CreateInvoiceTemplate(request);
            return Ok();
        }
        [HttpGet]
        [Route("templates")]
        public async Task<IActionResult> GetTemplates()
        {
            var templates = await _invoiceService.GetAllTemplates();
            return Ok(templates);
        }
        [HttpGet]
        [Route("invoices")]
        public async Task<IActionResult> GetInvoices()
        {
            var invoices = await _invoiceService.GetInvoices();
            return Ok(invoices);
        }
        [HttpGet]
        [Route("template")]
        public async Task<IActionResult> GetTemplateById([FromBody] TemplateRequest request)
        {
            var template = await _invoiceService.GetTemplateById(request.id);
            return Ok(template);
        }
        [HttpPost]
        [Route("nextinvoice")]
        public async Task<IActionResult> NextInvoice([FromBody] InvoiceRequest request)
        {
            var invoice = await _invoiceService.NextInvoice(request);
            return CreatedAtAction(nameof(NextInvoice), invoice);
        }
        [HttpGet]
        [Route("invoice/{name}")]
        public async Task<IActionResult> GetInvoice([FromRoute] string name)
        {
            var invoice = await _invoiceService.GetInvoice(name);
            return Ok(invoice);
        }
        [HttpPost]
        [Route("resettemplate")]
        public async Task<IActionResult> ResetTemplate([FromBody] InvoiceRequest request)
        {
            var invoice = await _invoiceService.ResetTemplate(request);
            return Ok(invoice);
        }
    }
}
