using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace BackendTest
{
    class Game
    {
        // Field Declaration or Private instance variables
        private Player player;
        private Player computer;
        private Random random;

        // Don't need this constructor since its only repeating the same constructor as the below code
        // If i use this one would make a constructor chaining approach which chaind to main one
        // With the constructor with the default value
        //public Game()
        //{
        //    player = new Player();
        //    computer = new Player("Computer");
        //    random = new Random();
        //}

        // Constructor with default value
        public Game(string playerName = "Player")
        {
            player = new Player(playerName);
            computer = new Player("Computer");
            random = new Random();
        }

        // Method or function on how the rock, paper, scissor game behave
        public void Play()
        {
            // Use while loop to check if both the player and the computer have enough health to continue playing the game 
            // If false the loop terminate and continue the control flow statement
            while (player.Health > 0 && computer.Health > 0)
            {
                Console.WriteLine("\nChoose your move:");
                Console.WriteLine("1. Rock ");
                Console.WriteLine("2. Paper ");
                Console.WriteLine("3. Scissors ");
                Console.WriteLine("4. Use Potion ");

                //string playerinput = Console.ReadKey();
                //string computerinput = random.Next(1, 4);//random generated

                Console.Write("Enter your choice (1-4): ");
                string input = Console.ReadLine();

                // Validation for input field
                if (!int.TryParse(input, out int playerChoiceInt) || playerChoiceInt < 1 || playerChoiceInt > 4)
                {
                    Console.WriteLine("Invalid input. Try Again. ");
                    continue;
                }

                choice playerChoice = (choice)playerChoiceInt;

                // Logic if the player use potion call the method usePotion and it regenetes it health and continue the loop
                if (playerChoice == choice.potion)
                {
                    player.UsePotion();
                    Console.WriteLine($"Remaning Health - {player.Name}: {player.Health}, Computer: {computer.Health}");
                    continue;
                }

                choice computerChoice = (choice)random.Next(1, 4);
               
                // Display the player and computer choice
                Console.WriteLine($"{player.Name} chose {playerChoice}");
                Console.WriteLine($"Computer chose {computerChoice}");

                // Declare result variable call the method Checkwinner to check who won between the player choice and computer choice
                // if the result 0 = its a tie
                // if the result 1 = player win
                // if the result -1 = computer win
                int result = CheckWinner(playerChoice, computerChoice);

                // Control flow statement on what happen of the result
                if (result == 1)
                {
                    // Display the player win the round and decrement the computer health
                    Console.WriteLine($"{player.Name} won this turn! ");
                    computer.LoseHealth();
                }
                else if (result == -1)
                {

                    // Handle potential auto potion use
                    if (player.Health == 1 && player.HasPotion)
                    {
                        bool usePotion = random.Next(0, 2) == 1; // 50% chance
                        if (usePotion)
                        {
                            player.UsePotion();
                            Console.WriteLine($"The magical potion saved {player.Name} from death!");
                            continue;
                        }
                        else
                        {
                            player.LoseHealth();
                            Console.WriteLine("Computer won this turn!");
                        }
                    }
                    else
                    {
                        player.LoseHealth();
                        Console.WriteLine("Computer won this turn!");
                    }
                }
                else
                {
                    Console.WriteLine("This round is a tie");
                }

                Console.WriteLine($"Remaining Health - {player.Name}: {player.Health}, Computer: {computer.Health}");

            }
            // Logic to check who won the game
            if (player.Health > 0)
            {
                Console.WriteLine($"\n{player.Name} Wins! Congratulations!");
            }
            else
            {
                Console.WriteLine("\nComputer Wins! Game over");
            }
        }

        private int CheckWinner(choice playinput, choice cominput)
        {
            // it's a tie
            if (playinput == cominput)
                return 0;
            
            // player winning condition
            if ((playinput == choice.rock && cominput == choice.scissor) ||
                (playinput == choice.paper && cominput == choice.rock) ||
                (playinput == choice.scissor && cominput == choice.paper))
                    return 1;
            
            // else if none of the player condition is true, then the computer the round
            return -1;
        }
    }
}
