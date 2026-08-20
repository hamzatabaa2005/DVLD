using System;
using System.Collections.Generic;
using System.Data;
using System.Data.SqlClient;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace DataAccess_DVLD
{
   public class clsCountryData
    {

        

        public static DataTable GetAllCountry()
        {
            DataTable dt = new DataTable();

            SqlConnection connection = new SqlConnection(clsDataAccessSettings.ConnectionString);

            string quarry = "SELECT * FROM Countries";

            SqlCommand command = new SqlCommand(quarry, connection);
            
            try
            {
                connection.Open();

                SqlDataReader reader = command.ExecuteReader();

                if(reader.HasRows)
                {
                    dt.Load(reader);
                }

                reader.Close();

            }
            catch(Exception ex)
            {

            }
            finally
            {
                connection.Close();
            }
            return dt;
        }

        public static bool  GetCountryByID(int ID ,ref string  Name)
        {
            bool IsFound = false;

            SqlConnection connection = new SqlConnection(clsDataAccessSettings.ConnectionString);

            string quarry = @"SELECT * FROM Countries
                             WHERE CountryID=@CountryID";


            SqlCommand command = new SqlCommand(quarry, connection);

            command.Parameters.AddWithValue("@CountryID", ID);

            try
            {
                connection.Open();

                SqlDataReader reader = command.ExecuteReader();

                if (reader.Read())
                {
                    IsFound = true;


                        Name = (string)reader["CountryName"];
                   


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

            return  IsFound;

        }

    }
}
