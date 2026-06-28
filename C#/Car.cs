using System;

namespace TollFeeCalculator
{
    public class Car : Vehicle
    {
        public Car(string registrationNumber = "")
        {
            RegistrationNumber = registrationNumber;
        }

        public string VehicleType => "Car";
        public string RegistrationNumber { get; }
        public bool IsTollFreeVehicle => false;
    }
}