using MachinTest4._2.Models;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace MachinTest4._2.Service
{
    public interface IFlightService
    {
        bool Login(string username, string password);

        List<FlightDetails> GetAllFlightDetails();

        FlightDetails GetFlightDetailsById(int flightDetailId);

        bool AddFlightDetails(FlightDetails flightDetails, int adminId);


        bool UpdateFlightDetails(FlightDetails flightDetails);


       






    }
}
