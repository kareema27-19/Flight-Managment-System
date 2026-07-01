using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Flight_Managment_System.Models
{
    public class Flight
    {
        public int flightId {  get; set;}// system generated
        public string flightCode { get; set;}// system generated
        public int aircraftId { get; set;}// copied
        public int pilotId { get; set;}// copied
        public string origin { get; set; }// system generated
        public string destination { get; set; }//system generated
        public string departureDate { get; set;}// system generated
        public string departureTime { get; set; }//system generated
        public decimal ticketPrice { get; set; }//system generated
        public int availableSeats { get; set; }// copied
        public string status { get; set; }// defualt value
        public string flightDuration { get; set; }// calculated
         

    }
}
