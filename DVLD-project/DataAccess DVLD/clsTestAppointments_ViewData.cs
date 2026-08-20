using System;
using System.Collections.Generic;
using System.Data.SqlClient;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace DataAccess_DVLD
{
    public class clsTestAppointments_ViewData
    {

        public static bool FindAppointmentTest(int TestAppointmentID,
         ref int LocalDrivingLicenseApplicationID,
         ref string TestTypeTitle,
         ref string ClassName,
         ref DateTime AppointmentDate,
         ref bool IsLocked,
         ref float PaidFees,
         ref string FullName)
        {
            bool Found = false;

            SqlConnection connection = new SqlConnection(clsDataAccessSettings.ConnectionString);

            string Quarry = @"SELECT TestAppointmentID, LocalDrivingLicenseApplicationID, TestTypeTitle, ClassName, AppointmentDate, IsLocked, PaidFees, FullName
                              FROM TestAppointments_View
                              WHERE TestAppointmentID = @TestAppointmentID;";

            SqlCommand command = new SqlCommand(Quarry, connection);
            command.Parameters.AddWithValue("@TestAppointmentID", TestAppointmentID);

            try
            {
                connection.Open();
                SqlDataReader reader = command.ExecuteReader();

                if (reader.Read())
                {
                    LocalDrivingLicenseApplicationID = Convert.ToInt32(reader["LocalDrivingLicenseApplicationID"]);
                    TestTypeTitle = reader["TestTypeTitle"].ToString();
                    ClassName = reader["ClassName"].ToString();
                    AppointmentDate = Convert.ToDateTime(reader["AppointmentDate"]);
                    IsLocked = Convert.ToBoolean(reader["IsLocked"]);
                    PaidFees = Convert.ToSingle(reader["PaidFees"]);
                    FullName = reader["FullName"].ToString();
                    Found = true;
                }

                reader.Close();
            }
            catch (Exception)
            {
               
            }
            finally
            {
                connection.Close();
            }

            return Found;
        }


        public static bool FindAppointmentTestByLocalID(int LocalDrivingLicenseApplicationID,
    ref int TestAppointmentID,
    ref string TestTypeTitle,
    ref string ClassName,
    ref DateTime AppointmentDate,
    ref bool IsLocked,
    ref float PaidFees,
    ref string FullName)
        {
            bool Found = false;

            SqlConnection connection = new SqlConnection(clsDataAccessSettings.ConnectionString);

            string Quarry = @"SELECT TestAppointmentID, LocalDrivingLicenseApplicationID, TestTypeTitle, ClassName, AppointmentDate, IsLocked, PaidFees, FullName
                              FROM TestAppointments_View
                              WHERE LocalDrivingLicenseApplicationID = @LocalDrivingLicenseApplicationID;";

            SqlCommand command = new SqlCommand(Quarry, connection);
            command.Parameters.AddWithValue("@LocalDrivingLicenseApplicationID", LocalDrivingLicenseApplicationID);

            try
            {
                connection.Open();
                SqlDataReader reader = command.ExecuteReader();

                if (reader.Read())
                {
                    TestAppointmentID = Convert.ToInt32(reader["TestAppointmentID"]);
                    TestTypeTitle = reader["TestTypeTitle"].ToString();
                    ClassName = reader["ClassName"].ToString();
                    AppointmentDate = Convert.ToDateTime(reader["AppointmentDate"]);
                    IsLocked = Convert.ToBoolean(reader["IsLocked"]);
                    PaidFees = Convert.ToSingle(reader["PaidFees"]);
                    FullName = reader["FullName"].ToString();
                    Found = true;
                }

                reader.Close();
            }
            catch (Exception)
            {

            }
            finally
            {
                connection.Close();
            }

            return Found;
        }



    }

}
