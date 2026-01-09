using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace ConsoleApp1
{
    public abstract class ICustomerObserver
    {
        public abstract void Update(string state);
    }

    public class NormalCustomer : ICustomerObserver
    {
        public override void Update(string state)
        {
            Console.WriteLine("Normal Customer: " + state);
        }
    }

    public class SpecialCustomer : ICustomerObserver
    {
        public override void Update(string state)
        {
            Console.WriteLine("Special Customer: " + state);
        }
    }

    public class Company
    {
        private List<ICustomerObserver> customers = new List<ICustomerObserver>();
        private string state;

        public void Subscribe(ICustomerObserver c)
        {
            customers.Add(c);
        }

        public void Unsubscribe(ICustomerObserver c)
        {
            customers.Remove(c);
        }

        public void NotifyObservers(string state)
        {
            foreach(ICustomerObserver c in customers)
            {
                c.Update(state);
            }
        }

        public void SetState(string state)
        {
            this.state = state;
            NotifyObservers(state);
        }
    }

    class Program
    {
        static void Main(string[] args)
        {
            ICustomerObserver normalCustomer = new NormalCustomer();
            ICustomerObserver specialCustomer = new SpecialCustomer();
            Company company = new Company();

            company.Subscribe(normalCustomer);
            company.Subscribe(specialCustomer);
            company.Unsubscribe(specialCustomer);
            company.SetState("Available");

            Console.ReadLine();
        }
    }
}
