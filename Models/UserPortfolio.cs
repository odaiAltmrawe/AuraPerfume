using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;

namespace AuraPerfume.Models
{
    public class UserPortfolio
    {
        public Guid Id {get; set;}
        public Guid UserId {get; set;}
        public User user {get; set;} = null!;

    }
}