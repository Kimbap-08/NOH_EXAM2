using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace NOH_EXAM2
{
    public abstract class MedicalDevice
    {

        private string deviceID;
        private int batteryLife;

        
        protected string deviceName;

        
        public string DeviceID
        {
            get { return deviceID; }
            set { deviceID = value; }
        }

        public string DeviceName
        {
            get { return deviceName; }
            set { deviceName = value; }
        }

        public int BatteryLife
        {
            get { return batteryLife; }
            set { batteryLife = value; }
        }

        public int WardNumber { get; set; }

       
        public MedicalDevice(string deviceID, string deviceName, int batteryLife, int wardNumber)
        {
            DeviceID = deviceID;
            DeviceName = deviceName;
            BatteryLife = batteryLife;
            WardNumber = wardNumber;
        }

       
        public abstract double CalculateSafetyRating();




    }
}
