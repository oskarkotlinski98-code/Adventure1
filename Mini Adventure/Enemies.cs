using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Mini_Adventure
{
   

    internal class Enemies
    {
        public string MonsterName;
        public int HealthPoint;
        public int Damage;
        public int Loot;
        public int CurrentHealth;

        public string[] enemies = new string[] { "rat", "giant rat", "goblin", "dragon", "deer", "" };
        public Enemies()
        {


        
        }

        public void Attack(Player player)
        {
            player.CurrentHealth = -Damage;
            Console.WriteLine($"You attacked {player.Name} for {Damage}\n It's current health is:{player.CurrentHealth}/{player.HealthPoint}");
        }
    }
}
