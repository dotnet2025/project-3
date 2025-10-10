using AutoMapper;
using Catalog.Application.DTOs.Categories;
using Catalog.Application.Interfaces;
using Catalog.Application.Services;
using Catalog.Domain.Entities;
using Moq;
using Xunit;

namespace Catalog.Application.Tests.Services;

public class CategoryServiceTests
{
    private readonly Mock<IUnitOfWork> _unitOfWorkMock;
    private readonly Mock<IMapper> _mapperMock;
    private readonly CategoryService _sut;

    public CategoryServiceTests()
    {
        _unitOfWorkMock = new Mock<IUnitOfWork>();
        _mapperMock = new Mock<IMapper>();

        var categoryRepositoryMock = new Mock<ICategoryRepository>();
        _unitOfWorkMock.Setup(uow => uow.Categories).Returns(categoryRepositoryMock.Object);

        _sut = new CategoryService(_unitOfWorkMock.Object, _mapperMock.Object);
    }

    [Fact]
    public async Task CreateCategoryAsync_Should_Create_And_Save_Category()
    {
        // Arrange
        var createDto = new CreateCategoryDto { Name = "New Category", Slug = "new-category" };
        var categoryEntity = new Category { Id = Guid.NewGuid(), Name = "New Category", Slug = "new-category" };
        var categoryDto = new CategoryDto { Id = categoryEntity.Id, Name = "New Category", Slug = "new-category" };

        _mapperMock.Setup(m => m.Map<Category>(createDto)).Returns(categoryEntity);
        _mapperMock.Setup(m => m.Map<CategoryDto>(categoryEntity)).Returns(categoryDto);

        _unitOfWorkMock.Setup(uow => uow.Categories.AddAsync(It.IsAny<Category>())).Returns(Task.CompletedTask);
        _unitOfWorkMock.Setup(uow => uow.SaveChangesAsync(It.IsAny<CancellationToken>())).ReturnsAsync(1);

        // Act
        var result = await _sut.CreateCategoryAsync(createDto);

        // Assert
        Assert.NotNull(result);
        Assert.Equal(categoryDto.Id, result.Id);
        _mapperMock.Verify(m => m.Map<Category>(createDto), Times.Once);
        _unitOfWorkMock.Verify(uow => uow.Categories.AddAsync(categoryEntity), Times.Once);
        _unitOfWorkMock.Verify(uow => uow.SaveChangesAsync(It.IsAny<CancellationToken>()), Times.Once);
        _mapperMock.Verify(m => m.Map<CategoryDto>(categoryEntity), Times.Once);
    }

    [Fact]
    public async Task GetCategoryByIdAsync_Should_Return_Category_When_Found()
    {
        // Arrange
        var categoryId = Guid.NewGuid();
        var categoryEntity = new Category { Id = categoryId, Name = "Test Category", Slug = "test-category" };
        var categoryDto = new CategoryDto { Id = categoryId, Name = "Test Category", Slug = "test-category" };

        _unitOfWorkMock.Setup(uow => uow.Categories.GetByIdAsync(categoryId)).ReturnsAsync(categoryEntity);
        _mapperMock.Setup(m => m.Map<CategoryDto>(categoryEntity)).Returns(categoryDto);

        // Act
        var result = await _sut.GetCategoryByIdAsync(categoryId);

        // Assert
        Assert.NotNull(result);
        Assert.Equal(categoryId, result.Id);
    }

    [Fact]
    public async Task GetCategoryByIdAsync_Should_Return_Null_When_Not_Found()
    {
        // Arrange
        var categoryId = Guid.NewGuid();
        _unitOfWorkMock.Setup(uow => uow.Categories.GetByIdAsync(categoryId)).ReturnsAsync((Category?)null);

        // Act
        var result = await _sut.GetCategoryByIdAsync(categoryId);

        // Assert
        Assert.Null(result);
    }
}