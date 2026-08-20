using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Data.SqlClient;
using System.Linq;
using System.Runtime.Remoting.Messaging;
using System.Text;
using System.Threading.Tasks;
using static System.Net.Mime.MediaTypeNames;

namespace DataAccess_DVLD
{
    public class clsLocalDrivingLicenseApplicationsData
    {


        public static bool GetLocalLicenseByID(int LocalLicenseID, ref int ApplicationID, ref int LicenseClassID)
        {
            bool IsFound = false;

            SqlConnection connection = new SqlConnection(clsDataAccessSettings.ConnectionString);

            string Quarry = @"SELECT * FROM LocalDrivingLicenseApplications
                             WHERE LocalDrivingLicenseApplicationID=@LocalDrivingLicenseApplicationID;";

            SqlCommand command = new SqlCommand(Quarry, connection);

            command.Parameters.AddWithValue(@"LocalDrivingLicenseApplicationID", LocalLicenseID);

            try
            {
                connection.Open();

                SqlDataReader reader = command.ExecuteReader();

                if (reader.Read())
                {
                    ApplicationID = (int)reader["ApplicationID"];
                    LicenseClassID = (int)reader["LicenseClassID"];
                  
                    IsFound = true;
                }
                else
                {
                    IsFound = false;
                }
                reader.Close();



            }
            catch (Exception ex)
            {
                IsFound = false;
            }
            finally
            {
                connection.Close();

            }
            return IsFound;
        }
        public static int AddLocalDrivingLicenseApplicationsData( int ApplicationID,int LicenseClassID)
        {

            int ID = -1;

            SqlConnection connection = new SqlConnection(clsDataAccessSettings.ConnectionString);

            string Quarry = @"INSERT INTO LocalDrivingLicenseApplications (ApplicationID,LicenseClassID)  
                VALUES(@ApplicationID,@LicenseClassID) ;
                      SELECT SCOPE_IDENTITY();";

            SqlCommand command = new SqlCommand(Quarry, connection);


            command.Parameters.AddWithValue(@"ApplicationID", ApplicationID);
            command.Parameters.AddWithValue(@"LicenseClassID", LicenseClassID);
           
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

   
        public static int HasSameApp(int ApplicantPersonID, int LicenseClassID)
        {


            int LocalDrivingLicenseApplicationID = -1;

            SqlConnection connection = new SqlConnection(clsDataAccessSettings.ConnectionString);

            string Quarry = @"select LocalDrivingLicenseApplicationID from Applications app inner join LocalDrivingLicenseApplications ldl on app.ApplicationID=ldl.ApplicationID
                              where app.ApplicantPersonID=@ApplicantPersonID and ldl.LicenseClassID=@LicenseClassID and app.ApplicationStatus<>2 ";

            SqlCommand command = new SqlCommand(Quarry, connection);

            command.Parameters.AddWithValue(@"ApplicantPersonID", ApplicantPersonID);

            command.Parameters.AddWithValue(@"LicenseClassID", LicenseClassID);
            try
            {
                connection.Open();

                object  result = command.ExecuteScalar();

                if (result != null && int.TryParse(result.ToString(), out int ID))
                {
                    LocalDrivingLicenseApplicationID = ID;
                }
             

            }
            catch (Exception ex)
            {
               
            }
            finally
            {
                connection.Close();
            }

            return LocalDrivingLicenseApplicationID;
        }


        public static bool Update(int ApplicationID, int LicenseClassID)
        {
            int AffectedRow = 0;

            SqlConnection connection = new SqlConnection(clsDataAccessSettings.ConnectionString);

            string Quarry = @"UPDATE LocalDrivingLicenseApplications 
                          SET LicenseClassID=@LicenseClassID
                              WHERE ApplicationID=@ApplicationID";
            SqlCommand command = new SqlCommand(Quarry, connection);

            command.Parameters.AddWithValue(@"ApplicationID", ApplicationID);
            command.Parameters.AddWithValue(@"LicenseClassID", LicenseClassID);
        

            try
            {
                connection.Open();

                AffectedRow = command.ExecuteNonQuery();
            }
            catch (Exception ex)
            {
                return false;
            }
            finally
            {
                connection.Close();
            }

            return AffectedRow > 0;
        }
        public static bool DeleteApplicationByID(int ID)
        {
            int RowAffected = 0;
            SqlConnection connection = new SqlConnection(clsDataAccessSettings.ConnectionString);

            string Qurry = @"DELETE  LocalDrivingLicenseApplications
                              WHERE LocalDrivingLicenseApplicationID=@LocalDrivingLicenseApplicationID";

            SqlCommand command = new SqlCommand(Qurry, connection);

            command.Parameters.AddWithValue(@"LocalDrivingLicenseApplicationID", ID);
            try
            {
                connection.Open();

                RowAffected = command.ExecuteNonQuery();

            }
            catch (Exception ex)
            {
                return false;
            }
            finally
            {
                connection.Close();

            }


            return RowAffected > 0;
        }


     

    }
}
