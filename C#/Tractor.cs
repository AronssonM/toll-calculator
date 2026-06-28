using System;

namespace TollFeeCalculator
{
    public class Tractor : Vehicle
    {
        public Tractor(string registrationNumber = "")
        {
            RegistrationNumber = registrationNumber;
        }

        public string VehicleType => "Tractor";
        public string RegistrationNumber { get; }
        public bool IsTollFreeVehicle => true;
    }
}