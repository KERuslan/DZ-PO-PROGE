using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.IO;

namespace ДЗ_1
{
    internal class PlayerFileManager
    {
        private const string PlayersFileName = "players.txt";
           public List<PlayerProfile> LoadPlayers()
           {
                var players = new List<PlayerProfile>();

                if (!File.Exists(PlayersFileName))
                    return players;

                string[] lines = File.ReadAllLines(PlayersFileName);
                string currentName = null;
                int? currentMaxLevel = null;
                int? currentScore = null;

                foreach (string line in lines)
                {
                    if (line == "---")
                    {
                        if (currentName != null && currentMaxLevel != null && currentScore != null)
                        {
                            players.Add(new PlayerProfile(currentName, currentMaxLevel.Value, currentScore.Value));
                        }
                        currentName = null;
                        currentMaxLevel = null;
                        currentScore = null;
                    }
                    else if (line.StartsWith("PlayerName: "))
                    {
                        currentName = line.Substring("PlayerName: ".Length);
                    }
                    else if (line.StartsWith("MaxLevel: "))
                    {
                        string value = line.Substring("MaxLevel: ".Length);
                        if (int.TryParse(value, out int level))
                            currentMaxLevel = level;
                    }
                    else if (line.StartsWith("Score: "))
                    {
                        string value = line.Substring("Score: ".Length);
                        if (int.TryParse(value, out int score))
                            currentScore = score;
                    }
                }

                if (currentName != null && currentMaxLevel != null && currentScore != null)
                {
                    players.Add(new PlayerProfile(currentName, currentMaxLevel.Value, currentScore.Value));
                }

                return players;
            }

            public void SavePlayers(List<PlayerProfile> players)
            {
                var lines = new List<string>();

                for (int i = 0; i < players.Count; i++)
                {
                    lines.Add($"PlayerName: {players[i].PlayerName}");
                    lines.Add($"MaxLevel: {players[i].MaxLevel}");
                    lines.Add($"Score: {players[i].Score}");

                    if (i < players.Count - 1)
                        lines.Add("---");
                }

                File.WriteAllLines(PlayersFileName, lines);
            }
    }
}
