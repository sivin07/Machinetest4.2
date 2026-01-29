using MachinTest4._2.Models;
using MachinTest4._2.Repository;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace MachinTest4._2.Service
{
    public class FlightService : IFlightService
    {
        private readonly IFlightRepository _repository;

        public FlightService()
        {
            _repository = new FlightRepository();   
        }

        public bool Login(string username, string password)
        {
            // Business rules can be added later
            return _repository.Login(username, password);
        }

        public List<FlightDetails> GetAllFlightDetails()
        {
            return _repository.GetAllFlightDetails();

        }

        public bool AddFlightDetails(FlightDetails flightDetails, int adminId)
        {
            return _repository.AddFlightDetails(flightDetails, adminId);
        }


        public FlightDetails GetFlightDetailsById(int flightDetailId)
        {
            return _repository.GetFlightDetailsById(flightDetailId);
        }



        public bool UpdateFlightDetails(FlightDetails flightDetails)
        {
            return _repository.UpdateFlightDetails(flightDetails);
        }






    }
}