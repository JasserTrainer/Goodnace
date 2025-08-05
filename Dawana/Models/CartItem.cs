using System;
using System.Collections.Generic;

// Code scaffolded by EF Core assumes nullable reference types (NRTs) are not used or disabled.
// If you have enabled NRTs for your project, then un-comment the following line:
// #nullable disable

namespace Midonate.Models
{
    public partial class CartItem
    {
        public int CartItem1 { get; set; }
        public int? CarId { get; set; }
        public int? ItemId { get; set; }
        public int? Qtn { get; set; }

        public virtual Cart Car { get; set; }
    }
}
