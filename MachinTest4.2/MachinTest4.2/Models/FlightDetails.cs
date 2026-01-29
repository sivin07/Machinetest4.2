using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace MachinTest4._2.Models
{
    public class FlightDetails
    {
        public int FlightDetailId { get; set; }

        // ✅ REQUIRED FOR ADD / UPDATE
        public int FlightId { get; set; }

        // Display / schedule fields
        public string DepartureAirport { get; set; }
        public DateTime DepartureDate { get; set; }
        public TimeSpan DepartureTime { get; set; }

        public string ArrivalAirport { get; set; }
        public DateTime ArrivalDate { get; set; }
        public TimeSpan ArrivalTime { get; set; }
    }
}
