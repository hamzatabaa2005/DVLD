using System;
using System.Collections.Generic;
using System.Data;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Data.SqlClient;
namespace DataAccess_DVLD
{
    public class clsUsersData
    {

        public static bool GetUserByID(int UserID, ref int PersonID, ref string UserName, ref string Password, ref bool IsActive)
        {
            bool IsFound = false;

            SqlConnection connection = new SqlConnection(clsDataAccessSettings.ConnectionString);

            string Quarry = @"SELECT * FROM Users
                             WHERE UserID=@UserID;";

            SqlCommand command = new SqlCommand(Quarry, connection);

            command.Parameters.AddWithValue(@"UserID", UserID);

            try
            {
                connection.Open();

                SqlDataReader reader = command.ExecuteReader();

                if (reader.Read())
                {
                    PersonID = (int)reader["PersonID"];
                    UserName = (string)reader["UserName"];
                    Password = (string)reader["Password"];
                    IsActive = (bool)reader["IsActive"];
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


        public static bool GetUserByUserName(ref int UserID, ref int PersonID, string UserName, ref string Password, ref bool IsActive)
        {
            bool IsFound = false;

            SqlConnection connection = new SqlConnection(clsDataAccessSettings.ConnectionString);

            string Quarry = @"SELECT * FROM Users
                             WHERE UserName=@UserName;";

            SqlCommand command = new SqlCommand(Quarry, connection);

            command.Parameters.AddWithValue(@"UserName", UserName);

            try
            {
                connection.Open();

                SqlDataReader reader = command.ExecuteReader();

                if (reader.Read())
                {
                    UserID = (int)reader["UserID"];
                    PersonID = (int)reader["PersonID"];
                    Password = (string)reader["Password"];
                    IsActive = (bool)reader["IsActive"];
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

        public static int AddUser( int PersonID, string UserName, string Password, bool IsActive)
        {

            int ID = -1;

            SqlConnection connection = new SqlConnection(clsDataAccessSettings.ConnectionString);

            string Quarry = @"INSERT INTO Users (PersonID,UserName,Password,IsActive)  
                VALUES(@PersonID,@UserName,@Password,@IsActive) ;
                      SELECT SCOPE_IDENTITY();;";

            SqlCommand command = new SqlCommand(Quarry, connection);

            
            command.Parameters.AddWithValue(@"PersonID", PersonID);
            command.Parameters.AddWithValue(@"UserName", UserName);
            command.Parameters.AddWithValue(@"Password", Password);
            command.Parameters.AddWithValue(@"IsActive", IsActive);
            try
            {
                connection.Open();

                object result = command.ExecuteScalar();

                if (result != null && int.TryParse(result.ToString(), out int  newID))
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

        public static bool DeleteUserByUserID(int UserID)
        {
            int RowAffected = 0;
            SqlConnection connection = new SqlConnection(clsDataAccessSettings.ConnectionString);

            string Qurry = @"DELETE  Users 
                              WHERE UserID=@UserID ";

            SqlCommand command = new SqlCommand(Qurry, connection);

            command.Parameters.AddWithValue(@"UserID", UserID);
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

        public static bool UpdateUser(int UserID,int PersonID,string UserName,string Password,bool IsActive )
        {
                            int AffectedRow = 0;

            SqlConnection connection = new SqlConnection( clsDataAccessSettings.ConnectionString);

            string Quarry = @"UPDATE Users 
                          SET PersonID=@PersonID,
                              UserName=@UserName,
                              Password=@Password,
                              IsActive=@isActive
                              WHERE UserID=@UserID";
            SqlCommand command = new SqlCommand(Quarry, connection);

            command.Parameters.AddWithValue(@"UserID", UserID);
            command.Parameters.AddWithValue(@"PersonID", PersonID);
            command.Parameters.AddWithValue(@"UserName", UserName);
            command.Parameters.AddWithValue(@"Password", Password);
            command.Parameters.AddWithValue(@"IsActive", IsActive);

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
                connection.Close() ;
            }

            return AffectedRow > 0;
        }

        public static DataTable GetAllUsers()
        {

            DataTable dt=new DataTable();

            SqlConnection connection=new SqlConnection(clsDataAccessSettings.ConnectionString);

            string Quarry = "SELECT * FROM Users;";

            SqlCommand command=new SqlCommand(Quarry, connection);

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

        public static bool IsUserExist(int UserID)
        {
            bool IsFound = false;

            SqlConnection connection = new SqlConnection(clsDataAccessSettings.ConnectionString);

            string Quarry = "SELECT find=1 FROM Users where UserID=@UserID;";

            SqlCommand command = new SqlCommand(Quarry, connection);

            command.Parameters.AddWithValue(@"UserID", UserID);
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
