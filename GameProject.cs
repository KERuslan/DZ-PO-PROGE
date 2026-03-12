using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace ДЗ_1
{
    internal class PlayerProfile
    {
        public string PlayerName { get; }
        public int MaxLevel { get; set; }
        public int Score { get; set; }

        public PlayerProfile(string name, int maxLevel, int score)
        {
            PlayerName = name;
            MaxLevel = maxLevel;
            Score = score;
        }


    }
}