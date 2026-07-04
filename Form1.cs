namespace NOH_EXAM2
{
    public partial class Form1 : Form
    {

        private ClinicDevicesDB db = new ClinicDevicesDB();

        public Form1()
        {
            InitializeComponent();
        }

        private void btnRegister_Click(object sender, EventArgs e)
        {
            try
            {
                MedicalDevice device;

                string deviceID = txtDeviceID.Text;
                string deviceName = txtDeviceName.Text;
                int batteryLife = (int)nudBatteryLife.Value;
                int wardNumber = (int)nudWardNumber.Value;
                string deviceType = cmbDeviceType.Text;
                string specialAttribute;

                if (deviceType == "Cardiac Monitor")
                {
                    int attachedSensorCount = (int)nudSpecialAttribute.Value;

                    device = new CardiacMonitor(
                        deviceID,
                        deviceName,
                        batteryLife,
                        wardNumber,
                        attachedSensorCount);

                    specialAttribute = attachedSensorCount.ToString();
                }
                else if (deviceType == "Oxygen Regulator")
                {
                    double flowRateLiters = (double)nudSpecialAttribute.Value;

                    device = new OxygenRegulator(
                        deviceID,
                        deviceName,
                        batteryLife,
                        wardNumber,
                        flowRateLiters);

                    specialAttribute = flowRateLiters.ToString();
                }
                else
                {
                    MessageBox.Show("Please select a device type.");
                    return;
                }

                double safetyRating = device.CalculateSafetyRating();

                db.RegisterDevice(
                    deviceID,
                    deviceName,
                    batteryLife,
                    wardNumber,
                    deviceType,
                    specialAttribute);

                MessageBox.Show(
                    $"Device registered successfully!\n\nSafety Rating: {safetyRating:F2}");

                ClearInputs();
            }
            catch (Exception ex)
            {
                MessageBox.Show(ex.Message);
            }
        }

        private void ClearInputs()
        {
            txtDeviceID.Clear();
            txtDeviceName.Clear();

            nudBatteryLife.Value = nudBatteryLife.Minimum;
            nudWardNumber.Value = nudWardNumber.Minimum;
            nudSpecialAttribute.Value = nudSpecialAttribute.Minimum;

            cmbDeviceType.SelectedIndex = -1;

            txtDeviceID.Focus();
        }

        private void btnView_Click(object sender, EventArgs e)
        {
            dgvDevices.DataSource = db.ViewDevices();
        }

        private void btnRemove_Click(object sender, EventArgs e)
        {
            if (string.IsNullOrWhiteSpace(txtDeviceID.Text))
            {
                MessageBox.Show("Please enter the Device ID to remove.");
                return;
            }

            DialogResult result = MessageBox.Show(
                "Are you sure you want to remove this device?",
                "Confirm Delete",
                MessageBoxButtons.YesNo,
                MessageBoxIcon.Question);

            if (result == DialogResult.Yes)
            {
                db.RemoveDevice(txtDeviceID.Text);

                MessageBox.Show("Device removed successfully.");

                dgvDevices.DataSource = db.ViewDevices();

                ClearInputs();
            }
        }
    }
}
