using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;

namespace AuraPerfume.Models
{
    public class VendorProfile
    {
        public String Id {get; set;}
        public String UserId {get; set;}
        public String StoreName {get; set;}
        public String Slug {get; set;}
        public String City {get; set;}
        public decimal Rating {get; set;}= 5.00m;
        public bool IsVerified {get;set;} = false;
        public User user {get; set;} = null!;





    }
}