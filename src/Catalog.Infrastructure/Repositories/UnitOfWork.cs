using Catalog.Application.Interfaces;
using Catalog.Infrastructure.Persistence;

namespace Catalog.Infrastructure.Repositories;

public class UnitOfWork : IUnitOfWork
{
    private readonly CatalogDbContext _context;
    private ICategoryRepository? _categories;
    private IProductRepository? _products;
    private ISettingRepository? _settings;
    private IBrandRepository? _brands;

    public UnitOfWork(CatalogDbContext context)
    {
        _context = context;
    }

    public ICategoryRepository Categories => _categories ??= new CategoryRepository(_context);
    public IProductRepository Products => _products ??= new ProductRepository(_context);
    public ISettingRepository Settings => _settings ??= new SettingRepository(_context);
    public IBrandRepository Brands => _brands ??= new BrandRepository(_context);

    public async Task<int> SaveChangesAsync(CancellationToken cancellationToken = default)
    {
        return await _context.SaveChangesAsync(cancellationToken);
    }

    public void Dispose()
    {
        _context.Dispose();
        GC.SuppressFinalize(this);
    }
}