using Domain.Entities;
using InvoiceGenerator.Data.Interfaces;
using InvoiceGenerator.Models.Request;
using InvoiceGenerator.Models.Response;
using MapsterMapper;


namespace InvoiceGenerator.Services
{
    public class InvoiceService
    {
        private readonly IRepository _repository;
        private readonly IMapper _mapper;
        public InvoiceService(IRepository repository, IMapper mapper)
        {
            _repository = repository;
            _mapper = mapper;
        }

        public async Task CreateInvoiceTemplate(TemplateRequest request) // name, pattern, description
        {
            Template template = _mapper.Map<Template>(request);
            await _repository.NewTemplate(template);
        }
        public async Task<List<TemplateResponse>> GetAllTemplates()
        {
            List<Template> templates = await _repository.GetTemplates();
            return _mapper.Map<List<TemplateResponse>>(templates);
        }
        public async Task<List<InvoiceResponse>> GetInvoices()
        {
            List<Invoice> invoices = await _repository.GetInvoices();
            return _mapper.Map<List<InvoiceResponse>>(invoices);
        }
        public async Task<TemplateResponse> GetTemplateById(string id)
        {
            Template template = await _repository.GetTemplateById(id);
            return _mapper.Map<TemplateResponse>(template);
        }
        public async Task<InvoiceResponse> NextInvoice(InvoiceRequest request)
        {
            Invoice invoice = await _repository.NextInvoice(request.id);
            return _mapper.Map<InvoiceResponse>(invoice);
        }
        public async Task<InvoiceResponse> GetInvoice(string invoice)
        {
            Invoice InvoiceR = await _repository.GetInvoice(invoice);
            return _mapper.Map<InvoiceResponse>(InvoiceR);
        }
        public async Task<InvoiceResponse> ResetTemplate(InvoiceRequest request)
        {
            Template template = _mapper.Map<Template>(request);
            Invoice invoice = await _repository.ResetTemplate(template);
            return _mapper.Map<InvoiceResponse>(invoice);
        }
    }
}
