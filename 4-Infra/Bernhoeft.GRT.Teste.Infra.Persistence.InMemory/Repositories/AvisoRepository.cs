using Bernhoeft.GRT.ContractWeb.Domain.SqlServer.ContractStore.Entities;
using Bernhoeft.GRT.ContractWeb.Domain.SqlServer.ContractStore.Interfaces.Repositories;
using Bernhoeft.GRT.Core.Attributes;
using Bernhoeft.GRT.Core.EntityFramework.Infra;
using Bernhoeft.GRT.Core.Enums;
using Microsoft.EntityFrameworkCore;

namespace Bernhoeft.GRT.ContractWeb.Infra.Persistence.SqlServer.ContractStore.Repositories
{
    [InjectService(Interface: typeof(IAvisoRepository))]
    public class AvisoRepository : Repository<AvisoEntity>, IAvisoRepository
    {
        public AvisoRepository(IServiceProvider serviceProvider) : base(serviceProvider)
        {
        }

        public Task<List<AvisoEntity>> ObterTodosAvisosAsync(TrackingBehavior tracking = TrackingBehavior.Default, CancellationToken cancellationToken = default)
        {
            var query = tracking is TrackingBehavior.NoTracking ? Set.AsNoTrackingWithIdentityResolution() : Set;
            return query.ToListAsync(cancellationToken);
        }

        public Task<AvisoEntity?> ObterPorIdAsync(int id, TrackingBehavior tracking = TrackingBehavior.Default, CancellationToken cancellationToken = default)
        {
            var query = tracking is TrackingBehavior.NoTracking ? Set.AsNoTrackingWithIdentityResolution() : Set;
            return query.FirstOrDefaultAsync(x => x.Id == id, cancellationToken);
        }

        public Task<List<AvisoEntity>> ObterAvisosInativosAsync(CancellationToken cancellationToken = default)
        {
            return Set.AsNoTracking()
                      .IgnoreQueryFilters()
                      .Where(x => !x.Ativo)
                      .ToListAsync(cancellationToken);
        }

        public Task<AvisoEntity?> ObterPorIdIgnorandoFiltrosAsync(int id, CancellationToken cancellationToken = default)
        {
            return Set.IgnoreQueryFilters()
                      .FirstOrDefaultAsync(x => x.Id == id, cancellationToken);
        }
    }
}