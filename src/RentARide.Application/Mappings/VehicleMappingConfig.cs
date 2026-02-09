using Mapster;
using RentARide.Application.DTOs.Vehicle;
using RentARide.Domain.Entities;
using RentARide.Domain.Enums;

namespace RentARide.Application.Mappings;

public class VehicleMappingConfig : IRegister
{
    public void Register(TypeAdapterConfig config)
    {
        config.NewConfig<VehicleType, VehicleTypeDto>();
        config.NewConfig<Vehicle, VehicleDto>()
            .Map(d => d.Status, s => s.Status.ToString())
            .Map(d => d.VehicleType, s => s.VehicleType);
    }
}
