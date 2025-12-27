using Domain.Entities;
using InvoiceGenerator.Models.Request;
using InvoiceGenerator.Models.Response;
using Mapster;

namespace Business.Mappings
{
    public class MappingConfig
    {
        public static void Configure()
        {
            // Request to Entity
            TypeAdapterConfig<TemplateRequest, Template>.NewConfig();
            TypeAdapterConfig<InvoiceRequest, Template>.NewConfig();
            // Entity to Response
            TypeAdapterConfig<Template, TemplateResponse>.NewConfig();
            TypeAdapterConfig<Invoice, InvoiceResponse>.NewConfig();

        }
    }
}
