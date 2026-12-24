using System;
using System.Linq;
class HelloWorld {
	static bool verifyEmail(string email) {
		string[] domains = {"@gmail.com","@hotmail.com"};
		bool isEmailValid = false;
		foreach(string domain in domains) {
			if(email.EndsWith(domain)) {
				isEmailValid = true;
				break;
			}
		}
		if(isEmailValid==true) {
			Console.WriteLine("Email is valid!");
		} else {
			Console.WriteLine("Email is invalid");
		}
		return isEmailValid;
	}
	static bool verifyNUmber(string number) {
		bool isNumberValid = false;
		if(number.Length == 7 || number.Length == 15) {
		    isNumberValid = true;
			Console.WriteLine("Number is valid!");
		}
		return isNumberValid;
	}
	static bool verifyPassword(string password) {
		bool  isPasswordValid = false;

		if (password.Length >= 8) {
			if (password.Any(char.IsUpper)) {
				if (password.Any(char.IsLower)) {
					if (password.Any(char.IsDigit)) {
						if (password.Any(ch => !char.IsLetterOrDigit(ch))) {
							isPasswordValid = true;
						} else {
							Console.WriteLine("Password must contain at least one special character.");
						}
					} else {
						Console.WriteLine("Password must contain at least one digit.");
					}
				} else {
					Console.WriteLine("Password must contain at least one lowercase letter.");
				}
			} else {
				Console.WriteLine("Password must contain at least one uppercase letter.");
			}
		} else {
			Console.WriteLine("Password must be at least 8 characters long.");
		}

		if (isPasswordValid) {
			Console.WriteLine("Password is valid!");
		}
        return isPasswordValid;
	}
	static void Main() {
	    bool validEmail = false;
	    bool validNumber = false;
	    bool validPassword;
	    string input;
	    string password;
	    do{
	        Console.WriteLine("Write your email/number: ");
		    input = Console.ReadLine();
		    
		    if(input.Contains("@")){
		        validEmail = verifyEmail(input);
		    }else if(input.All(char.IsDigit)){
		        validNumber = verifyNUmber(input);
		    }else{
		        Console.WriteLine("Invalid number/email.");
		    }
		    if(!validNumber && !validEmail){
		        Console.WriteLine("Invalid email/number");
		    }
	    }while(!validEmail && !validNumber);
	    do{
		Console.WriteLine("Write your password: ");
		 password = Console.ReadLine();
		 validPassword = verifyPassword(password);
		 if(validPassword == false){
		     Console.WriteLine("Your password is invalid. Try again!");
		 }
	    }while(!validPassword);
}
}