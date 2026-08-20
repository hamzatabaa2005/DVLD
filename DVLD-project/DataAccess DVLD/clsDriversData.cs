using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Data;
using System.Data.SqlClient;


namespace DataAccess_DVLD
{
    public  class clsDriversData
    {


        public static bool GetUserByPersomID(int PersomID, ref int DriverID, ref int CreatedByUserID, ref DateTime CreatedDate)
        {
            bool IsFound = false;

            SqlConnection connection = new SqlConnection(clsDataAccessSettings.ConnectionString);

            string Quarry = @"SELECT * FROM Drivers
                             WHERE PersonID=@PersonID;";

            SqlCommand command = new SqlCommand(Quarry, connection);

            command.Parameters.AddWithValue(@"PersonID", PersomID);

            try
            {
                connection.Open();

                SqlDataReader reader = command.ExecuteReader();

                if (reader.Read())
                {
                    DriverID = (int)reader["DriverID"];
                    CreatedByUserID = (int)reader["CreatedByUserID"];
                    CreatedDate = (DateTime)reader["CreatedDate"];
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


        public static bool GetUserByDriverID(int DriverID, ref int PersonID, ref int CreatedByUserID, ref DateTime CreatedDate)
        {
            bool IsFound = false;

            SqlConnection connection = new SqlConnection(clsDataAccessSettings.ConnectionString);

            string Quarry = @"SELECT * FROM Drivers
                             WHERE DriverID=@DriverID;";

            SqlCommand command = new SqlCommand(Quarry, connection);

            command.Parameters.AddWithValue(@"DriverID", DriverID);

            try
            {
                connection.Open();

                SqlDataReader reader = command.ExecuteReader();

                if (reader.Read())
                {
                    PersonID = (int)reader["PersonID"];
                    CreatedByUserID = (int)reader["CreatedByUserID"];
                    CreatedDate = (DateTime)reader["CreatedDate"];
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
        public static int AddNewDriver( int PersonID, int CreatedByUserID
           , DateTime CreatedDate)
        {
            int ID = -1;

            SqlConnection Connection = new SqlConnection(clsDataAccessSettings.ConnectionString);

            string Quarry = @"INSERT INTO Drivers (     PersonID,   CreatedByUserID , CreatedDate   )
                               VALUES (     @PersonID,   @CreatedByUserID,   @CreatedDate ) ;
                               SELECT SCOPE_IDENTITY();";

            SqlCommand command = new SqlCommand(Quarry, Connection);

            command.Parameters.AddWithValue("@PersonID", PersonID);
            command.Parameters.AddWithValue("@CreatedByUserID", CreatedByUserID);
            command.Parameters.AddWithValue("@CreatedDate", CreatedDate);
       
            try
            {
                Connection.Open();

                object Result = command.ExecuteScalar();

                if (Result != null && int.TryParse(Result.ToString(), out int InsertedID))
                {
                    ID = InsertedID;
                }



            }
            catch (Exception ex)
            {

            }
            finally
            {
                Connection.Close();
            }


            return ID;
        }



        public static bool ISDriverExist(int PersonID)
        {
            bool IsFound = false;

            SqlConnection connection = new SqlConnection(clsDataAccessSettings.ConnectionString);

            string Quarry = @"SELECT FOUND=1 FROM Drivers
                            WHERE PersonID = @PersonID";

            SqlCommand command = new SqlCommand(Quarry, connection);

            command.Parameters.AddWithValue("@PersonID", PersonID);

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
