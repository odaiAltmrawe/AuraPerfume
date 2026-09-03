using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;

namespace AuraPerfume.Models
{

    public enum UserRole {Customer , Vendor , Driver , Admin}


    public class User
    {
        public Guid Id {get; set;}
        public String Name {get; set ;} = String.Empty;
        public String PhoneNumber {get; set;}= String.Empty;
        public String PasswordHash {get; set;}= String.Empty;
        public UserRole Role {get;set;}
        public bool IsActive {get; set;} = true;
        public DateTime CreatedAt {get; set;} = DateTime.UtcNow;
        public DriverProfile? driverProfile {get;set;}
        public VendorProfile? vendorProfile{get; set;}
        public UserPortfolio? userPortfolio {get; set;}
        public ICollection<Order> OrderAsCustomer {get;set;} = new List<Order>();



    }
}