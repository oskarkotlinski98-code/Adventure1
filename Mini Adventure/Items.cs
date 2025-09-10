using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Mini_Adventure
{
    public class Items
    {
        public string ItemName;
        public int Armor;
        public int Damage;
        public int Health;
        public int ItemCost;
        public Items(string ItemName ,int Armor, int Damage, int Health, int ItemCost)
        {
            this.ItemName = ItemName;
            this.Armor = Armor;
            this.Damage = Damage;
            this.Health = Health;
            this.ItemCost = ItemCost;
        }
    }
}
