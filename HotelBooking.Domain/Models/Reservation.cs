using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace HotelBooking.Domain.Models
{
    public class Reservation
    {
        public int Id { get; set; }
        public Room Room { get; set; }
        public DateTime StartDate { get; set; } = DateTime.Now;
        public DateTime EndTime { get; set; }
    }
}
