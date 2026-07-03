using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace NOH_EXAM2
{
    public class OxygenRegulator : MedicalDevice
    {

        public double FlowRateLiters { get; set; }

        public OxygenRegulator(string deviceID, string deviceName, int batteryLife, int wardNumber, double flowRateLiters) : base(deviceID, deviceName, batteryLife, wardNumber)
        {
            FlowRateLiters = flowRateLiters;
        }

        public override double CalculateSafetyRating()
        {
            return (BatteryLife * 0.95) - (FlowRateLiters * 1.2);
        }



    }
}
