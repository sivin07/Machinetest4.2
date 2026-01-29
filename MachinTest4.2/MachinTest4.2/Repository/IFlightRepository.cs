using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using MachinTest4._2.Models;

namespace MachinTest4._2.Repository
{
    public interface IFlightRepository
    {

        //interface for login method admin
        bool Login(string username, string password);

        //interface  for option 1 list all  flight details

            List<FlightDetails> GetAllFlightDetails();
        //itface for option 2 search flight by id   
        FlightDetails GetFlightDetailsById(int flightDetailId);

        //interface  for option 3 add flight details
        bool AddFlightDetails(FlightDetails flightDetails, int adminId);



        bool UpdateFlightDetails(FlightDetails flightDetails);





    }
}
