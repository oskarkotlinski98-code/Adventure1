using System.Xml.Linq;
using static System.Net.Mime.MediaTypeNames;

namespace Mini_Adventure
{
    internal class Program
    {


        static void Main(string[] args)
        {
            bool correctClass = false;
            Player player = new Player();


            Console.WriteLine("In this adventure your goal is to reach castle at the end of the road");
            Console.WriteLine("This quest won't be easy, path is covered with various monster and other weird things\n");
            while (!correctClass)
            {
                Console.WriteLine("Chose your class between Rogue/Warrior/Wizard");
                player = new Player(Console.ReadLine().ToLower());
                if (player.PlayerClass == "Rogue" || player.PlayerClass == "Warrior" || player.PlayerClass == "Wizard")
                {
                    correctClass = true;
                    Console.WriteLine($"You chose the class : {player.PlayerClass}");
                    Console.WriteLine($"Your starting stats are \nHealth Points:{player.HealthPoint}\nDamage:{player.Damage} \nGold:{player.Gold} \nEnergy:{player.Energy}");

                }
            }

            Console.WriteLine("Chose your name");
            player.Name = Console.ReadLine();
            player.ShowStats();
            Console.WriteLine("Your adventure is beginning now");


            bool isPlayerAlive = player.CurrentHealth > 0;
            while (isPlayerAlive)
            {
                Console.WriteLine("In your view there's a small village");
                Console.WriteLine("It seems like there's few places here that could be worth a visit");
                Console.WriteLine("You've spotted\n1.Blacksmith\n2.Tavern\n3.Scout tower\n4.Leave\nYou may only visit one location before you have to leave town.");

                string townAnswer = Console.ReadLine().ToLower();
                while (townAnswer != "blacksmith" && townAnswer != "tavern" && townAnswer != "scout tower")
                {
                    townAnswer = Console.ReadLine().ToLower();
                    Console.WriteLine(townAnswer);
                }


                    switch (townAnswer)
                    {
                        case "blacksmith":
                            Console.WriteLine("Welcome adventurer! Are you looking for equipment? (Y/N)");
                            bool blacksmithAnswer = Console.ReadLine().ToLower() == "y";
                            if (blacksmithAnswer)
                            {
                                Items Item = new Items("Leather vest", 1, 0, 10, 10);
                                Items Item2 = new Items("Iron Helm", 1, 0, 0, 7);
                                Items Item3 = new Items("dagger", 0, 1, 0, 7);
                                Items Item4 = new Items("Long Sword", 0, 2, 0, 10);
                                Console.WriteLine($"I've got these items for sale:\n 1.{Item.ItemName} it costs {Item.ItemCost}gold");
                                Console.WriteLine($"2.{Item2.ItemName} it cost{Item2.ItemCost}\n 3.{Item3.ItemName} it costs {Item3.ItemCost}\n4.{Item4.ItemName} it costs {Item4.ItemCost}");
                                Console.WriteLine($"You've got {player.Gold} gold, What would you like to buy");
                                Console.ReadLine().ToLower();

                                break;
                            }

                            break;

                        case "tavern":
                            Console.WriteLine("Hey there , you look awful! Hahaha...\n Would you like a drink? Y/N");
                            bool tavernAnswer = Console.ReadLine().ToLower() == "y";
                            if (tavernAnswer)
                            {

                            }
                            break;


                        case "scout tower":
                            break;
                    }







                    if (isPlayerAlive == false)
                    {
                        Console.WriteLine("You've died! Would you like to try again? Y/N");
                        string playAgain = Console.ReadLine().ToLower();
                        if (playAgain == "y")
                        {
                            isPlayerAlive = true;
                        }
                    }

                }
            }

        }
    }




