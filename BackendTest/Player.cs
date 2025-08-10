using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace BackendTest
{
     class Player
     {
        // Property
        public string Name { get; set; }
        public int Health { get; private set; }
        public bool HasPotion { get; private set; }
        
        // Constructor
        public Player(string name = "Player")
        {
            this.Name = name;
            this.Health = 3;
            this.HasPotion = true;
        }

        // Method for use potion, what it does?
        // Once this instance method called, it regens the pleayer health by one and set the potion to false after using,
        // Once use if the user use the potion again, it remind the user that there is no potion left,
        // if the user health is still 3 if notify the user that his health is still full
        public void UsePotion()
        {
            if (HasPotion && Health < 3)
            {
                Health++;
                HasPotion = false;
                Console.WriteLine($"{Name} used a magical potion and restored 1 health! ");
            } else if (!HasPotion)
            {
                Console.WriteLine($"{Name} has no potion left!");
            } else
            {
                Console.WriteLine($"{Name}'s health is already full");
            }
        }
        
        // Method to decremenet health once lose the round
        public void LoseHealth()
        {
            Health--;
        }

        // Method to increment health once use potion
        public void Heal()
        {
            Health++;
        }
     }
}
