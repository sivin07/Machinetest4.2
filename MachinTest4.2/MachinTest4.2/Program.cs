using MachinTest4._2.Models;
using MachinTest4._2.Repository;
using MachinTest4._2.Service;
using Microsoft.Data.SqlClient;
using System;

namespace MachinTest4._2
{
    public class Program
    {

        static IFlightService flightService = new FlightService();
        static void Main(string[] args)
        {
          
            Console.WriteLine("     FLIGHT MANAGEMENT SYSTEM    ");
          

            if (Login())
            {
                ShowAdminDashboard();
            }
            else
            { 
                Console.WriteLine("\ninvalid credentials ");
                 Console.WriteLine("\ntry again");
            }

            Console.ReadKey();
        }
        #region admin

        static bool Login()
        {
            Console.Write("Username: ");
            string username = Console.ReadLine();

            Console.Write("Password: ");
            string password = Console.ReadLine();

            return flightService.Login(username, password);
        }
        #endregion

        #region adminpanel
        static void ShowAdminDashboard()
        {
            bool exit = false;

            while (!exit)
            {
                Console.WriteLine();
                
                Console.WriteLine("        ADMIN DASHBOARD           ");
     
                Console.WriteLine("1. List All Flight Details");
                Console.WriteLine("2. Search Flight By ID");
                Console.WriteLine("3. Add Flight Details");
                Console.WriteLine("4. Edit / Update Flight Details");
                Console.WriteLine("5. Exit");
                Console.WriteLine("---------------------------------");
                Console.Write("Enter your choice: ");

                int choice;
                bool isValidChoice = int.TryParse(Console.ReadLine(), out choice);

                if (!isValidChoice)
                {
                    Console.WriteLine("❌ Invalid input. Please enter a number.");
                    continue;
                }

                switch (choice)
                {
                    case 1:
                        HandleListAllFlights();
                        break;

                    case 2:
                        HandleSearchFlightById();
                        break;

                    case 3:
                        HandleAddFlightDetails();
                        break;

                    case 4:
                        HandleUpdateFlightDetails();
                        break;

                    case 5:
                        Console.WriteLine("Exiting system...");
                        exit = true;
                        break;

                    default:
                        Console.WriteLine("❌ Invalid choice. Please select between 1 and 5.");
                        break;
                }
            }
        }
        #endregion


        #region

        static void HandleListAllFlights()
        {
            var flights = flightService.GetAllFlightDetails();

            if (flights.Count == 0)
            {
                Console.WriteLine("No flight details available.");
                return;
            }

            Console.WriteLine();
            Console.WriteLine("FlightId | From → To | DepDate DepTime | ArrDate ArrTime");
            Console.WriteLine("-------------------------------------------------------");

            foreach (var flight in flights)
            {
                Console.WriteLine(
                    $"{flight.FlightDetailId} | " +
                    $"{flight.DepartureAirport} → {flight.ArrivalAirport} | " +
                    $"{flight.DepartureDate:yyyy-MM-dd} {flight.DepartureTime} | " +
                    $"{flight.ArrivalDate:yyyy-MM-dd} {flight.ArrivalTime}"
                );
            }
        }
        #endregion
        #region searc
            static void HandleSearchFlightById()
            {
                Console.Write("Enter Flight Detail ID: ");

                bool isValid = int.TryParse(Console.ReadLine(), out int flightDetailId);
                if (!isValid)
                {
                    Console.WriteLine("Invalid ID format.");
                    return;
                }

                var flight = flightService.GetFlightDetailsById(flightDetailId);

                if (flight == null)
                {
                    Console.WriteLine("Flight not found with given ID.");
                    return;
                }

                Console.WriteLine();
                Console.WriteLine("Flight Details");
                Console.WriteLine("-----------------------------");
                Console.WriteLine($"Flight ID        : {flight.FlightDetailId}");
                Console.WriteLine($"Departure Airport: {flight.DepartureAirport}");
                Console.WriteLine($"Departure Date   : {flight.DepartureDate:yyyy-MM-dd}");
                Console.WriteLine($"Departure Time   : {flight.DepartureTime}");
                Console.WriteLine($"Arrival Airport  : {flight.ArrivalAirport}");
                Console.WriteLine($"Arrival Date     : {flight.ArrivalDate:yyyy-MM-dd}");
                Console.WriteLine($"Arrival Time     : {flight.ArrivalTime}");
            }


        #endregion
        #region
        static void HandleAddFlightDetails()
        {
            Console.Write("Enter Departure Date (yyyy-mm-dd): ");
            if (!DateTime.TryParse(Console.ReadLine(), out DateTime depDate))
            {
                Console.WriteLine("Invalid date.");
                return;
            }

            Console.Write("Enter Departure Time (hh:mm): ");
            if (!TimeSpan.TryParse(Console.ReadLine(), out TimeSpan depTime))
            {
                Console.WriteLine("Invalid time.");
                return;
            }

            Console.Write("Enter Arrival Date (yyyy-mm-dd): ");
            if (!DateTime.TryParse(Console.ReadLine(), out DateTime arrDate))
            {
                Console.WriteLine("Invalid date.");
                return;
            }

            Console.Write("Enter Arrival Time (hh:mm): ");
            if (!TimeSpan.TryParse(Console.ReadLine(), out TimeSpan arrTime))
            {
                Console.WriteLine("Invalid time.");
                return;
            }

            var flightDetails = new FlightDetails
            {
                DepartureDate = depDate,
                DepartureTime = depTime,
                ArrivalDate = arrDate,
                ArrivalTime = arrTime
            };

            bool isAdded = flightService.AddFlightDetails(flightDetails, adminId: 1);

            Console.WriteLine(isAdded
                ? "Flight details added successfully."
                : "Unable to add flight details.");
        }


        #endregion
        #region
        static void HandleUpdateFlightDetails()
        {
            Console.Write("Enter Flight Detail ID to update: ");
            if (!int.TryParse(Console.ReadLine(), out int flightDetailId))
            {
                Console.WriteLine("Invalid ID.");
                return;
            }

            // Reuse Option 2 logic to check existence
            var existingFlight = flightService.GetFlightDetailsById(flightDetailId);
            if (existingFlight == null)
            {
                Console.WriteLine("Flight not found.");
                return;
            }

            Console.WriteLine("\nCurrent Details:");
            Console.WriteLine($"Departure Date : {existingFlight.DepartureDate:yyyy-MM-dd}");
            Console.WriteLine($"Departure Time : {existingFlight.DepartureTime}");
            Console.WriteLine($"Arrival Date   : {existingFlight.ArrivalDate:yyyy-MM-dd}");
            Console.WriteLine($"Arrival Time   : {existingFlight.ArrivalTime}");

            Console.Write("\nEnter New Departure Date (yyyy-mm-dd): ");
            if (!DateTime.TryParse(Console.ReadLine(), out DateTime depDate))
            {
                Console.WriteLine("Invalid date.");
                return;
            }

            Console.Write("Enter New Departure Time (hh:mm): ");
            if (!TimeSpan.TryParse(Console.ReadLine(), out TimeSpan depTime))
            {
                Console.WriteLine("Invalid time.");
                return;
            }

            Console.Write("Enter New Arrival Date (yyyy-mm-dd): ");
            if (!DateTime.TryParse(Console.ReadLine(), out DateTime arrDate))
            {
                Console.WriteLine("Invalid date.");
                return;
            }

            Console.Write("Enter New Arrival Time (hh:mm): ");
            if (!TimeSpan.TryParse(Console.ReadLine(), out TimeSpan arrTime))
            {
                Console.WriteLine("Invalid time.");
                return;
            }

            var updatedFlight = new FlightDetails
            {
                FlightDetailId = flightDetailId,
                DepartureDate = depDate,
                DepartureTime = depTime,
                ArrivalDate = arrDate,
                ArrivalTime = arrTime
            };

            bool isUpdated = flightService.UpdateFlightDetails(updatedFlight);

            Console.WriteLine(isUpdated
                ? "Flight details updated successfully."
                : "Unable to update flight details.");
        }


        #endregion

    }
}