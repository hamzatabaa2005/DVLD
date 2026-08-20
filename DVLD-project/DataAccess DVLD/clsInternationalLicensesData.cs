using System;
using System.Collections.Generic;
using System.Data;
using System.Data.SqlClient;
using System.Linq;
using System.Text;
using System.Threading.Tasks;


namespace DataAccess_DVLD
{
    public class clsInternationalLicensesData
    {



        public static bool GetInternationalByDriverID(int DriverID, ref int InternationalLicenseID, ref int ApplicationID, ref int IssuedUsingLocalLicenseID
           , ref DateTime IssueDate, ref DateTime ExpirationDate, ref bool IsActive,ref int  UserID)
        {

            bool IsFound = false;

            SqlConnection Connection = new SqlConnection(clsDataAccessSettings.ConnectionString);

            string Querry = @"  select InternationalLicenseID ,ApplicationID,DriverID,IssuedUsingLocalLicenseID,IssueDate,ExpirationDate,IsActive,CreatedByUserID 
                              from InternationalLicenses
                              where DriverID=@DriverID;";

            SqlCommand command = new SqlCommand(Querry, Connection);

            command.Parameters.AddWithValue("@DriverID", DriverID);

            try
            {
                Connection.Open();

                SqlDataReader Reader = command.ExecuteReader();

                if (Reader.Read())
                {
                    IsFound = true;

                    InternationalLicenseID = Convert.ToInt32 (Reader["InternationalLicenseID"]);
                    ApplicationID = Convert.ToInt32(Reader["ApplicationID"]);
                    IssuedUsingLocalLicenseID = Convert.ToInt32(Reader["IssuedUsingLocalLicenseID"]);
                    IssueDate = (DateTime)Reader["IssueDate"];
                    ExpirationDate = (DateTime)Reader["ExpirationDate"];
                    IsActive = Convert.ToBoolean (Reader["IsActive"]);
                    UserID = Convert.ToInt32(Reader["CreatedByUserID"]);



                }
                else
                {
                    IsFound = false;
                }
                Reader.Close();

            }
            catch (Exception ex)
            {

            }
            finally
            {
                Connection.Close();
            }

            return IsFound;

        }

        public static DataTable GetInternationalLicenses()
        {
            DataTable dt = new DataTable();

            SqlConnection connection = new SqlConnection(clsDataAccessSettings.ConnectionString);

            string quarry = @"select InternationalLicenseID as IntLicenseID ,ApplicationID,DriverID,IssuedUsingLocalLicenseID as LocalLicenseID
                              ,IssueDate,ExpirationDate,IsActive 
                               from InternationalLicenses";

            SqlCommand command = new SqlCommand(quarry, connection);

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

        public static int AddInternationalLicense( int ApplicationID, int DriverID,int IssuedUsingLocalLicenseID, DateTime IssueDate ,DateTime ExpirationDate,bool IsActive,int  CreatedByUserID)
        {

            int ID = -1;

            SqlConnection connection = new SqlConnection(clsDataAccessSettings.ConnectionString);

            string Quarry = @"INSERT INTO InternationalLicenses (ApplicationID,DriverID,IssuedUsingLocalLicenseID,IssueDate ,ExpirationDate,IsActive,CreatedByUserID)  
                VALUES(@ApplicationID,@DriverID,@IssuedUsingLocalLicenseID,@IssueDate ,@ExpirationDate,@IsActive,@CreatedByUserID) ;
                      SELECT SCOPE_IDENTITY();;";

            SqlCommand command = new SqlCommand(Quarry, connection);


            command.Parameters.AddWithValue(@"ApplicationID", ApplicationID);
            command.Parameters.AddWithValue(@"DriverID", DriverID);
            command.Parameters.AddWithValue(@"IssuedUsingLocalLicenseID", IssuedUsingLocalLicenseID);
            command.Parameters.AddWithValue(@"IssueDate", IssueDate);
            command.Parameters.AddWithValue(@"ExpirationDate", ExpirationDate);
            command.Parameters.AddWithValue(@"IsActive", IsActive);
            command.Parameters.AddWithValue(@"CreatedByUserID", CreatedByUserID);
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


        public static DataTable GetInternationalLicensesByDriver(int DriverID)
        {
            DataTable dt = new DataTable();

            SqlConnection connection = new SqlConnection(clsDataAccessSettings.ConnectionString);

            string quarry = @"select InternationalLicenseID as IntLicenseID ,ApplicationID,DriverID,IssuedUsingLocalLicenseID as LocalLicenseID
                              ,IssueDate,ExpirationDate,IsActive 
                               from InternationalLicenses
                                where DriverID=@DriverID";

            SqlCommand command = new SqlCommand(quarry, connection);

            command.Parameters.AddWithValue("@DriverID", DriverID);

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

        public static bool DriverIsAlreadyhaveLicense(int DriverID)
        {
            bool IsFound = false;

            SqlConnection connection = new SqlConnection(clsDataAccessSettings.ConnectionString);

            string Quarry = @"select  found=1 from  InternationalLicenses
                                 where DriverID=@DriverID";

            SqlCommand command = new SqlCommand(Quarry, connection);

            command.Parameters.AddWithValue(@"DriverID", DriverID);
            try
            {
                connection.Open();

                SqlDataReader reader = command.ExecuteReader();

                IsFound = reader.HasRows;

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
    }
}
