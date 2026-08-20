using System;
using System.Collections.Generic;
using System.Data;
using System.Data.SqlClient;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace DataAccess_DVLD
{
    public  class clsTestAppointmentData
    {

        public static DataTable GetTestAppointment(int TestType,int LocalDrivingLicenseApplicationID)
        {

            DataTable dt = new DataTable();

            SqlConnection connection = new SqlConnection(clsDataAccessSettings.ConnectionString);

            string Quarry = @"select TestAppointmentID as AppointmentID,AppointmentDate,PaidFees,IsLocked from TestAppointments 
                              where TestTypeID=@TestTypeID and LocalDrivingLicenseApplicationID=@LocalDrivingLicenseApplicationID ;";

            SqlCommand command = new SqlCommand(Quarry, connection);

            command.Parameters.AddWithValue(@"TestTypeID", TestType);
            command.Parameters.AddWithValue(@"LocalDrivingLicenseApplicationID", LocalDrivingLicenseApplicationID);

            try
            {
                connection.Open();

                SqlDataReader reader = command.ExecuteReader();

                if (reader.HasRows)
                {
                    dt.Load(reader);
                }

                reader.Close();

            }
            catch (Exception ex)
            {

            }
            finally
            {
                connection.Close();
            }
            return dt;

        }

        public static int AddAppointment(int TestTypeID,int  LocalDrivingLicenseApplicationID,DateTime AppointmentDate, float PaidFees,int CreatedByUserID, bool IsLocked=false)
        {

            int ID = -1;

            SqlConnection connection = new SqlConnection(clsDataAccessSettings.ConnectionString);

            string Quarry = @"insert into TestAppointments (TestTypeID,LocalDrivingLicenseApplicationID,AppointmentDate,PaidFees,CreatedByUserID,IsLocked)
                              values (@TestTypeID,@LocalDrivingLicenseApplicationID,@AppointmentDate,@PaidFees,@CreatedByUserID,@IsLocked); ;
                              SELECT SCOPE_IDENTITY();;";

            SqlCommand command = new SqlCommand(Quarry, connection);


            command.Parameters.AddWithValue(@"TestTypeID", TestTypeID);
            command.Parameters.AddWithValue(@"LocalDrivingLicenseApplicationID", LocalDrivingLicenseApplicationID);
            command.Parameters.AddWithValue(@"AppointmentDate", AppointmentDate);
            command.Parameters.AddWithValue(@"PaidFees", PaidFees);
            command.Parameters.AddWithValue(@"CreatedByUserID", CreatedByUserID);
            command.Parameters.AddWithValue(@"IsLocked", IsLocked);
            try
            {
                connection.Open();

                object result = command.ExecuteScalar();

                if (result != null && int.TryParse(result.ToString(), out int newID))
                {
                    ID = newID;
                }





            }
            catch (Exception ex)
            {

            }
            finally
            {
                connection.Close();
            }

            return ID;

        }


        public static int GetTestAppointmentID(int TestTypeID, int LocalDrivingLicenseApplicationID, bool IsLocked = false)
        {
            int ID = -1;

            SqlConnection connection = new SqlConnection(clsDataAccessSettings.ConnectionString);

            string Quarry = @"select TestAppointmentID from TestAppointments
                              where LocalDrivingLicenseApplicationID = @LocalDrivingLicenseApplicationID
                                and IsLocked = @IsLocked
                                and TestTypeID = @TestTypeID;";

            SqlCommand command = new SqlCommand(Quarry, connection);

            command.Parameters.AddWithValue(@"LocalDrivingLicenseApplicationID", LocalDrivingLicenseApplicationID);
            command.Parameters.AddWithValue(@"IsLocked", IsLocked);
            command.Parameters.AddWithValue(@"TestTypeID", TestTypeID);

            try
            {
                connection.Open();

                object result = command.ExecuteScalar();

                if (result != null && int.TryParse(result.ToString(), out int foundID))
                {
                    ID = foundID;
                }
            }
            catch (Exception)
            {
               
            }
            finally
            {
                connection.Close();
            }

            return ID;
        }

        public static bool UpdateAppointment(int TestAppointmentID, DateTime AppointmentDate, float PaidFees, bool IsLocked)
        {
            bool Updated = false;

            SqlConnection connection = new SqlConnection(clsDataAccessSettings.ConnectionString);

            string Quarry = @"UPDATE TestAppointments
                              SET AppointmentDate = @AppointmentDate,
                                  PaidFees = @PaidFees,
                                  IsLocked = @IsLocked
                              WHERE TestAppointmentID = @TestAppointmentID;";

            SqlCommand command = new SqlCommand(Quarry, connection);

            command.Parameters.AddWithValue(@"AppointmentDate", AppointmentDate);
            command.Parameters.AddWithValue(@"PaidFees", PaidFees);
            command.Parameters.AddWithValue(@"IsLocked", IsLocked);
            command.Parameters.AddWithValue(@"TestAppointmentID", TestAppointmentID);

            try
            {
                connection.Open();

                int rows = command.ExecuteNonQuery();

                if (rows > 0) Updated = true;
            }
            catch (Exception)
            {
              
            }
            finally
            {
                connection.Close();
            }

            return Updated;
        }
        public static bool GetTestAppointmentByID(int TestAppointmentID, ref int TestTypeID, ref int LocalDrivingLicenseApplicationID, ref DateTime AppointmentDate, ref float PaidFees, ref int CreatedByUserID, ref bool IsLocked)
        {
            bool Found = false;

            SqlConnection connection = new SqlConnection(clsDataAccessSettings.ConnectionString);

            string Quarry = @"SELECT TestTypeID, LocalDrivingLicenseApplicationID, AppointmentDate, PaidFees, CreatedByUserID, IsLocked
                              FROM TestAppointments
                              WHERE TestAppointmentID = @TestAppointmentID;";

            SqlCommand command = new SqlCommand(Quarry, connection);
            command.Parameters.AddWithValue("@TestAppointmentID", TestAppointmentID);

            try
            {
                connection.Open();
                SqlDataReader reader = command.ExecuteReader();

                if (reader.Read())
                {
                    TestTypeID = Convert.ToInt32(reader["TestTypeID"]);
                    LocalDrivingLicenseApplicationID = Convert.ToInt32(reader["LocalDrivingLicenseApplicationID"]);
                    AppointmentDate = Convert.ToDateTime(reader["AppointmentDate"]);
                    PaidFees = Convert.ToSingle(reader["PaidFees"]);
                    CreatedByUserID = Convert.ToInt32(reader["CreatedByUserID"]);
                    IsLocked = Convert.ToBoolean(reader["IsLocked"]);
                    Found = true;
                }

                reader.Close();
            }
            catch (Exception)
            {
                // follow existing DAL style: swallow exceptions
            }
            finally
            {
                connection.Close();
            }

            return Found;
        }
        public static bool LookAppointment(int LocalDrivingLicenseApplicationID)
        {
            bool Updated = false;

            SqlConnection connection = new SqlConnection(clsDataAccessSettings.ConnectionString);

            string Quarry = @"UPDATE TestAppointments
                              SET IsLocked = 1
                              WHERE LocalDrivingLicenseApplicationID = @LocalDrivingLicenseApplicationID;";

            SqlCommand command = new SqlCommand(Quarry, connection);
            command.Parameters.AddWithValue(@"LocalDrivingLicenseApplicationID", LocalDrivingLicenseApplicationID);

            try
            {
                connection.Open();

                int rows = command.ExecuteNonQuery();

                if (rows > 0) Updated = true;
            }
            catch (Exception)
            {
                
            }
            finally
            {
                connection.Close();
            }

            return Updated;
        }
    }
}
