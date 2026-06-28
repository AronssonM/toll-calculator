using System;

namespace TollFeeCalculator
{
    public class Military : Vehicle
    {
        public Military(string registrationNumber = "")
        {
            RegistrationNumber = registrationNumber;
        }

        public string VehicleType => "Military";
        public string RegistrationNumber { get; }
        public bool IsTollFreeVehicle => true;
    }
}