using Flight_Managment_System.Models;
using System.Reflection;
using System.Security.Cryptography.X509Certificates;
using System.Threading.Channels;

namespace Flight_Managment_System
{

    public class Program
    {
        public static FlightContext context = new FlightContext();
        //easy 01 - Passenger Registration
        public static void RegisterPassenger()

        {
            Console.WriteLine("Register new Passenger");

            Console.WriteLine("Enter passenger Name");
            string name = Console.ReadLine();

            Console.WriteLine("enter passengerEmail");
            string email = Console.ReadLine();

            Console.WriteLine("enter passengerPhone");
            string phone = Console.ReadLine();

            Console.WriteLine("enter passportNumber");
            string passportNumber = Console.ReadLine();

            Console.WriteLine("enter passengerNationality");
            string nationality = Console.ReadLine();

            int passengerId = context.Passengers.Count + 1;

            context.Passengers.Add(new Passenger
            {
                PassengerId = passengerId,
                PassengerName = name,
                passengerEmail = email,
                passengerPhone = phone,
                passportNumber = passportNumber,
                nationality = nationality
            });

            // context.Passengers.Add(new Passenger(passengerId, name, email, phone, passportNumber, nationality));
            //passengers.Add(new Passenger(passengerId, name, email, phone, passportNumber, nationality));

            Console.WriteLine($"Passenger regesration is successfuly.Assigned ID:{passengerId}");
        }

        //==================================================================

        // easy 02 add a new pilot

        public static void addPilot(List<Pilot> pilots)
        {
            Console.WriteLine("add new pilot");

            Console.WriteLine("enter pilot Name");
            string name = Console.ReadLine();

            Console.WriteLine("enter pilotPhone ");
            string phone = Console.ReadLine();

            Console.WriteLine("enter licenseNumber"); ;
            string licenseNumber = Console.ReadLine();

            Console.WriteLine("enter flightHours");
            int flightHours = int.Parse(Console.ReadLine());

            Console.WriteLine("enter isAvailable");
            bool isAvailable = bool.Parse(Console.ReadLine());

            int pilotId = context.Pilots.Count + 1;

            context.Pilots.Add(new Pilot
            {

                pilotName = name,
                pilotId = pilotId,
                pilotPhone = phone,
                licenseNumber = licenseNumber,
                flightHours = flightHours,
                isAvailable = isAvailable,

            });
            Console.WriteLine("pilot add is successflly .Assigned ID: {pilotId}");

        }

        //=====================================================================

        // easy 03  Add an Aircraft

        public static void AddAircraft(List<Aircraft>aircraft)
        {

            Console.WriteLine("enter new aircraft");

            Console.WriteLine("enter model");
            string model = Console.ReadLine();

            Console.WriteLine("enter totalseats");
            int totalseats = int.Parse(Console.ReadLine());

            Console.WriteLine("enter isOperational");
            bool isOperational = bool.Parse(Console.ReadLine());

            int aircraftId = context.Aircrafts.Count + 1;

            context.Aircrafts.Add(new Aircraft
            {
                aircraftId = aircraftId,
                model = model,
                totalSeats = totalseats,
                isOperational = isOperational,

            });

            Console.WriteLine($"aircraft add is successflly . Assigned ID: {aircraftId}");

            //======================================================================

            // easy 04 View All Flights

            public static void ViewAllFlights(List<Flight> flights)
            {
            Console.WriteLine("\n== All registered flights==");

            
            if (flights.Count == 0)
            {
                Console.WriteLine("No flightts have been scheduled yet.");
                return;

                foreach (Flight flight in flights)
                {
                    Console.WriteLine(" Scheduled Flights");
                    Console.WriteLine($"Flight Code    : {flight.flightCode}");
                    Console.WriteLine($"Origin         : {flight.origin}");
                    Console.WriteLine($"Destination    : {flight.destination}");
                    Console.WriteLine($"Departure Date : {flight.departureDate}");
                    Console.WriteLine($"Departure Time : {flight.departureTime}");
                    Console.WriteLine($"AvailableSeats : {flight.availableSeats}");
                    Console.WriteLine($"Ticket Price   : {flight.ticketPrice}");
                    Console.WriteLine($"Status         : {flight.status}");
                }

                Console.WriteLine("All flights have been displayed successfully.");

                //=======================================================

                //medium 05 Schedule a Flight


            }


        }
      
            



    }






