using Catalog.Application.DTOs.Settings;
using Catalog.Domain.Enums;
using FluentValidation;

namespace Catalog.Application.Validators.Settings;

public class UpsertSettingDtoValidator : AbstractValidator<UpsertSettingDto>
{
    public UpsertSettingDtoValidator()
    {
        RuleFor(x => x.Value)
            .NotEmpty().WithMessage("Setting value is required.");

        RuleFor(x => x.ValueType)
            .IsInEnum().WithMessage("A valid value type is required.");

        When(x => x.ValueType == SettingValueType.Number, () =>
        {
            RuleFor(x => x.Value)
                .Must(BeAValidNumber)
                .WithMessage("Value must be a valid number.");
        });

        When(x => x.ValueType == SettingValueType.Bool, () =>
        {
            RuleFor(x => x.Value)
                .Must(BeAValidBoolean)
                .WithMessage("Value must be a valid boolean ('true' or 'false').");
        });
    }

    private bool BeAValidNumber(string value)
    {
        return decimal.TryParse(value, out _);
    }

    private bool BeAValidBoolean(string value)
    {
        return bool.TryParse(value, out _);
    }
}