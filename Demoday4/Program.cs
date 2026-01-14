namespace Demoday4
{
    internal class Program
    {
        static void Main(string[] args)
        {

			Console.WriteLine("1:student ");
			Studen student = new Studen("1234","amar",30);
			Console.WriteLine($"{student.Name}'s id ={student.Id} ");
			student.IsPassed("111");
			Console.WriteLine($"omar's = {student.Grade}");



			Console.WriteLine("=========================");
			Console.WriteLine("2:product ");
			Product product = new Product();
			Console.WriteLine(product.Name);
			Console.WriteLine(product.Price);
			Console.WriteLine(product.Quantity);

			Product product1 = new Product("chees",30.4,2);
			Console.WriteLine(product1.Name);
			Console.WriteLine($"{product1.Price}$");
			Console.WriteLine($"{product1.Quantity} piece");
			Console.WriteLine($"total price = {product1.Gettotalprice()}");



			Console.WriteLine("=========================");
			Console.WriteLine("3:Account ");
			Account account = new Account();
			account.Balance = 10;
			Console.WriteLine(account.Balance);
			account.deposit(9.7);
			account.withdraw(10);



			Console.WriteLine("=========================");
			Console.WriteLine("4:BankAcount ");
			BankAcount bankAcount = new BankAcount("12345",5000.5);
			Console.WriteLine(bankAcount.accountnumber);
			Console.WriteLine(bankAcount.Balance);
			Console.WriteLine(bankAcount.Deposit(3000));
			Console.WriteLine(bankAcount.withdraw(10000));




			Console.WriteLine("=========================");
			Console.WriteLine("5:PhoneBook ");
			PhoneBook phoneBook = new PhoneBook("01564534263","mohamed");
			Console.WriteLine(phoneBook.getphonenumber("omar"));
			Console.WriteLine(phoneBook.getname("0102030405060"));
			phoneBook.updatenumber("mohamed", "0102030405060");
			Console.WriteLine(phoneBook.getphonenumber("mohamed"));
			phoneBook.updatenumber("omar", "0102030405060");
			phoneBook.addmember("amal", "01166524367");






			Console.WriteLine("=========================");
			Console.WriteLine("6:ShoppingCart ");
			ShoppingCart s = new ShoppingCart(2);
			s[1] = 1;
			Console.WriteLine(s[0]);
			Console.WriteLine(s.gettotal());
			s[0] = 4;
			Console.WriteLine(s.gettotal());

			ShoppingCart s1 = new ShoppingCart(2);
			s1[1] = 3;
			Console.WriteLine(s1[0]);
			Console.WriteLine(s1.gettotal());
			s1[0] = 4;
			Console.WriteLine(s1.gettotal());
			s1.ApplyDiscount(10);


		}
	}
}
