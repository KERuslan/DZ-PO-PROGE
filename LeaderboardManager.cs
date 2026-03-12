using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.IO;

namespace ДЗ_1
{
    internal class LeaderboardManager
    {
        private const string LeaderboardFileName = "leaderboard.txt";

        public void UpdateLeaderboard(PlayerProfile player)
        {
            var leaderboard = LoadLeaderboard();
            var existing = leaderboard.FirstOrDefault(p => p.PlayerName == player.PlayerName);

            if (existing != null)
            {
                existing.MaxLevel = player.MaxLevel;
                existing.Score = player.Score;
            }
            else
            {
                leaderboard.Add(new PlayerProfile(player.PlayerName, player.MaxLevel, player.Score));
            }
            var sorted = leaderboard.OrderByDescending(p => p.Score).ToList();
            SaveLeaderboard(sorted);
        }

        private List<PlayerProfile> LoadLeaderboard()
        {
            var leaderboard = new List<PlayerProfile>();

            if (!File.Exists(LeaderboardFileName))
            {
                Console.WriteLine("Файл leaderboard.txt не найден. Создание нового");
                return leaderboard;
            }

            string[] lines = File.ReadAllLines(LeaderboardFileName);
            string currentName = null;
            int? currentLevel = null;
            int? currentScore = null;

            foreach (string line in lines)
            {
                if (line == "---")
                {
                    if (currentName != null && currentLevel != null && currentScore != null)
                    {
                        leaderboard.Add(new PlayerProfile(currentName, currentLevel.Value, currentScore.Value));
                    }
                    currentName = null;
                    currentLevel = null;
                    currentScore = null;
                }
                else if (line.StartsWith("PlayerName: "))
                {
                    currentName = line.Substring("PlayerName: ".Length);
                }
                else if (line.StartsWith("Level: "))
                {
                    string value = line.Substring("Level: ".Length);
                    if (int.TryParse(value, out int level))
                        currentLevel = level;
                }
                else if (line.StartsWith("Score: "))
                {
                    string value = line.Substring("Score: ".Length);
                    if (int.TryParse(value, out int score))
                        currentScore = score;
                }
            }
            if (currentName != null && currentLevel != null && currentScore != null)
            {
                leaderboard.Add(new PlayerProfile(currentName, currentLevel.Value, currentScore.Value));
            }

            return leaderboard;
        }

        private void SaveLeaderboard(List<PlayerProfile> leaderboard)
        {
            var lines = new List<string>();

            for (int i = 0; i < leaderboard.Count; i++)
            {
                lines.Add($"PlayerName: {leaderboard[i].PlayerName}");
                lines.Add($"Level: {leaderboard[i].MaxLevel}");
                lines.Add($"Score: {leaderboard[i].Score}");

                if (i < leaderboard.Count - 1)
                    lines.Add("---");
            }

            File.WriteAllLines(LeaderboardFileName, lines);
        }

        public void DisplayLeaderboard()
        {
            var leaderboard = LoadLeaderboard();

            Console.WriteLine("Уровень сложности задания: 3");
            Console.WriteLine("Таблица лидеров:");

            if (leaderboard.Count == 0)
            {
                Console.WriteLine("Пока нет игроков в таблице лидеров");
                return;
            }
            Console.WriteLine($"{"Игрок",-15} | {"Уровень",-7} | {"Счёт",-10}");

            foreach (var player in leaderboard)
            {
                Console.WriteLine($"{player.PlayerName,-15} | {player.MaxLevel,-7} | {player.Score,-10}");
            }
            Console.WriteLine();
        }
    }
}