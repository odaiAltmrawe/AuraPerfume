using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;

namespace AuraPerfume.Models
{
    public class Post
    {
        public String Id {get;set;} 
        public String CustomerId {get;set;}
        public String Content  {get;set;} = String.Empty;
        public int LongevityRating  {get;set;}
        public int SillageRating  {get;set;}
        public DateTime CreatedAt  {get;set;} = DateTime.UtcNow;
        public User Customer  {get;set;} = null!;

    }
}