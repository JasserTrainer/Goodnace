using System;
using System.Collections.Generic;

// Code scaffolded by EF Core assumes nullable reference types (NRTs) are not used or disabled.
// If you have enabled NRTs for your project, then un-comment the following line:
// #nullable disable

namespace Midonate.Models
{
    public partial class Donations
    {
        public int DonationId { get; set; }
        public int? Userid { get; set; }
        public int? ItemId { get; set; }
        public DateTime? Date { get; set; }
        public bool? IsApproved { get; set; }
        public int? AddedQtn { get; set; }

        public virtual Items Item { get; set; }
        public virtual User User { get; set; }
    }
}
