using System;
namespace quiz{
    class quiz{
        //Variables
        string answer;
        
        static void question1(){
        Console.WriteLine("Which langauge is used to structure a webpage?");
        string answer = Console.ReadLine().ToLower();
        if(answer == "html"){
            Console.WriteLine("Correct");
        }else{
            Console.WriteLine("Try again");
        }
        }
        static void question2(){
        Console.WriteLine("Which langauge is used to style a webpage?");
         string answer = Console.ReadLine().ToLower();
        if(answer == "css"){
            Console.WriteLine("Correct");
        }else{
            Console.WriteLine("Try again");
        }
        }
        static void Main(string[] args){
            question1();
        }
    }
}
