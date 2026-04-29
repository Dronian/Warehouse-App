using FluentValidation;

namespace Warehouse.Application.Features.Items.Commands.CreateWarehouseItem;

public sealed class CreateWarehouseItemCommandValidator : AbstractValidator<CreateWarehouseItemCommand>
{
    public CreateWarehouseItemCommandValidator()
    {
        RuleFor(x => x.Name)
            .NotEmpty().WithMessage("Название обязательно")
            .MaximumLength(200).WithMessage("Название не более 200 символов");

        RuleFor(x => x.Sku)
            .NotEmpty().WithMessage("Артикул обязателен")
            .MaximumLength(50).WithMessage("Артикул не более 50 символов");

        RuleFor(x => x.UnitCode)
            .NotEmpty().WithMessage("Единица измерения обязательна");

        RuleFor(x => x.Price)
            .GreaterThan(0).WithMessage("Цена должна быть больше нуля");
    }
}
