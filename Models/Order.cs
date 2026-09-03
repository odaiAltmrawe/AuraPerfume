using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;

namespace AuraPerfume.Models
{

    public enum OrderStatus {Pending , AcceptedByVendor , ReadyForPickup , PickUp , InTransit , Deliverd , Cancelled}


    public class Order
    {
        public Guid Id {get; set;}
        public Guid CustomerId {get; set;} 
        public Guid VendoreId {get; set;}
        public Guid DriverId {get; set;}
        public decimal TotalAmountJOD {get; set;}
        public decimal DeliveryFeeJOD {get;set;}
        public OrderStatus orderStatus {get;set;} =OrderStatus.Pending;
        public String DeliveryAddressText {get;set;} =String.Empty; 
        public String DeliveryPincode {get; set;} =String.Empty; 
        public DateTime CreatedAt {get;set;} =DateTime.UtcNow;
        public User Customer {get;set;} =null!; 
        public VendorProfile vendorProfile {get;set;} =null!; 
        public DriverProfile driverProfile {get;set;} =null!; 

    }
}