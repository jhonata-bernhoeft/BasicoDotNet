using Bernhoeft.GRT.ContractWeb.Domain.SqlServer.ContractStore.Entities;
using Bernhoeft.GRT.ContractWeb.Domain.SqlServer.ContractStore.Interfaces.Repositories;
using Bernhoeft.GRT.Core.Attributes;
using Bernhoeft.GRT.Core.EntityFramework.Domain.Interfaces;
using Bernhoeft.GRT.Core.EntityFramework.Infra;
using Bernhoeft.GRT.Core.Enums;
using Microsoft.EntityFrameworkCore;
using Microsoft.Extensions.DependencyInjection;

namespace Bernhoeft.GRT.ContractWeb.Infra.Persistence.SqlServer.ContractStore.Repositories
{
    [InjectService(Interface: typeof(IAvisoRepository))]
    public class AvisoRepository : Repository<AvisoEntity>, IAvisoRepository
    {
        private readonly IServiceProvider _serviceProvider;

        public AvisoRepository(IServiceProvider serviceProvider) : base(serviceProvider) => _serviceProvider = serviceProvider;

        public async Task CriarAsync(AvisoEntity entity, CancellationToken cancellationToken = default)
        {
            await AddAsync(entity, cancellationToken);
            await ((DbContext)Context).SaveChangesAsync(cancellationToken);
        }

        public async Task AtualizarAsync(AvisoEntity entity, CancellationToken cancellationToken = default)
        {
            Update(entity);
            await ((DbContext)Context).SaveChangesAsync(cancellationToken);
        }

        public Task<List<AvisoEntity>> ObterTodosAvisosAsync(TrackingBehavior tracking = TrackingBehavior.Default, CancellationToken cancellationToken = default)
        {
            var query = tracking is TrackingBehavior.NoTracking
            ? Set.AsNoTrackingWithIdentityResolution() : Set;
            
            return query
                .Where(x => x.Ativo)
                .ToListAsync(cancellationToken);
        }

        public Task<AvisoEntity> ObterPorIdAsync(int id, CancellationToken cancellationToken = default)
        {
            return Set.FirstOrDefaultAsync(a => a.Id == id, cancellationToken);
        }
    }
}
