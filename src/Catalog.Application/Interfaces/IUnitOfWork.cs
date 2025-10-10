namespace Catalog.Application.Interfaces;

public interface IUnitOfWork : IDisposable
{
    ICategoryRepository Categories { get; }
    IProductRepository Products { get; }
    ISettingRepository Settings { get; }
    IBrandRepository Brands { get; }

    Task<int> SaveChangesAsync(CancellationToken cancellationToken = default);
}