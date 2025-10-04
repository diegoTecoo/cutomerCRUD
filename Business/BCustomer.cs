using System.Collections.Generic;
using Data;
using Entity;

namespace Business
{
    public class BCustomer
    {
        public List<Customer> Read()
        {
            return (new DCustomer()).Read();
        }

        public void Create(Customer customer)
        {
            (new DCustomer()).Create(customer);
        }

        public void Update(Customer customer)
        {
            (new DCustomer()).Update(customer);
        }

        public void Delete(int customerId)
        {
            (new DCustomer()).Delete(customerId);
        }

    }
}
