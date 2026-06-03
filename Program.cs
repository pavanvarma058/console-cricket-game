using System.Threading;
using System.IO;
using System.Text.Json;
namespace console_cricket_game
{
    class CareerStats
    {
        public string PlayerName { get; set; } = "";
        public int MatchesPlayed { get; set; }
        public int MatchesWon { get; set; }
        public int TotalRuns { get; set; }
        public int HighestScore { get; set; }
        public List<MatchRecord> MatchHistory { get; set; } = new List<MatchRecord>();
    }

    class MatchRecord
    {
        public DateTime Date { get; set; }
        public int Overs { get; set; }
        public int Target { get; set; }
        public int Score { get; set; }
        public string Result { get; set; } = "";
    }
    internal class Program
    {
        // The game concept is inspired from Stick Cricket Super League (https://play.google.com/store/apps/details?id=com.sticksports.spl2&hl=en&pli=1) 
        static void Main(string[] args)
        {
            // used this below line because emojis are not working in my pc while running the code in the terminal
            Console.OutputEncoding = System.Text.Encoding.UTF8;
            Console.WriteLine("=================================");
            Console.WriteLine("   CONSOLE CRICKET GAME   ");
            Console.WriteLine("=================================");

            Console.WriteLine();

            Console.WriteLine("Press Enter to continue....");

            string input = Console.ReadLine();

            if (!string.IsNullOrEmpty(input)) {
                Console.WriteLine("Exiting game...!");
                return;
            }

            Console.Clear();

            Console.WriteLine("========== MAIN MENU ==========");
            Console.WriteLine("1. Quick Match");
            Console.WriteLine("2. Career Mode");
            Console.WriteLine("3. Match History");
            Console.WriteLine("4. Exit");

            Console.WriteLine();

            Console.Write("Enter your choice: ");
            int userChoice;
            if(!int.TryParse(Console.ReadLine(), out userChoice))
            {
                Console.WriteLine("Invalid input!");
                Thread.Sleep(1500);
                return;
            }

            switch (userChoice) {
                case 1:
                    StartQuickMatch();
                    break;
                case 2:
                    StartCareerMode();
                    break;
                case 3:
                    CareerStats career = loadCareer();
                    ShowMatchHistory(career);
                    break;
                case 4:
                    ExitGame();
                    return;
                default:
                    Console.WriteLine("Invalid Input");
                    break;
            }
            Console.ReadLine();
        }

        static void StartQuickMatch()
        {
            Console.Clear();
            Console.WriteLine("Preparing Quick Match...");
            Thread.Sleep(2000);
            Console.Clear();
            Console.WriteLine("Starting Quick Match...");

            int totalOvers = 2;
            int ballsPerOver = 6;
            int totalBalls = totalOvers * ballsPerOver;

            int score = 0;
            int wicketsLeft = 3;

            Random random = new Random();
            int target = random.Next(20, 35);

            Thread.Sleep(2000);
            Console.Clear();
            Console.WriteLine("===== Quick Match =====");
            Console.WriteLine("Target Score : " + target);
            Console.WriteLine("Overs: " + totalOvers);
            Console.WriteLine("Wickets: " + wicketsLeft);
            Console.WriteLine("-----------------------------------");
            Console.WriteLine("Press ENTER to start batting...");
            Console.ReadLine();

            matchGamePlay(target, totalBalls, ref score, ref wicketsLeft, random);
        }

        static void matchGamePlay(int target, int totalBalls, ref int score, ref int wicketsLeft, Random random)
        {
            for (int ball = 1; ball <= totalBalls && wicketsLeft > 0; ball++) 
            {
                Console.Clear();
                Console.WriteLine("Target: " + target);
                Console.WriteLine("Score: " + score);
                Console.WriteLine("Wickets: " + wicketsLeft);
                Console.WriteLine("Balls : " + (totalBalls - ball + 1));
                
                Console.WriteLine();

                Console.WriteLine("Choose your shot:");
                Console.WriteLine("1. Defensive");
                Console.WriteLine("2. Back Foot");
                Console.WriteLine("3. Advance");
                Console.WriteLine();
                Console.Write("Enter choice: ");
                int playerShotChoice;
                if (!int.TryParse(Console.ReadLine(), out playerShotChoice))
                {
                    Console.WriteLine("Invalid input!");
                    Thread.Sleep(1500);
                    return;
                }

                if (playerShotChoice < 1 || playerShotChoice > 3)
                {
                    Console.WriteLine("Invalid shot!! ❌");
                    Thread.Sleep(1500);
                    continue;
                }

                int outcome = random.Next(1, 101);

                // Output for Defensive
                if (playerShotChoice == 1) 
                {
                    if(outcome <= 60)
                    {
                        Console.WriteLine("Dot Ball");
                    }
                    else if(outcome <= 90)
                    {
                        score += 1;
                        Console.WriteLine("1 run");
                    }
                    else
                    {
                        wicketsLeft--;
                        Console.WriteLine("OUT! ☝️");
                    }
                }
                // Output for Back Foot
                else if(playerShotChoice == 2)
                {
                    if(outcome <= 30)
                    {
                        Console.WriteLine("Dot Ball");
                    }
                    else if(outcome <= 55)
                    {
                        score += 1;
                        Console.WriteLine("1 run");
                    }
                    else if(outcome <= 75)
                    {
                        score += 2;
                        Console.WriteLine("2 runs");
                    }
                    else if(outcome <= 90)
                    {
                        score += 4;
                        Console.WriteLine("Four!! 🔥🥳");
                    }
                    else
                    {
                        wicketsLeft--;
                        Console.WriteLine("OUT! ☝️");
                    }
                }
                // Output for Advance
                else
                {
                    if (outcome <= 20)
                    {
                        Console.WriteLine("That's a Miss, Dot Ball!!");
                    }
                    else if (outcome <= 45)
                    {
                        score += 4;
                        Console.WriteLine("Four!! 🔥🥳");
                    }
                    else if (outcome <= 75)
                    {
                        score += 6;
                        Console.WriteLine("Six!!🔥🔥");
                    }
                    else
                    {
                        wicketsLeft--;
                        Console.WriteLine("OUT! ☝️");
                    }
                }

                // checking score
                // Some emojis taken from https://emojicombos.com/wicket
                if (score >= target)
                {
                    Console.WriteLine("You Won the MATCH! 🏏🏆🇮🇳🌟");
                    Thread.Sleep(2000);
                    return;
                }

                Thread.Sleep(2000);
            }

            // End Scoreboard
            Console.Clear();
            Console.WriteLine("======== Match Over ========");
            Console.WriteLine("Target : " + target);
            Console.WriteLine("Score: " + score);
            Console.WriteLine("-----------------------------");

            if(score >= target)
            {
                Console.WriteLine("You WON the MATCH! 🏏🏆🇮🇳🌟");
            }
            else
            {
                Console.WriteLine("You LOST the MATCH 😥😑");
            }

            Console.WriteLine();

            Console.WriteLine("Press ENTER to exit the game...");
            return;
        }

        static CareerStats loadCareer()
        {
            if (!File.Exists("career.json"))
            {
                return new CareerStats();
            }
            string json = File.ReadAllText("career.json");
            return JsonSerializer.Deserialize<CareerStats>(json) ?? new CareerStats();
        }

        static void saveCareer(CareerStats career)
        {
            string json = JsonSerializer.Serialize(career, new JsonSerializerOptions { WriteIndented = true });
            File.WriteAllText("career.json", json);
        }

        static void StartCareerMode()
        {
            CareerStats career = loadCareer();

            // Asking player name to save 
            if (string.IsNullOrWhiteSpace(career.PlayerName))
            {
                Console.Clear();
                Console.WriteLine("Welcome to Career Mode!");
                Console.Write("Enter your name: ");
                career.PlayerName = Console.ReadLine() ?? "";
                saveCareer(career);
            }

            while (true)
            {
                Console.Clear();
                Console.WriteLine("======== Career Mode ========");
                Console.WriteLine("Player : " + career.PlayerName);
                Console.WriteLine("Matches Played : " + career.MatchesPlayed);
                Console.WriteLine("Matches Won : " + career.MatchesWon);
                Console.WriteLine("Total Runs : " + career.TotalRuns);
                Console.WriteLine("Highest Score : " + career.HighestScore);
                
                Console.WriteLine();

                Console.WriteLine("1. Play Match");
                Console.WriteLine("2. View Match History");
                Console.WriteLine("3. Exit");
                Console.Write("Enter choice: ");

                int playerChoice;
                if (!int.TryParse(Console.ReadLine(), out playerChoice))
                {
                    Console.WriteLine("Invalid input!");
                    Thread.Sleep(1500);
                    return;
                }

                switch (playerChoice)
                {
                    case 1:
                        selectOversAndPlay(career);
                        break;
                    case 2:
                        ShowMatchHistory(career);
                        break;
                    case 3:
                        ExitGame();
                        return;
                }
            }
        }

        static void selectOversAndPlay(CareerStats career)
        {
            Console.Clear();
            Console.WriteLine("Select Overs: ");
            Console.WriteLine("1. 2 Overs");
            Console.WriteLine("2. 5 Overs");
            Console.WriteLine("3. 10 Overs");
            Console.Write("Enter choice: ");

            int playerOverChoice;
            if (!int.TryParse(Console.ReadLine(), out playerOverChoice))
            {
                Console.WriteLine("Invalid input!");
                Thread.Sleep(1500);
                return;
            }

            int overs;

            if(playerOverChoice == 1)
            {
                overs = 2;
            }
            else if(playerOverChoice == 2)
            {
                overs = 5;
            }
            else if(playerOverChoice == 3)
            {
                overs = 10;
            }
            else
            {
                return;
            }
            startCareerMatch(overs, career);
        }

        static void startCareerMatch(int overs, CareerStats career)
        {
            int balls = overs * 6;
            int wicketsLeft = 3;
            int score = 0;

            Random random = new Random();
            int target = random.Next(overs * 10, overs * 15);

            Console.Clear();
            Console.WriteLine("======== Career Match ========");
            Console.WriteLine("Overs : " + overs);
            Console.WriteLine("Target : " + target);
            Console.WriteLine();
            Console.WriteLine("Press ENTER to start batting...");
            Console.ReadLine();

            matchGamePlay(target, balls, ref score, ref wicketsLeft, random);

            // updating career stats
            career.MatchesPlayed++;
            career.TotalRuns += score;

            string result;

            if(score >= target)
            {
                result = "Win";
            }
            else
            {
                result = "Loss";
            }

            if(result == "Win")
            {
                career.MatchesWon++;
            }

            if(score > career.HighestScore)
            {
                career.HighestScore = score;
            }

            career.MatchHistory.Add(new MatchRecord
            {
                Date = DateTime.Now,
                Overs = overs,
                Target = target,
                Score = score,
                Result = result
            });

            saveCareer(career);
        }

        static void ShowMatchHistory(CareerStats career)
        {
            Console.Clear();
            Console.WriteLine("======== Match History ========");

            if(career.MatchHistory.Count == 0)
            {
                Console.WriteLine("No matches played yet.");
            }
            else
            {
                foreach(var match in career.MatchHistory)
                {
                    Console.WriteLine(
                        $"{match.Date:dd-MM-yyyy} | " +
                        $"{match.Overs} Overs | " +
                        $"Target: {match.Target} | " +
                        $"Score: {match.Score} | " +
                        $"{match.Result}"
                    );
                }
            }
            Console.WriteLine();

            Console.WriteLine("Press ENTER to return...");
            Console.ReadLine();
        }

        static void ExitGame()
        {
            Console.Clear();
            Console.WriteLine("Thank you for playing the Cricket Game!");
            Console.WriteLine("Exiting the application...");
            Thread.Sleep(1500);
            return;
        }
    }
}