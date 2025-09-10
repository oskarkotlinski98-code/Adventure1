using System;
using System.Collections.Generic;
using System.Linq;
using System.Security.Claims;
using System.Text;
using System.Threading.Tasks;
using static System.Net.Mime.MediaTypeNames;

namespace Mini_Adventure
{
    public class Player
    {
        public string PlayerClass;
        public string Name;
        public int HealthPoint;
        public int Energy = 15;
        public int Damage;
        public int Gold;
        public int CurrentHealth;
        public int Armor;
        public Player(string playerClass)
        {

            if (playerClass == "wizard")
            {
                PlayerClass = "Wizard";
                HealthPoint = 50;
                CurrentHealth = 50;
                Damage = 10;
                Gold = 10;
                Armor = 3;
            }

            else if (playerClass == "rogue")
            {
                PlayerClass = "Rogue";
                HealthPoint = 70;
                CurrentHealth = 70;
                Damage = 7;
                Gold = 10;
                Armor = 4;
            }
            else if (playerClass == "warrior")
            {
                PlayerClass = "Warrior";
                HealthPoint = 100;
                CurrentHealth = 50;
                Damage = 4;
                Gold = 10;
                Armor = 5;
            }
        }


        public Player()
        {

        }
        public void ShowStats()
        {
            Console.WriteLine($"\nName:{Name}\nCurrent health:{CurrentHealth}/{HealthPoint}\nDamage:{Damage}\nGold:{Gold}");
        }

        public void Attack(Enemies e)
        {
           e.CurrentHealth = -Damage;
            Console.WriteLine($"You attacked {e.MonsterName} for {Damage}\n It's current health is:{e.CurrentHealth}/{e.HealthPoint}");
        }
        public void Heal()
        {
            CurrentHealth += 15;
            Console.WriteLine($"You've healed yourself for 15 Health. Your current health is {CurrentHealth}/{HealthPoint}");
        }
        public void BuyItem(Items i)
        {
            
        }


    }
}

