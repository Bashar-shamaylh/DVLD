using System;
using System.Collections.Generic;
using System.Data;
using System.Data.SqlClient;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace DVLDDataAccessLayer
{
    public static class clsTestAppointmentData
    {
        static public bool GetTestAppointmentByID(int testappointmentid, ref int localdrivinglicenseid, ref DateTime appointmentdate, ref int userid, ref float paidfees,ref int testtypeid,ref bool islocked)
        {
            bool isFound = false;
            string query = "select * from TestAppointments where TestAppointmentID=@testappointmentid;";
            SqlConnection connection = new SqlConnection(ClsDataAccessSetting.ConnectionString);
            SqlCommand command = new SqlCommand(query, connection);
            command.Parameters.AddWithValue("@testappointmentid", testappointmentid);

            try
            {
                connection.Open();
                SqlDataReader reader = command.ExecuteReader();
                if (reader.Read())
                {
                     localdrivinglicenseid = (int)reader["LocalDrivingLicenseApplicationID"];
                    appointmentdate = (DateTime)reader["AppointmentDate"];
                    userid = (int)reader["UserID"];
                    paidfees = Convert.ToSingle(reader["PaidFees"]);
                    testtypeid = (int)reader["TestTypeID"];
                    islocked = (bool)reader["IsLocked"];
                    isFound = true;
                }

            }
            catch (Exception ex)
            {

                throw;
            }

            connection.Close();
            return isFound;

        }
        static public DataTable GetTestAppointmentsByLocalDrivingLicenseIDAndTestTypeID(int localdrivinglicenseid, int testtypeid)
        {
            DataTable dt = new DataTable();
            string query = "select TestAppointmentID,AppointmentDate,PaidFees,IsLocked from TestAppointments where LocalDrivingLicenseApplicationID=@localdrivinglicenseid and TestTypeID=@testtypeid";
            SqlConnection connection = new SqlConnection(ClsDataAccessSetting.ConnectionString);
            SqlCommand command = new SqlCommand(query, connection);
            command.Parameters.AddWithValue("@localdrivinglicenseid", localdrivinglicenseid);
            command.Parameters.AddWithValue("@testtypeid", testtypeid);

            try
            {
                connection.Open();
                SqlDataReader reader = command.ExecuteReader();
                if (reader.HasRows)
                {
                    dt.Load(reader);
                    
                    
                }

            }
            catch (Exception ex)
            {

                throw;
            }

            connection.Close();
            return dt;

        }

        static public int AddNewTestAppointment( int localdrivinglicenseid,  DateTime appointmentdate,  int userid,  float paidfees,  int testtypeid,  bool islocked)
        {
            int id = -1;
            string query = @"insert into TestAppointments (LocalDrivingLicenseApplicationID,AppointmentDate,PaidFees,UserID,TestTypeID,IsLocked) Values  (@localdrivinglicenseid,@appointmentdate,@paidfees,@userid,@testtypeid,@islocked) ;
                                SELECT SCOPE_IDENTITY()";
            SqlConnection connection = new SqlConnection(ClsDataAccessSetting.ConnectionString);
            SqlCommand command = new SqlCommand(query, connection);

            command.Parameters.AddWithValue("@localdrivinglicenseid", localdrivinglicenseid);
            command.Parameters.AddWithValue("@appointmentdate", appointmentdate);
            command.Parameters.AddWithValue("@userid", userid);
            command.Parameters.AddWithValue("@paidfees", paidfees);
            command.Parameters.AddWithValue("@testtypeid", testtypeid);
            command.Parameters.AddWithValue("@islocked", islocked);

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

        static public bool UpdateTestAppointmentInfo(int testappointmentid, int localdrivinglicenseid, DateTime appointmentdate, int userid, float paidfees, int testtypeid, bool islocked)//Reduce the parameters later based on system requirements
        {
            bool ChangeWasMade = false;

            string query = @"Update TestAppointments
                                            set 
                                            AppointmentDate=@appointmentdate,
                                            LocalDrivingLicenseApplicationID=@localdrivinglicenseid,
                                            UserID=@userid,
                                            PaidFees=@paidfees,
                                            TestTypeID=@testtypeid,
                                            IsLocked=@islocked
                                           
                                            where TestAppointmentID=@testappointmentid;";  //i think i need just one parameter :IsLocked;
            SqlConnection connection = new SqlConnection(ClsDataAccessSetting.ConnectionString);
            SqlCommand command = new SqlCommand(query, connection);

            command.Parameters.AddWithValue("@localdrivinglicenseid", localdrivinglicenseid);
            command.Parameters.AddWithValue("@appointmentdate", appointmentdate);
            command.Parameters.AddWithValue("@userid", userid);
            command.Parameters.AddWithValue("@paidfees", paidfees);
            command.Parameters.AddWithValue("@testtypeid", testtypeid);
            command.Parameters.AddWithValue("@islocked", islocked);

            command.Parameters.AddWithValue("@testappointmentid", testappointmentid);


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
        static public bool DeleteTestAppointment(int testappointmentid)
        {
            bool ChangeWasMade = false;
            string query = @"delete from TestAppointments where TestAppointmentID=@testappointmentid";
            SqlConnection connection = new SqlConnection(ClsDataAccessSetting.ConnectionString);
            SqlCommand command = new SqlCommand(query, connection);
            command.Parameters.AddWithValue("@testappointmentid", testappointmentid);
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
        public static bool DoesApplicationHaveAnActiveAppointment(int localdrivinglicenseapplicationid)
        {
            bool wasFound = false;
            string query = @"select * from TestAppointments where LocalDrivingLicenseApplicationID=@localdrivinglicenseapplicationid and IsLocked=0;";
            SqlConnection connection = new SqlConnection(ClsDataAccessSetting.ConnectionString);
            SqlCommand command = new SqlCommand(query, connection);
            command.Parameters.AddWithValue("@localdrivinglicenseapplicationid", localdrivinglicenseapplicationid);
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
    

    }
}
