using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.Text;

namespace Demoday4
{
    public struct PhoneBook
    {
        private string phonenumber;
		private string name;
		public PhoneBook(string _phonenumber, string _name)
		{
			phonenumber = _phonenumber;
			name = _name;
		}
		public void addmember(string _name, string newphonenumber)
		{
			if (name == _name)
			{
				Console.WriteLine("exist");
			}
			phonenumber = newphonenumber;
			name = _name;
			Console.WriteLine($"{_name}:{newphonenumber} succesfuly added to the book");
		}
		public void updatenumber(string _name, string newphonenumber)
		{
			if (name == _name)
			{   
				phonenumber = newphonenumber;
				Console.WriteLine("number is updated");
			}
			Console.WriteLine("that member is not exist to update it's phone number");
		}
		public string getphonenumber(string _name)
		{
			if (name == _name) {
				Console.WriteLine("exist");
				return $"phone number for {_name} is {phonenumber}  "; }
			return "that member is not exist";

		}
		public string getname(string phonenumber)
		{
			if (this.phonenumber == phonenumber)
			{
				Console.WriteLine("exist");
				return $"owner of number ${phonenumber} is {name}";
			}
			return "that number is not exist on the the book";

		}
		
		






	}
}
