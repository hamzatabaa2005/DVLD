using System;
using System.Collections.Generic;
using System.Data;
using System.Data.SqlClient;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace DataAccess_DVLD
{
    public class clsTestsData
    {

        
        public static int AddTest(int TestAppointmentID, bool TestResult, string Notes, int CreatedByUserID)
        {
            int ID = -1;

            SqlConnection connection = new SqlConnection(clsDataAccessSettings.ConnectionString);

            string Quarry = @"INSERT INTO Tests (TestAppointmentID, TestResult, Notes, CreatedByUserID)
                              VALUES (@TestAppointmentID, @TestResult, @Notes, @CreatedByUserID);
                              SELECT SCOPE_IDENTITY();";

            SqlCommand command = new SqlCommand(Quarry, connection);

            command.Parameters.AddWithValue(@"TestAppointmentID", TestAppointmentID);
            command.Parameters.AddWithValue(@"TestResult", TestResult);
            command.Parameters.AddWithValue(@"Notes", (object)Notes ?? DBNull.Value);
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
                // follow existing DAL style: swallow exceptions
            }
            finally
            {
                connection.Close();
            }

            return ID;
        }

    }
}
