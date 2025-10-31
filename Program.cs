using System.Reflection.Metadata.Ecma335;

namespace Fallen_into_the_Abyss {
    internal class Program {
        private static Player silas = new Player();
        private static Companion armaros = new Companion();
        private static Level currentLevel = new GroundLevel();
        private static RandomScene randomScene = new RandomScene();
        private static RandomFight randomFight = new RandomFight();
        private static LastStretch lastStretch = new LastStretch();
        private static bool showLevelDescription = true;

        static void Main(string[] args) {
            armaros.Silas = silas;
            randomScene.Silas = silas;
            randomScene.Armaros = armaros;
            randomFight.Silas = silas;
            randomFight.Armaros = armaros;
            lastStretch.Silas = silas;

            Console.WriteLine("======== FALLEN INTO THE ABYSS ========");
            Console.WriteLine("Long ago, two unfortunate souls have been captured and dragged down into a cursed place they call 'The Abyss.'\n" +
                "Nobody knows where this place came from, and why it was trying to destroy everything that the Heavens held dear.\n" +
                "On one sunny day, Silas, the third human to be born into the Garden of Eden, was captured and taken by The Abyss.\n" +
                "A young naive angel by the name of Armaros, the then guardian of the Heavenly Gates, wanted to help the poor human.\n" +
                "As altruistic as his intentions were, Armaros came to the rescue too late to catch Silas,\n" +
                "and before he knew it, they were both falling deeper...\n" +
                "...and deeper...\n" +
                "...and deeper.\n");

            InitializeLevel(currentLevel);

            GameLoop();
        }

        static void GameLoop() {
            bool gameRunning = true;

            while (gameRunning) {
                if (showLevelDescription) {
                    currentLevel.ShowDescription();
                    showLevelDescription = false;
                }

                if (silas.Health <= 0 || silas.HOPE <= 0) {
                    Console.WriteLine("=== GAME OVER ===");
                    Console.WriteLine("Your journey ends here in the abyss...");
                    break;
                }

                if (ShouldActivateLastStretch()) {
                    ActivateLastStretch();
                    gameRunning = false;
                    continue;
                }

                DisplayAvailableActions();

                string input = Console.ReadLine().ToLower();
                Console.WriteLine();

                if (input == "quit") {
                    gameRunning = false;
                    continue;
                }

                ProcessInput(input);
                CheckLevelCompletion();

                Console.WriteLine();
            }
        }

        static void DisplayAvailableActions() {
            Console.WriteLine();
            Console.WriteLine("=== AVAILABLE ACTIONS ===");

            if (currentLevel is SeaLevel) {
                Console.WriteLine("1 - Swim fast");
                Console.WriteLine("2 - Swim slowly");
                Console.WriteLine("3 - Give up swimming");
                Console.WriteLine("4 - Press on");
            } else if (currentLevel is FreeFall) {
                Console.WriteLine("1 - Fly with Armaros");
                Console.WriteLine("2 - Continue falling");
            } else if (currentLevel is GroundLevel) {
                if (randomFight.hasFightHappened && !randomFight.isFightOver) {
                    Console.WriteLine("1 - Attack the creatures");
                    Console.WriteLine("2 - Run away from fight");
                } else {
                    Console.WriteLine("1 - Walk carefully");
                    Console.WriteLine("2 - Run forward");
                    Console.WriteLine("3 - Fly with Armaros");
                    Console.WriteLine("4 - Take a rest");
                    Console.WriteLine("5 - Hug Armaros");
                    Console.WriteLine("6 - Armaros comforts Silas");
                    Console.WriteLine("7 - Armaros heals Silas");
                }
            }

            Console.WriteLine("quit - Exit game");
            Console.Write("Choose an action: ");
        }

        static void ProcessInput(string input) {
            if (currentLevel is GroundLevel && randomFight.hasFightHappened && !randomFight.isFightOver) {
                switch (input) {
                    case "1":
                        randomFight.Attack();
                        break;
                    case "2":
                        randomFight.Run();
                        break;
                    default:
                        Console.WriteLine("Unknown action. Please try again.");
                        break;
                }
                CheckLevelCompletion();
                return;
            }

            switch (input) {
                case "1":
                    if (currentLevel is SeaLevel seaLevel1) {
                        seaLevel1.SwimFast();
                    } else if (currentLevel is FreeFall freeFall1) {
                        freeFall1.Fly();
                    } else if (currentLevel is GroundLevel groundLevel1) {
                        groundLevel1.Walk();
                    }
                    break;

                case "2":
                    if (currentLevel is SeaLevel seaLevel2) {
                        seaLevel2.SwimSlow();
                    } else if (currentLevel is FreeFall freeFall2) {
                        freeFall2.Fall();
                    } else if (currentLevel is GroundLevel groundLevel2) {
                        groundLevel2.Run();
                    }
                    break;

                case "3":
                    if (currentLevel is SeaLevel seaLevel3) {
                        seaLevel3.GiveUp();
                    } else if (currentLevel is GroundLevel groundLevel3) {
                        groundLevel3.Fly();
                    }
                    break;

                case "4":
                    if (currentLevel is SeaLevel seaLevel4) {
                        seaLevel4.PressOn();
                    } else if (currentLevel is GroundLevel groundLevel4) {
                        groundLevel4.Rest();
                        armaros.Purify(15, 15);
                        silas.DecreaseAnger(10);
                    }
                    break;

                case "5":
                    if (currentLevel is GroundLevel) {
                        silas.HugArmaros();
                        silas.DecreaseAnger(10);
                    } else {
                        Console.WriteLine("Hug is only available on Ground level.");
                    }
                    break;

                case "6":
                    if (currentLevel is GroundLevel) {
                        armaros.ComfortSilas();
                        armaros.Purify(10, 10);
                        silas.DecreaseAnger(10);
                    } else {
                        Console.WriteLine("Comfort is only available on Ground level.");
                    }
                    break;

                case "7":
                    if (currentLevel is GroundLevel) {
                        armaros.HealSilas(20);
                    } else {
                        Console.WriteLine("Heal is only available on Ground level.");
                    }
                    break;

                default:
                    Console.WriteLine("Unknown action. Please try again.");
                     break;
            }
            CheckLevelCompletion();
        }

        static void CheckLevelCompletion() {
            if (currentLevel.IsCompleted) {
                if (ShouldActivateLastStretch()) {
                    ActivateLastStretch();
                    return;
                }
                Level nextLevel = currentLevel.GetNextLevel();
                ChangeLevel(nextLevel);
            }
        }

        static bool ShouldActivateLastStretch() {
            return Level.TotalLevelsCompleted >= 5;
        }

        static void InitializeLevel(Level level) {
            if (level is SeaLevel seaLevel) {
                seaLevel.Silas = silas;
                seaLevel.Armaros = armaros;
                seaLevel.SeaTurns = 3;
                silas.DecreaseHealth(10);
                armaros.IncreaseCorruption(15, 15);
            } else if (level is FreeFall freeFall) {
                freeFall.Silas = silas;
                freeFall.Armaros = armaros;
                silas.DecreaseHealth(10);
                armaros.IncreaseCorruption(15, 15);
            } else if (level is GroundLevel groundLevel) {
                groundLevel.Silas = silas;
                groundLevel.Armaros = armaros;
                groundLevel.randomScene = randomScene;
                groundLevel.fight = randomFight;
                groundLevel.GroundTurns = 3;
                randomFight.ResetFight();
                silas.DecreaseHealth(10);
                armaros.IncreaseCorruption(15, 15);
            }
        }
        static void ChangeLevel(Level newLevel) {
            randomFight.ResetFight();
            currentLevel = newLevel;
            showLevelDescription = true;
            InitializeLevel(currentLevel);
        }

        static void ActivateLastStretch() {
            Console.WriteLine();
            lastStretch.TriggerFight();
            Console.WriteLine();
            Console.WriteLine("=== AVAILABLE ACTIONS ===");
            Console.WriteLine("1 - Calm down");
            if (silas.Anger >= 100) {
                Console.WriteLine("2 - OVERTHRONE");
            }
            Console.Write("Choose an action: ");
            string fightInput = Console.ReadLine().ToLower();

            if (fightInput == "1") {
                lastStretch.CalmDown();
            } else if (fightInput == "2") {
                lastStretch.OVERTHRONE();
                Console.WriteLine();
            } else {
                Console.WriteLine("Unknown action.");
            }
            Console.WriteLine("\n=== GAME COMPLETE ===");
        }
    }
}