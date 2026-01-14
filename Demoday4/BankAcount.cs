using System;
using System.Collections.Generic;
using System.Text;

namespace Demoday4
{
    public struct BankAcount
    {

        //private string acountnumber;
        private double balance;//private for using here not seen in another please
		public BankAcount(string _acountnumber, double _balance)//initialize date
		{
			accountnumber = _acountnumber;
			balance = _balance;
		}
		
        public string accountnumber { get; }//automatic property
        public  double Balance { get=>balance;  } //atomatic property using for get balance 
        public double Deposit(double amount)
        {
            if (amount > 0)
                 balance += amount;
            return balance;
        }
		public double withdraw(double amount)
		{
			if (amount > 0 && balance - amount > 0)
			{
			     balance -= amount;
			}
			Console.WriteLine(" balance is less than that amount ");
            return balance;

		}

	}
}
