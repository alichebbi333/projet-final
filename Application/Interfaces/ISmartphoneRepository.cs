using Domain.Common;
using Domain.Entities;


namespace Application.Interfaces
{
    public interface ISmartphoneRepository : IGenericRepository<Smartphone>
    {
        Task<PagedList<Smartphone>> GetAllWithTypesAsync(int? pageNumber, int? pageSize, CancellationToken cancellationToken);
       
    }
}
