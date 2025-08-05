using System;
using System.Collections.Generic;

// Code scaffolded by EF Core assumes nullable reference types (NRTs) are not used or disabled.
// If you have enabled NRTs for your project, then un-comment the following line:
// #nullable disable

namespace Midonate.Models
{
    public partial class User
    {
        public User()
        {
            Cart = new HashSet<Cart>();
            Donations = new HashSet<Donations>();
            Order = new HashSet<Order>();
        }

        public int UserId { get; set; }
        public string FirstName { get; set; }
        public string LastName { get; set; }
        public string Phone { get; set; }
        public string Passsword { get; set; }
        public string Email { get; set; }
        public int? UserTypeId { get; set; }
        public string Pio { get; set; }

        public virtual UserType UserType { get; set; }
        public virtual ICollection<Cart> Cart { get; set; }
        public virtual ICollection<Donations> Donations { get; set; }
        public virtual ICollection<Order> Order { get; set; }
    }
}
