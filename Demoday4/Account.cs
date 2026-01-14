using System;
using System.Collections.Generic;
using System.Text;

namespace Demoday4
{
    public struct Account
    {
        private double balance;
		//public Account(double intialbalance)
		//{
		//	balance = intialbalance;
		//}
		public double Balance
        {
            get => balance;
            set
            {
                if (value > 0)
                    balance = value;
            }
        }
        
        public void deposit(double amount)
        {
            if (amount > 0)
            {
                balance += amount;

                Console.WriteLine($"sucessful your balance now = {balance}");
            }
            
        }
		public void withdraw(double amount)
		{
			if (amount > 0&&balance-amount>0)
            {
                balance -= amount;
				Console.WriteLine($"sucessful your balance now = {balance}");
			}
				
		}
	}
}
