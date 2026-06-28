using System;

namespace TollFeeCalculator
{
    public class Motorbike : Vehicle
    {
        public Motorbike(string registrationNumber = "")
        {
            RegistrationNumber = registrationNumber;
        }

        public string VehicleType => "Motorbike";
        public string RegistrationNumber { get; }
        public bool IsTollFreeVehicle => true;
    }
}
