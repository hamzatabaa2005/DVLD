using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Data.SqlClient;
using System.Data;
using System.Xml.Linq;

namespace DataAccess_DVLD
{
  public  class clsPeopleData
    {

        public static bool GetPersonByID(int PersonID, ref string NationalNO, ref string FirstName, ref string SecondName,ref string ThirdName
            ,ref string LastName ,ref DateTime DateOfBirth,ref short Gendor,ref string Address,ref string Phone,ref string Email,ref int NationalCountryID
            ,ref string Image)
        {

            bool IsFound = false;

            SqlConnection Connection = new SqlConnection(clsDataAccessSettings.ConnectionString);

            string Querry = @"SELECT * From People 
                                Where PersonID=@PersonID;";

            SqlCommand command = new SqlCommand(Querry, Connection);

            command.Parameters.AddWithValue("@PersonID", PersonID);

            try
            {
                Connection.Open();

              SqlDataReader Reader =  command.ExecuteReader();

                if(Reader.Read())
                {
                    IsFound = true;

                    NationalNO = (string)Reader["NationalNO"];
                    FirstName = (string)Reader["FirstName"];
                    SecondName = (string)Reader["SecondName"];             
                    LastName = (string)Reader["LastName"];
                    DateOfBirth = (DateTime)Reader["DateOfBirth"];
                  Gendor = Convert.ToInt16( Reader["Gendor"]);
                    Address = (string)Reader["Address"];
                    Phone = (string)Reader["Phone"];   
                    NationalCountryID = (int)Reader["NationalityCountryID"];
                    

                    if(Reader["ThirdName"]!=DBNull.Value)
                    {
                        ThirdName = (string)Reader["ThirdName"];
                    }
                    else
                    {
                        ThirdName = "";
                    }
                    if (Reader["Email"] != DBNull.Value)
                    {
                        Email = (string)Reader["Email"];
                    }
                    else
                    {
                        Email = "";
                    }
                    if (Reader["ImagePath"] != DBNull.Value)
                    {
                        Image = (string)Reader["ImagePath"];
                    }
                    else
                    {
                        Image = "";
                    }

                }
                else
                {
                    IsFound = false;
                }
                Reader.Close();

            }
            catch(Exception ex)
            {
               
            }
            finally
            {
                Connection.Close();
            }

            return IsFound;

        }



        public static bool GetPersonByID( ref int ID, string NationalNO, ref string FirstName, ref string SecondName, ref string ThirdName
          , ref string LastName, ref DateTime DateOfBirth, ref short Gendor, ref string Address, ref string Phone, ref string Email, ref int NationalCountryID
          , ref string Image)
        {

            bool IsFound = false;

            SqlConnection Connection = new SqlConnection(clsDataAccessSettings.ConnectionString);

            string Querry = @"SELECT * From People 
                                Where NationalNo=@NationalNo;";

            SqlCommand command = new SqlCommand(Querry, Connection);

            command.Parameters.AddWithValue("@NationalNo", NationalNO);

            try
            {
                Connection.Open();

                SqlDataReader Reader = command.ExecuteReader();

                if (Reader.Read())
                {
                    IsFound = true;

                    ID= Convert.ToInt32(Reader["PersonID"]);
                    FirstName = (string)Reader["FirstName"];
                    SecondName = (string)Reader["SecondName"];
                    LastName = (string)Reader["LastName"];
                    DateOfBirth = (DateTime)Reader["DateOfBirth"];
                    Gendor = Convert.ToInt16(Reader["Gendor"]);
                    Address = (string)Reader["Address"];
                    Phone = (string)Reader["Phone"];
                    NationalCountryID = (int)Reader["NationalityCountryID"];


                    if (Reader["ThirdName"] != DBNull.Value)
                    {
                        ThirdName = (string)Reader["ThirdName"];
                    }
                    else
                    {
                        ThirdName = "";
                    }
                    if (Reader["Email"] != DBNull.Value)
                    {
                        Email = (string)Reader["Email"];
                    }
                    else
                    {
                        Email = "";
                    }
                    if (Reader["ImagePath"] != DBNull.Value)
                    {
                        Image = (string)Reader["ImagePath"];
                    }
                    else
                    {
                        Image = "";
                    }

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


        public static int AddNewPerson( string NationalNO,  string FirstName,  string SecondName,  string ThirdName
            ,  string LastName,  DateTime DateOfBirth,  short Gendor,  string Address,  string Phone,  string Email,  int NationalCountryID
            ,  string Image)
        {
            int ID = -1;

            SqlConnection Connection = new SqlConnection(clsDataAccessSettings.ConnectionString);

            string Quarry = @"INSERT INTO PEOPLE (  NationalNO,   FirstName,   SecondName,   ThirdName,LastName,   DateOfBirth,   Gendor,   Address,   Phone,   Email, 
                              NationalityCountryID,ImagePath)
                               VALUES (  @NationalNO,   @FirstName,   @SecondName,   @ThirdName, @LastName,   @DateOfBirth,   @Gendor,   @Address,   @Phone,   @Email, 
                              @NationalityCountryID, @ImagePath) ;
                               SELECT SCOPE_IDENTITY();";

            SqlCommand command = new SqlCommand(Quarry, Connection);

            command.Parameters.AddWithValue("@NationalNO", NationalNO);
            command.Parameters.AddWithValue("@FirstName", FirstName);
            command.Parameters.AddWithValue("@SecondName", SecondName);
            command.Parameters.AddWithValue("@LastName", LastName);
            command.Parameters.AddWithValue("@DateOfBirth", DateOfBirth);
            command.Parameters.AddWithValue("@Gendor", Gendor);
            command.Parameters.AddWithValue("@Address", Address);
            command.Parameters.AddWithValue("@Phone", Phone);
            command.Parameters.AddWithValue("@NationalityCountryID", NationalCountryID);

            if(Image!=""&&Image!=null)
            {
                command.Parameters.AddWithValue("@ImagePath", Image);
            }
            else
            {
                command.Parameters.AddWithValue("@ImagePath", System.DBNull.Value);

            }

            if (ThirdName != "" && ThirdName!= null)
            {
                command.Parameters.AddWithValue("@ThirdName", ThirdName);
            }
            else
            {
                command.Parameters.AddWithValue("@ThirdName", System.DBNull.Value);

            }

            if (Email != "" && Email != null)
            {
                command.Parameters.AddWithValue("@Email", Email);
            }
            else
            {
                command.Parameters.AddWithValue("@Email", System.DBNull.Value);

            }

            try
            {
                Connection.Open();

                object Result = command.ExecuteScalar();

                if(Result!=null&& int.TryParse(Result.ToString(),out int InsertedID))
                {
                    ID = InsertedID;
                }



            }
            catch(Exception ex)
            {

            }
            finally
            {
                Connection.Close();
            }
      

            return ID;
        }


        public static bool UpdatePerson(int PersonID, string NationalNO, string FirstName, string SecondName, string ThirdName
        , string LastName, DateTime DateOfBirth, short Gendor, string Address, string Phone, string Email, int NationalCountryID
        , string Image)
        {
            int AffectedRow = -1;

            SqlConnection Connection = new SqlConnection(clsDataAccessSettings.ConnectionString);

            string Quarry = @" UPDATE People 
                              SET NationalNo=@NationalNo,
                                  FirstName=@FirstName,
                                  SecondName=@SecondName,
                                  ThirdName=@ThirdName,
                                  LastName=@LastName,
                                  DateOfBirth=@DateOfBirth,
                                  Gendor=@Gendor ,
                                  Address=@Address, 
                                  Phone=@Phone,
                                  Email=@Email ,
                                  NationalityCountryID=@NationalityCountryID,
                                  ImagePath=@ImagePath
                                  where PersonID=@PersonID ;";



            SqlCommand command = new SqlCommand(Quarry, Connection);

            command.Parameters.AddWithValue("@PersonID", PersonID);
            command.Parameters.AddWithValue("@NationalNo", NationalNO);
            command.Parameters.AddWithValue("@FirstName", FirstName);
            command.Parameters.AddWithValue("@SecondName", SecondName);
            command.Parameters.AddWithValue("@LastName", LastName);
            command.Parameters.AddWithValue("@DateOfBirth", DateOfBirth);
            command.Parameters.AddWithValue("@Gendor", Gendor);
            command.Parameters.AddWithValue("@Address", Address);
            command.Parameters.AddWithValue("@Phone", Phone);
            command.Parameters.AddWithValue("@NationalityCountryID", NationalCountryID);

            if (Image != "" && Image != null)
            {
                command.Parameters.AddWithValue("@ImagePath", Image);
            }
            else
            {
                command.Parameters.AddWithValue("@ImagePath", System.DBNull.Value);

            }

            if (ThirdName != "" && ThirdName != null)
            {
                command.Parameters.AddWithValue("@ThirdName", ThirdName);
            }
            else
            {
                command.Parameters.AddWithValue("@ThirdName", System.DBNull.Value);

            }

            if (Email != "" && Email != null)
            {
                command.Parameters.AddWithValue("@Email", Email);
            }
            else
            {
                command.Parameters.AddWithValue("@Email", System.DBNull.Value);

            }

            try
            {
                Connection.Open();

                
                AffectedRow = command.ExecuteNonQuery();



            }
            catch (Exception ex)
            {
                
                return false;
            }
            finally
            {
                Connection.Close();
            }
           
            return (AffectedRow>=0);
        }

        public static DataTable GetAllPeople()
        {
            DataTable dt = new DataTable();

            SqlConnection connection = new SqlConnection(clsDataAccessSettings.ConnectionString);

            string quarry = "SELECT * FROM People";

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
            catch(Exception ex )
            {

            }
            finally
            {
                connection.Close();

            }
            return dt;
        }

        public static bool DeletePersonByPersonID(int PersonID)
        {
            int AffectedRow = 0;

            SqlConnection connection = new SqlConnection(clsDataAccessSettings.ConnectionString);

            string Quarry = @"DELETE People 
                           WHERE PersonID=@PersonID;";


            SqlCommand command = new SqlCommand(Quarry, connection);

            command.Parameters.AddWithValue("@PersonID", PersonID);

            try
            {
                connection.Open();

                AffectedRow = command.ExecuteNonQuery();



            }
            catch(Exception ex)
            {
                
            }
            finally
            {
                connection.Close();
            }

            return (AffectedRow > 0);
        }

        public static bool ISPersonExist(int PersonID)
        {
            bool IsFound = false;

            SqlConnection connection = new SqlConnection(clsDataAccessSettings.ConnectionString);

            string Quarry = @"SELECT FOUND=1 FROM People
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
            catch(Exception ex)
            {
                IsFound = false;
            }
            finally
            {
                connection.Close();
            }
            return IsFound;
        }

        public static bool ISPersonExist(string NationalNo )
        {
            bool IsFound = false;

            SqlConnection connection = new SqlConnection(clsDataAccessSettings.ConnectionString);

            string Quarry = @"SELECT FOUND=1 FROM People
                            WHERE NationalNo = @NationalNo";

            SqlCommand command = new SqlCommand(Quarry, connection);

            command.Parameters.AddWithValue("@NationalNo", NationalNo);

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
