using System;

namespace TollFeeCalculator
{
    public interface Vehicle
    {
        string VehicleType { get; }
        string RegistrationNumber { get; }
        bool IsTollFreeVehicle { get; }
    }
}