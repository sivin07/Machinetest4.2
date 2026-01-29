using MachinTest4._2.Models;
using Microsoft.Data.SqlClient;
using System;
using System.Collections.Generic;
using System.Data;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace MachinTest4._2.Repository
{
    public class FlightRepository : IFlightRepository
    {
        #region


        public bool Login(string username, string password)
        {
            using (SqlConnection con = DbConnection.GetConnection())
            {
                using (SqlCommand cmd = new SqlCommand("sp_AdminLogin", con))
                {
                    cmd.CommandType = CommandType.StoredProcedure;

                    cmd.Parameters.AddWithValue("@Username", username);
                    cmd.Parameters.AddWithValue("@Password", password);

                    con.Open();

                    int result = (int)cmd.ExecuteScalar();

                    return result == 1;
                }
            }
        }
        #endregion

        #region list all flight details
        public List<FlightDetails> GetAllFlightDetails()
        {
            List<FlightDetails> flights = new List<FlightDetails>();

            using (SqlConnection connection = DbConnection.GetConnection())
            using (SqlCommand command = new SqlCommand("sp_GetAllFlightDetails", connection))
            {
                command.CommandType = CommandType.StoredProcedure;
                connection.Open();

                using (SqlDataReader reader = command.ExecuteReader())
                {
                    while (reader.Read())
                    {
                        flights.Add(new FlightDetails
                        {
                            FlightDetailId = reader.GetInt32(0),
                            DepartureAirport = reader.GetString(1),
                            DepartureDate = reader.GetDateTime(2),
                            DepartureTime = reader.GetTimeSpan(3),
                            ArrivalAirport = reader.GetString(4),
                            ArrivalDate = reader.GetDateTime(5),
                            ArrivalTime = reader.GetTimeSpan(6)
                        });
                    }
                }
            }

            return flights;
        }
        #endregion
        #region
        public FlightDetails GetFlightDetailsById(int flightDetailId)
        {
            FlightDetails flight = null;

            using (SqlConnection connection = DbConnection.GetConnection())
            using (SqlCommand command = new SqlCommand("sp_GetFlightDetailsById", connection))
            {
                command.CommandType = CommandType.StoredProcedure;
                command.Parameters.AddWithValue("@FlightDetailId", flightDetailId);

                connection.Open();

                using (SqlDataReader reader = command.ExecuteReader())
                {
                    if (reader.Read())
                    {
                        flight = new FlightDetails
                        {
                            FlightDetailId = reader.GetInt32(0),
                            DepartureAirport = reader.GetString(1),
                            DepartureDate = reader.GetDateTime(2),
                            DepartureTime = reader.GetTimeSpan(3),
                            ArrivalAirport = reader.GetString(4),
                            ArrivalDate = reader.GetDateTime(5),
                            ArrivalTime = reader.GetTimeSpan(6)
                        };
                    }
                }
            }

            return flight;
        }
        #endregion
        #region add flight details

        public bool AddFlightDetails(FlightDetails flightDetails, int adminId)
        {
            using (SqlConnection connection = DbConnection.GetConnection())
            using (SqlCommand command = new SqlCommand("sp_AddFlightDetails", connection))
            {
                command.CommandType = CommandType.StoredProcedure;

                command.Parameters.AddWithValue("@DepDate", flightDetails.DepartureDate);
                command.Parameters.AddWithValue("@DepTime", flightDetails.DepartureTime);
                command.Parameters.AddWithValue("@ArrDate", flightDetails.ArrivalDate);
                command.Parameters.AddWithValue("@ArrTime", flightDetails.ArrivalTime);
                command.Parameters.AddWithValue("@CreatedBy", adminId);

                connection.Open();
                int result = Convert.ToInt32(command.ExecuteScalar());

                return result == 1;
            }
        }

        #endregion

        #region update flight details

        public bool UpdateFlightDetails(FlightDetails flightDetails)
        {
            using (SqlConnection connection = DbConnection.GetConnection())
            using (SqlCommand command = new SqlCommand("sp_UpdateFlightDetails", connection))
            {
                command.CommandType = CommandType.StoredProcedure;

                command.Parameters.AddWithValue("@FlightDetailId", flightDetails.FlightDetailId);
                command.Parameters.AddWithValue("@DepDate", flightDetails.DepartureDate);
                command.Parameters.AddWithValue("@DepTime", flightDetails.DepartureTime);
                command.Parameters.AddWithValue("@ArrDate", flightDetails.ArrivalDate);
                command.Parameters.AddWithValue("@ArrTime", flightDetails.ArrivalTime);

                connection.Open();
                int result = Convert.ToInt32(command.ExecuteScalar());

                return result == 1;
            }
        }





        #endregion



    }

}