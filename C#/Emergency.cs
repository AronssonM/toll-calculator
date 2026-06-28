using System;

namespace TollFeeCalculator
{
    public class Emergency : Vehicle
    {
        public Emergency(string registrationNumber = "")
        {
            RegistrationNumber = registrationNumber;
        }

        public string VehicleType => "Emergency";
        public string RegistrationNumber { get; }
        public bool IsTollFreeVehicle => true;
    }
}