using System;

namespace TollFeeCalculator
{
    public class Foreign : Vehicle
    {
        public Foreign(string registrationNumber = "")
        {
            RegistrationNumber = registrationNumber;
        }

        public string VehicleType => "Foreign";
        public string RegistrationNumber { get; }
        public bool IsTollFreeVehicle => true;
    }
}