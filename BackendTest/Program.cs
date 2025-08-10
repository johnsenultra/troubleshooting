using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace BackendTest
{
    enum choice
    {
         rock = 1, paper, scissor, potion
    }
     class Program
     {
        static void Main(string[] args)
        {

            string name;
            bool validInput;

            // Use do while loop, so if the game run it only run first the for getting the player name
            do
            {
                Console.WriteLine("Welcome to Game");
                Console.Write("Enter your Name: ");
                name = Console.ReadLine();
                validInput = name.All(char.IsLetter);

                // Input validation
                if (!validInput)
                {
                    Console.WriteLine("Please enter alphabetical letters only! ");
                }

            } while (!validInput);

            // Create a new instance of the Game class with the player's name
            // Call the Play method to start the game
            Game game = new Game(name);
            game.Play();
            Console.ReadLine(); 
            
        }
     }
}
