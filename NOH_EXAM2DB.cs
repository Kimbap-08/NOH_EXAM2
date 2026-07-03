using Microsoft.Data.SqlClient;
using System.Data;
using System.Windows.Forms;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace NOH_EXAM2
{
    public class NOH_EXAM2DB
    {

        private readonly string connectionString =
           @"Data Source=(localdb)\MSSQLLocalDB;Initial Catalog=NOH_EXAM2DB;Integrated Security=True;Connect Timeout=30;Encrypt=False;Trust Server Certificate=False;Application Intent=ReadWrite;Multi Subnet Failover=False;";

        public void RegisterDevice(string deviceID, string deviceName, int batteryLife, int wardNumber, string deviceType, string specialAttribute)
        {
            SqlConnection connection = new SqlConnection(connectionString);

            try
            {
                connection.Open();

                string query = @"INSERT INTO MedicalDevices
                        (DeviceID, DeviceName, BatteryLife, WardNumber, DeviceType, SpecialAttribute)
                        VALUES
                        (@DeviceID, @DeviceName, @BatteryLife, @WardNumber, @DeviceType, @SpecialAttribute)";

                SqlCommand command = new SqlCommand(query, connection);

                command.Parameters.AddWithValue("@DeviceID", deviceID);
                command.Parameters.AddWithValue("@DeviceName", deviceName);
                command.Parameters.AddWithValue("@BatteryLife", batteryLife);
                command.Parameters.AddWithValue("@WardNumber", wardNumber);
                command.Parameters.AddWithValue("@DeviceType", deviceType);
                command.Parameters.AddWithValue("@SpecialAttribute", specialAttribute);

                command.ExecuteNonQuery();
            }
            catch (Exception ex)
            {
                MessageBox.Show("Error: " + ex.Message);
            }
            finally
            {
                if (connection.State == ConnectionState.Open)
                    connection.Close();
            }
        }

        public DataTable ViewDevices()
        {
            SqlConnection connection = new SqlConnection(connectionString);
            DataTable dt = new DataTable();

            try
            {
                connection.Open();

                string query = "SELECT * FROM MedicalDevices";

                SqlDataAdapter adapter = new SqlDataAdapter(query, connection);

                adapter.Fill(dt);
            }
            catch (Exception ex)
            {
                MessageBox.Show("Error: " + ex.Message);
            }
            finally
            {
                if (connection.State == ConnectionState.Open)
                    connection.Close();
            }

            return dt;
        }

        public void RemoveDevice(string deviceID)
        {
            SqlConnection connection = new SqlConnection(connectionString);

            try
            {
                connection.Open();

                string query = "DELETE FROM MedicalDevices WHERE DeviceID = @DeviceID";

                SqlCommand command = new SqlCommand(query, connection);

                command.Parameters.AddWithValue("@DeviceID", deviceID);

                command.ExecuteNonQuery();
            }
            catch (Exception ex)
            {
                MessageBox.Show("Error: " + ex.Message);
            }
            finally
            {
                if (connection.State == ConnectionState.Open)
                    connection.Close();
            }
        }
    }
}
