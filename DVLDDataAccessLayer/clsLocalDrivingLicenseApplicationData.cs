using System;
using System.Collections.Generic;
using System.Data;
using System.Data.SqlClient;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace DVLDDataAccessLayer
{
    public static class clsLocalDrivingLicenseApplicationData 
    {
        static public bool GetLocalDrivingLicenseApplicationByID(int LocalDrivingLicenseApplicationID,ref int ApplicationID,ref int LicenseClassID,ref short PassedTests)
        {
            bool isFound = false;
            string query = "select * from LocalDrivingLicenseApplicationsInfo where LocalDrivingLicenseApplicationID=@LocalDrivingLicenseApplicationID";
            SqlConnection connection = new SqlConnection(ClsDataAccessSetting.ConnectionString);
            SqlCommand command = new SqlCommand(query, connection);
            command.Parameters.AddWithValue("@LocalDrivingLicenseApplicationID", LocalDrivingLicenseApplicationID);

            try
            {
                connection.Open();
                SqlDataReader reader = command.ExecuteReader();
                if (reader.Read())
                {
                    ApplicationID = (int)reader["ApplicationID"];
                    LicenseClassID = (int)reader["LicenseClassID"];
                    PassedTests = (short)(int) reader["PassedTests"];

                    isFound = true;
                }

            }
            catch (Exception ex)
            {

                //throw; 
            }

            connection.Close();
            return isFound;

        }

        static public int AddNewLocalDrivingLicenseApplication(int ApplicationID,int LicenseClassID)
        {
            int id = -1;
            string query = @"insert into LocalDrivingLicenseApplication (ApplicationID,LicenseClassID) 
                        Values  (@ApplicationID,@LicenseClassID) ;
                                SELECT SCOPE_IDENTITY();";
            SqlConnection connection = new SqlConnection(ClsDataAccessSetting.ConnectionString);
            SqlCommand command = new SqlCommand(query, connection);

            command.Parameters.AddWithValue("@ApplicationID", ApplicationID);
            command.Parameters.AddWithValue("@LicenseClassID", LicenseClassID);
            

            try
            {
                connection.Open();
                Object result = command.ExecuteScalar();

                if (result != null && int.TryParse(result.ToString(), out int ID)) { id = ID; }
            }
            catch (Exception)
            {

                throw;
            }
            finally { connection.Close(); }
            return id;
        }

        static public bool UpdateLocalDrivingLicenseApplication(int LocalDrivingLicenseApplicationID ,int ApplicationID, int LicenseClassID)
        {
            bool ChangeWasMade = false;

            string query = @"Update LocalDrivingLicenseApplication
                                            set 
                                            ApplicationID=@ApplicationID,
                                            LicenseClassID=@LicenseClassID,
                                            
                                            where LocalDrivingLicenseApplicationID=@LocalDrivingLicenseApplicationID;";
            SqlConnection connection = new SqlConnection(ClsDataAccessSetting.ConnectionString);
            SqlCommand command = new SqlCommand(query, connection);

            command.Parameters.AddWithValue("@LocalDrivingLicenseApplicationID", LocalDrivingLicenseApplicationID);
            command.Parameters.AddWithValue("@ApplicationID", ApplicationID);
            command.Parameters.AddWithValue("@LicenseClassID", LicenseClassID);
           

            try
            {
                connection.Open();
                int numberofrowsaffected = command.ExecuteNonQuery();
                if (numberofrowsaffected != 0)
                {
                    ChangeWasMade = true;
                }

            }
            catch (Exception)
            {

                throw;
            }
            finally
            {

                connection.Close();
            }
            return ChangeWasMade;
        }
        static public bool DeleteLocalDrivingLicenseApplication(int LocalDrivingLicenseApplicationID)
        {
            bool ChangeWasMade = false;
            string query = @"delete from LocalDrivingLicenseApplication where LocalDrivingLicenseApplicationID=@LocalDrivingLicenseApplicationID";
            SqlConnection connection = new SqlConnection(ClsDataAccessSetting.ConnectionString);
            SqlCommand command = new SqlCommand(query, connection);
            command.Parameters.AddWithValue("@LocalDrivingLicenseApplicationID", LocalDrivingLicenseApplicationID);
            try
            {
                connection.Open();
                int rowsaffected = command.ExecuteNonQuery();
                if (rowsaffected != 0)
                {
                    ChangeWasMade = true;
                }

            }
            catch (Exception)
            {

                throw;
            }
            finally { connection.Close(); }
            return ChangeWasMade;
        }
        static public DataTable GetApplicationsInfo()
        {
            DataTable dt = new DataTable();
            string query = @"select * from LocalDrivingLicenseApplicationsInfo";
            SqlConnection connection = new SqlConnection(ClsDataAccessSetting.ConnectionString);
            SqlCommand command = new SqlCommand(query, connection);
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
            catch (Exception)
            {

                throw;
            }
            finally { connection.Close(); }
            return dt;
        }
        static public bool isPersonHasApplicationWithLicenseClassID(int PersonID,int LicenseClassID)
        {
            bool wasFound = false;
            string query = @"select 1 from Applications inner join LocalDrivingLicenseApplication
                        on Applications.ApplicationID=LocalDrivingLicenseApplication.ApplicationID 
                            where Applications.PersonID=@PersonID and
                ( (Applications.ApplicationState =1 or Applications.ApplicationState=2)and LocalDrivingLicenseApplication.LicenseClassID=@LicenseClassID);";

            SqlConnection connection = new SqlConnection(ClsDataAccessSetting.ConnectionString);
            SqlCommand command = new SqlCommand(query, connection);
            command.Parameters.AddWithValue("@PersonID", PersonID);
            command.Parameters.AddWithValue("@LicenseClassID", LicenseClassID);
            try
            {
                connection.Open();
                object result = command.ExecuteScalar();
                if (result != null)
                    wasFound = true;
                else
                    wasFound = false;


            }
            catch (Exception)
            {

                throw;
            }
            finally { connection.Close(); }
            return wasFound;
        }
        static public int GetNumberOfTestTrials(int localDrivingLicenseID,int testTypeID)
        {
            int TestTrials = 0;
            string query = "select Count(*) as TestTrials from  TestAppointments where LocalDrivingLicenseApplicationID=@localDrivingLicenseID and " +
                "TestTypeID =@testTypeID  and IsLocked=1 " 
                ;
            SqlConnection connection = new SqlConnection(ClsDataAccessSetting.ConnectionString);
            SqlCommand command = new SqlCommand(query, connection);
            command.Parameters.AddWithValue("@localDrivingLicenseID", localDrivingLicenseID);
            command.Parameters.AddWithValue("@testTypeID", localDrivingLicenseID);

            try
            {
                connection.Open();
                SqlDataReader reader = command.ExecuteReader();
                if (reader.Read())
                {
                    TestTrials = (int)reader["TestTrials"];

                   
                }

            }
            catch (Exception ex)
            {

                throw;
            }

            connection.Close();
            return TestTrials;

        }

    }
}
