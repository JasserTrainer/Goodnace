namespace Midonate.Models
{
    public class DonationRecord
    {
        public Donations Donations { get; set; }    
        public User User { get; set; }
        public ItemCategory ItemCategory { get; set; }
        
        public Items items { get; set; }
    }
}
