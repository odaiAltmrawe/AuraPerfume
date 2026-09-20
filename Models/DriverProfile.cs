using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;

namespace AuraPerfume.Models
{
    public class DriverProfile
    {
        public String  Id {get; set;}
        public String  UserId {get; set;}
        public String VehicleType {get; set;} = String.Empty;
        public String LicensePlate{get; set;} = String.Empty;
        public bool IsAvailable{get; set;}= false;
        public double CurrentLatitude {get; set;}
        public double CurrentLongitude {get; set;}
        public User user {get; set;} = null!;


    }
}