using System;
using System.Collections.Generic;
using System.ComponentModel.Design;
using System.Text;

namespace Demoday4
{
    public struct Studen
    {

        private string id;
        private string name;
        private double grade;
		public Studen(string _id, string _name, double _grade)
		{
			id = _id;
			name = _name;
			if (_grade > 0 && _grade < 100)
				grade = _grade;
		}
		// id is string as it must not do an opearation on it
		public string Id { get => id; }
		public string Name
        {
            get => name;
            set => name = value;

        }
		public double Grade
        {
            get=>grade;
            set
            {
                if (value > 0 && value < 100)
                    grade = value;
            }
        }
       
        public void IsPassed(string id) 
        {
            if (this.id == id)
            {
                if (this.grade < 60)
					Console.WriteLine("false");
				Console.WriteLine("true");
            }
            else
                Console.WriteLine("that member is not exist");
           
        }





    }
}
