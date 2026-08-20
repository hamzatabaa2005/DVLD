using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Data.SqlClient;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace DataAccess_DVLD
{
    public  class LicenseData
    {

        public static DataTable GetLicenseInfoBYDriver(int DriverID)
        {
            DataTable dt = new DataTable();

            SqlConnection connection = new SqlConnection(clsDataAccessSettings.ConnectionString);

            string Quarry = @"select LicenseID as LicID,ApplicationID as appID , 
                (Select ClassName from LicenseClasses where Licenses.LicenseClass=LicenseClasses.LicenseClassID) 
              as ClassName,IssueDate,ExpirationDate,IsActive from Licenses 
                  where DriverID=@DriverID ;"; 

            SqlCommand command = new SqlCommand(Quarry, connection);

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


        public static bool GetLicenseByID(int LicenseID,
           ref int ApplicationID,
           ref int DriverID,
           ref int LicenseClass,
           ref DateTime IssueDate,
           ref DateTime ExpirationDate,
           ref string Notes,
           ref float PaidFees,
           ref bool IsActive,
           ref short IssueReason,
           ref int CreatedByUserID)
        {
            bool Found = false;

            SqlConnection connection = new SqlConnection(clsDataAccessSettings.ConnectionString);

            string Quarry = @"SELECT ApplicationID, DriverID, LicenseClass, IssueDate, ExpirationDate, Notes, PaidFees, IsActive, IssueReason, CreatedByUserID
                              FROM Licenses
                              WHERE LicenseID = @LicenseID;";

            SqlCommand command = new SqlCommand(Quarry, connection);
            command.Parameters.AddWithValue("@LicenseID", LicenseID);

            try
            {
                connection.Open();
                SqlDataReader reader = command.ExecuteReader();

                if (reader.Read())
                {
                    ApplicationID = Convert.ToInt32(reader["ApplicationID"]);
                    DriverID = Convert.ToInt32(reader["DriverID"]);
                    LicenseClass = Convert.ToInt32(reader["LicenseClass"]);
                    IssueDate = Convert.ToDateTime(reader["IssueDate"]);
                    ExpirationDate = Convert.ToDateTime(reader["ExpirationDate"]);
                    Notes = reader["Notes"] != DBNull.Value ? reader["Notes"].ToString() : null;
                    PaidFees = Convert.ToSingle(reader["PaidFees"]);
                    IsActive = Convert.ToBoolean(reader["IsActive"]);
                    IssueReason = Convert.ToInt16(reader["IssueReason"]);
                    CreatedByUserID = Convert.ToInt32(reader["CreatedByUserID"]);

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

        public static bool GetLicenseByApplicationID(int ApplicationID,
          ref int LicenseID,
          ref int DriverID,
          ref int LicenseClass,
          ref DateTime IssueDate,
          ref DateTime ExpirationDate,
          ref string Notes,
          ref float PaidFees,
          ref bool IsActive,
          ref short IssueReason,
          ref int CreatedByUserID)
        {
            bool Found = false;

            SqlConnection connection = new SqlConnection(clsDataAccessSettings.ConnectionString);

             string Quarry = @"SELECT LicenseID, DriverID, LicenseClass, IssueDate, ExpirationDate, Notes, PaidFees, IsActive, IssueReason, CreatedByUserID
                                 FROM Licenses
                              WHERE ApplicationID = @ApplicationID;";

                SqlCommand command = new SqlCommand(Quarry, connection);
                command.Parameters.AddWithValue("@ApplicationID", ApplicationID);

            try
            {
                connection.Open();
                SqlDataReader reader = command.ExecuteReader();

                if (reader.Read())
                {
                    LicenseID = Convert.ToInt32(reader["LicenseID"]);
                    DriverID = Convert.ToInt32(reader["DriverID"]);
                    LicenseClass = Convert.ToInt32(reader["LicenseClass"]);
                    IssueDate = Convert.ToDateTime(reader["IssueDate"]);
                    ExpirationDate = Convert.ToDateTime(reader["ExpirationDate"]);
                    Notes = reader["Notes"] != DBNull.Value ? reader["Notes"].ToString() : null;
                    PaidFees = Convert.ToSingle(reader["PaidFees"]);
                    IsActive = Convert.ToBoolean(reader["IsActive"]);
                    IssueReason = Convert.ToInt16(reader["IssueReason"]);
                    CreatedByUserID = Convert.ToInt32(reader["CreatedByUserID"]);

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


        public static bool DeactivateLicense(int LicenseID)
        {
            int AffectedRow = 0;

            SqlConnection connection = new SqlConnection(clsDataAccessSettings.ConnectionString);

            string Quarry = @"UPDATE Licenses 
                          SET IsActive=0
                              WHERE LicenseID=@LicenseID";
            SqlCommand command = new SqlCommand(Quarry, connection);

            command.Parameters.AddWithValue(@"LicenseID", LicenseID);
          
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

        public static int AddLicense(int ApplicationID,
        int DriverID,
        int LicenseClass,
        DateTime IssueDate,
        DateTime ExpirationDate,
        string Notes,
        float PaidFees,
        bool IsActive,
        short IssueReason,
        int CreatedByUserID)
        {
            int ID = -1;

            SqlConnection connection = new SqlConnection(clsDataAccessSettings.ConnectionString);

            string Quarry = @"INSERT INTO Licenses (ApplicationID, DriverID, LicenseClass, IssueDate, ExpirationDate, Notes, PaidFees, IsActive, IssueReason, CreatedByUserID)
                              VALUES (@ApplicationID, @DriverID, @LicenseClass, @IssueDate, @ExpirationDate, @Notes, @PaidFees, @IsActive, @IssueReason, @CreatedByUserID);
                              SELECT SCOPE_IDENTITY();";

            SqlCommand command = new SqlCommand(Quarry, connection);

            command.Parameters.AddWithValue(@"ApplicationID", ApplicationID);
            command.Parameters.AddWithValue(@"DriverID", DriverID);
            command.Parameters.AddWithValue(@"LicenseClass", LicenseClass);
            command.Parameters.AddWithValue(@"IssueDate", IssueDate);
            command.Parameters.AddWithValue(@"ExpirationDate", ExpirationDate);
            command.Parameters.AddWithValue(@"Notes", (object)Notes ?? DBNull.Value);
            command.Parameters.AddWithValue(@"PaidFees", PaidFees);
            command.Parameters.AddWithValue(@"IsActive", IsActive);
            command.Parameters.AddWithValue(@"IssueReason", IssueReason);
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
            catch (Exception)
            {
            }
            finally
            {
                connection.Close();
            }

            return ID;
        }

        public static bool ISActive(int LicenseID)
        {
            bool IsFound = false;

            SqlConnection connection = new SqlConnection(clsDataAccessSettings.ConnectionString);

            string Quarry = @"select  found=1 from  Licenses
                            where IsActive=1 and LicenseID=@LicenseID";

            SqlCommand command = new SqlCommand(Quarry, connection);

            command.Parameters.AddWithValue("@LicenseID", LicenseID);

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

        public static bool IsExpired(int LicenseID)
        {
            bool IsFound = false;
            DateTime Today = DateTime.Now;

            SqlConnection connection = new SqlConnection(clsDataAccessSettings.ConnectionString);

            string Quarry = @"select  found=1 from  Licenses
                              where ExpirationDate<@Today and LicenseID=@LicenseID";

            SqlCommand command = new SqlCommand(Quarry, connection);

            command.Parameters.AddWithValue("@LicenseID", LicenseID);
            command.Parameters.AddWithValue("@Today", Today);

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

        public static bool IsLicenseExist(int LicenseID)
        {
            bool IsFound = false;

            SqlConnection connection = new SqlConnection(clsDataAccessSettings.ConnectionString);

            string Quarry = "SELECT find=1 FROM Licenses where LicenseID=@LicenseID;";

            SqlCommand command = new SqlCommand(Quarry, connection);

            command.Parameters.AddWithValue(@"LicenseID", LicenseID);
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
