using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;

namespace AuraPerfume.Models
{
    public class UserPortfolio
    {
        public String Id {get; set;}
        public String UserId {get; set;}
        public User user {get; set;} = null!;

    }
}