using Catalog.Application.DTOs.Categories;
using Catalog.Application.Validators.Categories;
using FluentValidation.TestHelper;
using Xunit;

namespace Catalog.Application.Tests.Validators.Categories;

public class CreateCategoryDtoValidatorTests
{
    private readonly CreateCategoryDtoValidator _validator = new();

    [Fact]
    public void Should_Have_Error_When_Name_Is_Null_Or_Empty()
    {
        var model = new CreateCategoryDto { Name = "", Slug = "test-slug" };
        var result = _validator.TestValidate(model);
        result.ShouldHaveValidationErrorFor(x => x.Name);
    }

    [Theory]
    [InlineData("a")]
    [InlineData("ab")]
    public void Should_Have_Error_When_Name_Is_Too_Short(string invalidName)
    {
        var model = new CreateCategoryDto { Name = invalidName, Slug = "test-slug" };
        var result = _validator.TestValidate(model);
        result.ShouldHaveValidationErrorFor(x => x.Name);
    }

    [Fact]
    public void Should_Have_Error_When_Slug_Is_Invalid()
    {
        var model = new CreateCategoryDto { Name = "Test Category", Slug = "Invalid Slug With Spaces" };
        var result = _validator.TestValidate(model);
        result.ShouldHaveValidationErrorFor(x => x.Slug);
    }

    [Fact]
    public void Should_Have_Error_When_DisplayOrder_Is_Negative()
    {
        var model = new CreateCategoryDto { Name = "Test Category", Slug = "test-slug", DisplayOrder = -1 };
        var result = _validator.TestValidate(model);
        result.ShouldHaveValidationErrorFor(x => x.DisplayOrder);
    }

    [Fact]
    public void Should_Not_Have_Error_When_Dto_Is_Valid()
    {
        var model = new CreateCategoryDto
        {
            Name = "Valid Category",
            Slug = "valid-category-slug",
            Description = "A valid description.",
            DisplayOrder = 1,
            IsActive = true
        };
        var result = _validator.TestValidate(model);
        result.ShouldNotHaveAnyValidationErrors();
    }
}