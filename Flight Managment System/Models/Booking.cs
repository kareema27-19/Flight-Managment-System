using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Flight_Managment_System.Models
{
    public class Booking
    {
     public int bookingId { get; set; }// system generated
     public int passengerId { get; set; }// copied
     public int flightId { get; set; }// copied
     public int seatNumber { get; set; }// system generated
     public string bookingDate { get; set; }// user input
     public decimal totalPrice { get; set; }// caculated
     public string status { get; set; }//default value


    }
}
