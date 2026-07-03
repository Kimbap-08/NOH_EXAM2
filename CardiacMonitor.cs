using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace NOH_EXAM2
{
    public class CardiacMonitor : MedicalDevice 
    {

        public int AttachedSensorCount { get; set; }

        public CardiacMonitor(string deviceID, string deviceName, int batteryLife, int wardNumber, int attachedSensorCount) : base(deviceID, deviceName, batteryLife, wardNumber)
        {
            AttachedSensorCount = attachedSensorCount;
        }

        public override double CalculateSafetyRating()
        {
            return (BatteryLife * 0.85) + (AttachedSensorCount * 2.5);
        }



    }
}
