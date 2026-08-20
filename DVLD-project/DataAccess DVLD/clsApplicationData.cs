using System;
using System.Collections.Generic;
using System.Data.SqlClient;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace DataAccess_DVLD
{
    public class clsApplicationData
    {


        public static bool GetApplicationByID(int ApplicationID, ref int PersonID,ref DateTime ApplicationDate,ref int ApplicationType,
            ref int Status,ref  DateTime LastDate, ref float PaidFees, ref int UserID)
        {
            bool IsFound = false;

            SqlConnection connection = new SqlConnection(clsDataAccessSettings.ConnectionString);

            string Quarry = @"SELECT * FROM Applications
                             WHERE ApplicationID=@ApplicationID;";

            SqlCommand command = new SqlCommand(Quarry, connection);

            command.Parameters.AddWithValue(@"ApplicationID", ApplicationID);

            try
            {
                connection.Open();

                SqlDataReader reader = command.ExecuteReader();

                if (reader.Read())
                {
                    PersonID = (int)reader["ApplicantPersonID"];
                    ApplicationDate = (DateTime)reader["ApplicationDate"];
                    ApplicationType = (int)reader["ApplicationTypeID"];
                    Status = Convert.ToInt32(reader["ApplicationStatus"]);
                        LastDate= (DateTime)reader["LastStatusDate"];
                    PaidFees =Convert.ToSingle(reader["PaidFees"]);
                    UserID = (int)reader["CreatedByUserID"];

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

        public static bool Update(int ApplicationID,  int PersonID,  DateTime ApplicationDate,  int ApplicationType,
             int Status,  DateTime LastDate,  float PaidFees,  int UserID)
        {
            int AffectedRow = 0;

            SqlConnection connection = new SqlConnection(clsDataAccessSettings.ConnectionString);

            string Quarry = @"UPDATE Applications
                          SET ApplicantPersonID=@ApplicantPersonID,
                               ApplicationDate=@ApplicationDate,
                              ApplicationTypeID=@ApplicationTypeID,
                                ApplicationStatus=@ApplicationStatus,
                                LastStatusDate=@LastStatusDate, 
                                 PaidFees=@PaidFees,
                                 CreatedByUserID=@CreatedByUserID
                              WHERE ApplicationID=@ApplicationID";
            SqlCommand command = new SqlCommand(Quarry, connection);

            command.Parameters.AddWithValue(@"ApplicationID", ApplicationID);
            command.Parameters.AddWithValue(@"ApplicantPersonID", PersonID);
            command.Parameters.AddWithValue(@"ApplicationDate", ApplicationDate);
            command.Parameters.AddWithValue(@"ApplicationTypeID", ApplicationType);
            command.Parameters.AddWithValue(@"ApplicationStatus", Status);
            command.Parameters.AddWithValue(@"LastStatusDate", LastDate);
            command.Parameters.AddWithValue(@"PaidFees", PaidFees);
            command.Parameters.AddWithValue(@"CreatedByUserID", UserID);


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

        public static int AddApplication(int PersonID, DateTime ApplicationDate, int  ApplicationType, int Status, DateTime LastDate, float PaidFees,int UserID)
        {

            int ID = -1;

            SqlConnection connection = new SqlConnection(clsDataAccessSettings.ConnectionString);

            string Quarry = @"INSERT INTO Applications (ApplicantPersonID,ApplicationDate,ApplicationTypeID,ApplicationStatus,LastStatusDate,PaidFees,CreatedByUserID)  
                VALUES(@ApplicantPersonID,@ApplicationDate,@ApplicationTypeID,@ApplicationStatus,@LastStatusDate,@PaidFees,@CreatedByUserID) ;
                      SELECT SCOPE_IDENTITY();;";

            SqlCommand command = new SqlCommand(Quarry, connection);


            command.Parameters.AddWithValue(@"ApplicantPersonID", PersonID);
            command.Parameters.AddWithValue(@"ApplicationDate", ApplicationDate);
            command.Parameters.AddWithValue(@"ApplicationTypeID", ApplicationType);
            command.Parameters.AddWithValue(@"ApplicationStatus", Status);
            command.Parameters.AddWithValue(@"LastStatusDate", LastDate);
            command.Parameters.AddWithValue(@"PaidFees", PaidFees);
            command.Parameters.AddWithValue(@"CreatedByUserID", UserID);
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

        public static bool UpdateStatus(int ApplicationID, short ApplicationStatus)
        {
            int AffectedRow = 0;

            SqlConnection connection = new SqlConnection(clsDataAccessSettings.ConnectionString);

            string Quarry = @"UPDATE Applications 
                          SET ApplicationStatus=@ApplicationStatus
                              WHERE ApplicationID=@ApplicationID";
            SqlCommand command = new SqlCommand(Quarry, connection);

            command.Parameters.AddWithValue(@"ApplicationID", ApplicationID);
            command.Parameters.AddWithValue(@"ApplicationStatus", ApplicationStatus);
          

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

            string Qurry = @"DELETE  Applications 
                              WHERE ApplicationID=@ApplicationID";

            SqlCommand command = new SqlCommand(Qurry, connection);

            command.Parameters.AddWithValue(@"ApplicationID", ID);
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
