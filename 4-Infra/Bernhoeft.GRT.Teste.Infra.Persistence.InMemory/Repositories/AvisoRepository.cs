using System.Linq;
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
        public Task<AvisoEntity> ObterAvisosPorIdAsync(int id, TrackingBehavior tracking = TrackingBehavior.Default, CancellationToken cancellationToken = default)
        {
            var query = tracking is TrackingBehavior.NoTracking ? Set.AsNoTrackingWithIdentityResolution() : Set;
            return query.FirstOrDefaultAsync(a => a.Id == id && a.Ativo, cancellationToken);
        }
        public async Task<AvisoEntity> DeletarAvisosPorIdAsync(int id, CancellationToken cancellationToken = default)
        {
            var aviso = await ObterAvisosPorIdAsync(id, TrackingBehavior.Default, cancellationToken);

            if (aviso != null)
            {
                aviso.Ativo = false;
                aviso.DataAtualizacao = DateTime.UtcNow;
                Set.Update(aviso);
                await Context.SaveChangesAsync(cancellationToken);
            }
            return aviso;
        }
    }
}