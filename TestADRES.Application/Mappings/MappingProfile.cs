using AutoMapper;
using TestADRES.Application.Features.BusinessUnits.Queries.GetAllBusinessUnits;
using TestADRES.Application.Features.Requirements.Commands.CreateRequirement;
using TestADRES.Application.Features.RequirementStatuses.Queries.GetAllRequirementStatuses;
using TestADRES.Application.Features.Suppliers.Queries.GetAllSuppliers;
using TestADRES.Domain.Entities;

namespace TestADRES.Application.Mappings
{
    public class MappingProfile : Profile
    {
        public MappingProfile()
        {
            CreateMap<Suplidor, SuppliersVm>();
            CreateMap<UnidadNegocio, BusinessUnitsVm>();
            CreateMap<SuppliersVm, Suplidor>();
            CreateMap<BusinessUnitsVm, UnidadNegocio>();
            CreateMap<RequirementEstado, RequirementStatusesVm>();
            CreateMap<CreateRequirementCommand, Requiremento>();
        }
    }

}
