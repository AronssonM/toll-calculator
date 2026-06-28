using System;

namespace TollFeeCalculator
{
    public class Diplomat : Vehicle
    {
        public Diplomat(string registrationNumber = "")
        {
            RegistrationNumber = registrationNumber;
        }

        public string VehicleType => "Diplomat";
        public string RegistrationNumber { get; }
        public bool IsTollFreeVehicle => true;
    }
}