using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations.Schema;
using System.Linq;
using System.Threading.Tasks;

namespace AuraPerfume.Models
{
    public class Product
    {
        public String Id {get; set;}
        public String VendorId {get; set;}
        public String Title {get; set;} = String.Empty;
        public String Description{get; set;} =String.Empty;
        public decimal PriceJOD {get; set;}
        public int StockQuantity {get; set;}
        public String OilfactoryFamily {get; set;}= String.Empty;
        public String Concentration {get; set;} =String.Empty;
        public int BottleSizeML {get; set;}
        public bool IsActive {get; set;} = true; 
                [ForeignKey(nameof(VendorId))]

        public VendorProfile vendorProfile {get; set;} = null!;

        public ICollection<Product> Products {get;set;} = new List<Product>();

    }
}