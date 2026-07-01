using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Flight_Managment_System.Models
{
    public class Pilot
    {
        public string pilotName { get; set; }// user input
        public int pilotId { get; set; }// system generated
        public string pilotPhone { get; set; }// user input
        public string licenseNumber { get; set; }// user input
        public int flightHours { get; set; }// copied from other object
        public bool isAvailable { get; set; }//default value
        }
}
