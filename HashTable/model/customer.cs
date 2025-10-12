using System.Collections.Generic;

namespace Models
{
    public class Customer
    {
        public string MqlId { get; set; }
        public string SellerId { get; set; }
        public string SrId { get; set; }
        public string BusinessSegment { get; set; }
        public string LeadType { get; set; }
        public List<string> Products { get; set; } // Example: lead_behaviour_profile or products

        public Customer(string mqlId)
        {
            MqlId = mqlId;
            Products = new List<string>();
        }

        public void AddProduct(string product)
        {
            Products.Add(product);
        }
    }
}