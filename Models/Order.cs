using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations.Schema;
using System.Linq;
using System.Threading.Tasks;

namespace AuraPerfume.Models
{

    public enum OrderStatus {Pending , AcceptedByVendor , ReadyForPickup , PickUp , InTransit , Deliverd , Cancelled}


    public class Order
    {
        public String Id {get; set;}
        [ForeignKey(nameof(CustomerId))]
        public String CustomerId {get; set;} 
        public String VendorId {get; set;}
        public String DriverId {get; set;}
        public decimal TotalAmountJOD {get; set;}
        public decimal DeliveryFeeJOD {get;set;}
        public OrderStatus orderStatus {get;set;} =OrderStatus.Pending;
        public String DeliveryAddressText {get;set;} =String.Empty; 
        public String DeliveryPincode {get; set;} =String.Empty; 
        public DateTime CreatedAt {get;set;} =DateTime.UtcNow;
        public User Customer {get;set;} =null!; 
        [ForeignKey(nameof(VendorId))]
        public VendorProfile vendorProfile {get;set;} =null!; 
        [ForeignKey(nameof(DriverId))]
        public DriverProfile driverProfile {get;set;} =null!; 

    }
}