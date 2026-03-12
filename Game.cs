using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace ДЗ_1
{
    internal class Game
    {
        private PlayerProfile currentPlayer;
        private PlayerFileManager fileManager;
        private LeaderboardManager leaderboardManager;

        public Game()
        {
            fileManager = new PlayerFileManager();
            leaderboardManager = new LeaderboardManager();
        }

        public void Run()
        {
            var players = fileManager.LoadPlayers();

            Console.Write("Введите имя игрока: ");
            string name = Console.ReadLine();

            currentPlayer = players.FirstOrDefault(p => p.PlayerName == name);

            if (currentPlayer == null)
            {
                currentPlayer = new PlayerProfile(name, 1, 0);
                players.Add(currentPlayer);
                fileManager.SavePlayers(players);
            }

            bool isPlaying = true;
            while (isPlaying)
            {
                Console.WriteLine($"Доступные уровни: 1..{currentPlayer.MaxLevel}");
                int level = GetValidLevel(currentPlayer.MaxLevel);
                PlayLevel(level);
                leaderboardManager.UpdateLeaderboard(currentPlayer);
                fileManager.SavePlayers(players);
                Console.WriteLine($"Текущие данные: Игрок {currentPlayer.PlayerName}, Макс. уровень {currentPlayer.MaxLevel}, Счёт {currentPlayer.Score}.");
                isPlaying = ShowMenu();
            }


            leaderboardManager.DisplayLeaderboard();
        }

        private int GetValidLevel(int maxLevel)
        {
            int level;
            bool isValid;

            do
            {
                Console.Write($"Введите уровень (1..{maxLevel}): ");
                string input = Console.ReadLine();
                isValid = int.TryParse(input, out level) && level >= 1 && level <= maxLevel;

                if (!isValid)
                {
                    Console.WriteLine("Некорректный ввод. Попробуйте снова");
                }
            } while (!isValid);

            return level;
        }

        private void PlayLevel(int level)
        {
            int maxNumber = GetMaxNumberForLevel(level);

            Random random = new Random();
            int secretNumber = random.Next(1, maxNumber + 1);

            Console.WriteLine($"Я загадал число от 1 до {maxNumber}. Попробуй угадать");

            int guess;
            bool isGuessed = false;

            while (!isGuessed)
            {
                Console.Write("Твой вариант: ");
                string input = Console.ReadLine();

                if (int.TryParse(input, out guess))
                {
                    if (guess < secretNumber)
                    {
                        Console.WriteLine("Больше.");
                    }
                    else if (guess > secretNumber)
                    {
                        Console.WriteLine("Меньше.");
                    }
                    else
                    {
                        Console.WriteLine("Поздравляю! Ты угадал!");
                        isGuessed = true;
                    }
                }
                else
                {
                    Console.WriteLine("Пожалуйста, введи число");
                }
            }

            int points = level * level * 10;
            currentPlayer.Score += points;

            if (level == currentPlayer.MaxLevel && currentPlayer.MaxLevel < 5)
            {
                currentPlayer.MaxLevel++;
            }

            Console.WriteLine($"Ты получил {points} очков!");
        }

        private int GetMaxNumberForLevel(int level)
        {
            switch (level)
            {
                case 1: return 10;
                case 2: return 50;
                case 3: return 100;
                case 4: return 250;
                case 5: return 1000;
                default: return 10;
            }
        }

        private bool ShowMenu()
        {
            while (true)
            {
                Console.WriteLine("1 - Выбрать уровень");
                Console.WriteLine("2 - Выйти");
                Console.Write("Твой выбор: ");

                string choice = Console.ReadLine();

                if (choice == "1")
                {
                    return true;
                }
                else if (choice == "2")
                {
                    return false;
                }
                else
                {
                    Console.WriteLine("Некорректный выбор. Попробуй снова");
                }
            }
        }
    }
}