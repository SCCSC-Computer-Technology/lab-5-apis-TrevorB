using Cpt206SqlServer;
using Microsoft.EntityFrameworkCore.ChangeTracking;
using System.Collections.Concurrent;
using System.Linq;

namespace NorthwindWebApi.Repositories
{
    public class CustomerRepository : ICustomerRepository
    {
        //create a cache for storing customers
        private static ConcurrentDictionary<string, Customer>? customerCache;

        private NorthwindContext db;

        public CustomerRepository(NorthwindContext _db)
        {
            db = _db;

            //init our cache

            if (customerCache is null)
            {
                customerCache = new ConcurrentDictionary<string, Customer>(db.Customers.ToDictionary(c => c.CustomerId));
            }
        }

        // CREATE
        public async Task<Customer?> CreateAsync(Customer c)
        {
            //normalize the id to uppercase to ensure consistency
            c.CustomerId = c.CustomerId.ToUpper();

            EntityEntry<Customer> added = await db.Customers.AddAsync(c);
            //affected should be 1 if the add was successful
            int affected = await db.SaveChangesAsync();

            if (affected == 1)
            {
                //we added customer to the database, now add it to the cache
                if (customerCache is null)
                {
                    return c;
                }

                return customerCache.AddOrUpdate(c.CustomerId, c, (id, oldValue) => c);
            }

            else return null;
        }


        //retrieve all info from the cache instead of the database

        public Task<IEnumerable<Customer>> RetrieveAllAsync()
        {
            return Task.FromResult(customerCache is null ? Enumerable.Empty<Customer>() : customerCache.Values);
        }


        public Task<Customer?> RetrieveAsync(string id)
        {
            //search for the id
            id = id.ToUpper(); //normalize the id to uppercase to ensure consistency
            if (customerCache is null)
            {
                return Task.FromResult<Customer?>(null);
            }
            customerCache.TryGetValue(id, out Customer? customer);
            return Task.FromResult<Customer?>(customer);
        }


        private Customer? UpdateCache(string id, Customer customer)
        {
            Customer? old;

            if (customerCache is not null)
            {
                if (customerCache.TryGetValue(id, out old))
                {
                    if (customerCache.TryUpdate(id, customer, old))
                    {
                        return customer;
                    }
                }
            }

            return null;
        }


        public async Task<Customer?> UpdateAsync(string id, Customer c)
        {
            id = id.ToUpper(); //normalize the id to uppercase to ensure consistency
            c.CustomerId = c.CustomerId.ToUpper();
            //find the existing customer in the database
            Customer? existing = await db.Customers.FindAsync(id);
            if (existing == null)
            {
                return null;
            }
            //update the properties of the existing customer with the new values
            db.Entry(existing).CurrentValues.SetValues(c);
            int affected = await db.SaveChangesAsync();
            if (affected == 1)
            {
                //update the cache
                return UpdateCache(id, c);
            }
            else return null;
        }

        public async Task<bool?> DeleteAsync(string id)
        {
            id = id.ToUpper();

            Customer? customer = db.Customers.Find(id);

            if (customer is null)
            {
                // we did not find the customer
                return false;
            }

            db.Customers.Remove(customer); // remove the customer from the database

            int affected = await db.SaveChangesAsync();

            if (affected == 1)
            {
                // one row deleted
                if (customer is null) return false;

                return customerCache.TryRemove(id, out customer);
            }
            else
            {
                return false;
            }
        }



    }

}