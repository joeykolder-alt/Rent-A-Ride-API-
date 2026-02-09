using FluentValidation;
using RentARide.Application.DTOs.Vehicle;

namespace RentARide.Application.Validators;

public class CreateVehicleDtoValidator : AbstractValidator<CreateVehicleDto>
{
    public CreateVehicleDtoValidator()
    {
        RuleFor(x => x.Model).NotEmpty().MaximumLength(200);
        RuleFor(x => x.Year).InclusiveBetween(1900, 2100);
        RuleFor(x => x.LicensePlate).NotEmpty().MaximumLength(20);
        RuleFor(x => x.DailyPrice).GreaterThan(0);
        RuleFor(x => x.VehicleTypeId).NotEmpty();
    }
}
