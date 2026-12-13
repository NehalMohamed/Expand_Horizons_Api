using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace ITravelApp.Data.Models.Bookings.Client
{
    public class BookingContactInfoDto
    {
        public string? client_name { get; set; }
        public string? client_email { get; set; }
        public string? client_phone { get; set; }
        public string? client_nationality { get; set; }
    }
}
