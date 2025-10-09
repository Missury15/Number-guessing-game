using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading;
using System.Threading.Tasks;

namespace Vypocet_Uloh_Na_Pohyb
{
    internal class Program
    {
        static void Main(string[] args)
        {
            Console.Title = "NumberGuessingGame";
            Console.ForegroundColor = ConsoleColor.Yellow;
            
            int test = 8;
      //      int rnd = ...
            
            
            while (true)
            {
            
            int choice = Convert.ToInt32(Console.ReadLine());
            
            if (choice == test)  {

          
          break;
          
          }
         
         else {
            
         Console.WriteLine("Try again");
            
            }
            }
            
            Console.WriteLine("You guessed the number!");
            

   
            

                Console.ReadKey();
            
        }
    }
}
