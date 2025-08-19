using TestADRES.Application.Contracts.Persistence;
using TestADRES.Domain.Entities;
using TestADRES.Infrastructure.Persistence;

namespace TestADRES.Infrastructure.Repositories
{
    public class HistoricalRequirementRepository : RepositoryBase<RequirementoHistorico>, IHistoricalRequirementRepository
    {
        public HistoricalRequirementRepository(TestDbContext context) : base(context)
        {
        }
    }
}