using System;

namespace myBankSystem
{
class bank
{
	public int bankNumber=1039443097;
	public float balance;
	public void deposit(int depositMoney) {
		if(depositMoney != 0 ) {
			balance += depositMoney;
		} else {
			Console.WriteLine("You have 0 bucks");
		}
	}
	public void withdraw(float withdraw2) {
		if(withdraw2 != 0 ) {
			balance -= withdraw2;
		}
	}
	public bank() {
		balance = 0.00f;
	}
	static void Main(string[] args) {
		int choice=0;
		bank myBankAccount = null;
		Console.WriteLine("Bank Menu");
		Console.WriteLine("1 Create Account");
		Console.WriteLine("2 Deposit Money");
		Console.WriteLine("3 Withdraw Money");
		Console.WriteLine("4 Check Balance");
		Console.WriteLine("5 Exit program");
		while(choice != 5) {
			choice = Convert.ToInt32(Console.ReadLine());
			switch(choice) {
			case 1: {
				myBankAccount = new bank();
				Console.WriteLine("You bank number is: " + myBankAccount.bankNumber);
				Console.WriteLine("You balance is: "+ myBankAccount.balance);
				break;
			}
			case 2: {
				int pocketMoney = 1000;
				int MoneyDeposit;
				Console.WriteLine("How much you want to deposit: ");
				MoneyDeposit = Convert.ToInt32(Console.ReadLine());
				if(MoneyDeposit <= pocketMoney && myBankAccount != null) {
					myBankAccount.deposit(MoneyDeposit);
				} else {
					Console.WriteLine("You dont have enough money to complete this action");
				}
				break;
			}
			case 3: {
				float withdawCash;
				Console.WriteLine("How much do you want to withdraw: ");
				withdawCash = Convert.ToSingle(Console.ReadLine());
				if(myBankAccount != null && withdawCash <= myBankAccount.balance) {
					myBankAccount.withdraw(withdawCash);
				} else {
					Console.WriteLine("You do not have enough money");
				}
				break;
			}
			case 4: {
				Console.WriteLine("Your balance is: "+ myBankAccount.balance);
				break;
			}
			case 5: {
				return;
			}
			default:
				Console.WriteLine("Please pick between 1 and 5");
				break;
			}
		}
	}
}
}