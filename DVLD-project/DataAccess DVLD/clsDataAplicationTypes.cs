using System;
using System.Collections.Generic;
using System.Data;
using System.Data.SqlClient;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace DataAccess_DVLD
{
    public class clsDataAplicationTypes
    {


        public static bool GetApplicationTypeByID(int ID , ref string Title, ref float Fees)
        {
            bool IsFound = false;

            SqlConnection connection = new SqlConnection(clsDataAccessSettings.ConnectionString);

            string Quarry = @"SELECT * FROM ApplicationTypes
                             WHERE ApplicationTypeID=@ApplicationTypeID;";

            SqlCommand command = new SqlCommand(Quarry, connection);

            command.Parameters.AddWithValue(@"ApplicationTypeID", ID);

            try
            {
                connection.Open();

                SqlDataReader reader = command.ExecuteReader();

                if (reader.Read())
                { 
                    Title = (string)reader["ApplicationTypeTitle"];
                    Fees = Convert.ToSingle(reader["ApplicationFees"]);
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


        public static DataTable GetApplicationTypes()
        {
            DataTable dt = new DataTable();

            SqlConnection connection = new SqlConnection(clsDataAccessSettings.ConnectionString);

            string Quarry = "SELECT * FROM ApplicationTypes;";

            SqlCommand command = new SqlCommand(Quarry, connection);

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

        public static bool Update(int ApplicationTypeID,string Title,float Fees)
        {
            int AffectedRow = 0;

            SqlConnection connection = new SqlConnection(clsDataAccessSettings.ConnectionString);

            string Quarry = @"UPDATE ApplicationTypes 
                          SET ApplicationTypeTitle=@ApplicationTypeTitle,
                              ApplicationFees=@ApplicationFees
                              WHERE ApplicationTypeID=@ApplicationTypeID";
            SqlCommand command = new SqlCommand(Quarry, connection);

            command.Parameters.AddWithValue(@"ApplicationTypeTitle", Title);
            command.Parameters.AddWithValue(@"ApplicationFees", Fees);
            command.Parameters.AddWithValue(@"ApplicationTypeID", ApplicationTypeID);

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

    }
}
