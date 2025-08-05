using System;
using System.Collections.Generic;

// Code scaffolded by EF Core assumes nullable reference types (NRTs) are not used or disabled.
// If you have enabled NRTs for your project, then un-comment the following line:
// #nullable disable

namespace Midonate.Models
{
    public partial class Items
    {
        public Items()
        {
            Donations = new HashSet<Donations>();
        }

        public int ItemId { get; set; }
        public string Name { get; set; }
        public int? ItemcategoryId { get; set; }
        public string BarCode { get; set; }
        public int? Qantity { get; set; }
        public double? Price { get; set; }
        public string Image { get; set; }
        public string Description { get; set; }
        public string PhoneNumber { get; set; }

        public virtual ItemCategory Itemcategory { get; set; }
        public virtual ICollection<Donations> Donations { get; set; }
    }
}
