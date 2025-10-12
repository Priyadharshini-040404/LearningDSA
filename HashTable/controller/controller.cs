using Models;

namespace Controllers
{
    public class CustomerController
    {
        private HashMap<string, Customer> hashMap;

        public CustomerController(HashMap<string, Customer> hashMap)
        {
            this.hashMap = hashMap;
        }

        // Add or update a customer from CSV row
        public void AddOrUpdateCustomer(string mqlId, string product)
        {
            var customer = hashMap.Get(mqlId);
            if (customer == null)
                customer = new Customer(mqlId);

            customer.AddProduct(product);
            hashMap.Put(mqlId, customer);
        }

        public void RemoveCustomer(string mqlId)
        {
            hashMap.Remove(mqlId);
        }


        public Customer GetCustomer(string mqlId)
        {
            return hashMap.Get(mqlId);
        }
    }
}