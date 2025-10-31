using System;
using System.Collections.Generic;
using System.Linq;
using System.Reflection.PortableExecutable;
using System.Runtime.CompilerServices;
using System.Text;
using System.Threading.Tasks;

namespace Fallen_into_the_Abyss {
    public abstract class Level {
        public int SeaTurns = 3; //количество ходов в уровне типа Sea
        public int GroundTurns = 3; //количество ходов в уровне типа Ground
        public int FallTurns = 1; //количество ходов в уровне типа Ground
        public int SeaCheck = 0; //количество пройденных уровней типа Sea
        public int FallCheck = 0; //количество пройденных уровней типа Fall
        public int GroundCheck = 0; //количество пройденных уровней типа Ground
        public Player Silas { get; set; }
        public Companion Armaros { get; set; }
        public RandomScene randomScene { get; set; }
        public RandomFight fight { get; set; }
        public bool SeaLevelPass { get; set; }
        public bool FreeFallPass { get; set; }
        public bool GroundLevelPass { get; set; }

        public static int TotalLevelsCompleted { get; set; } = 0;
        public string LevelType => this.GetType().Name;

        public abstract bool IsCompleted { get; }
        public abstract Level GetNextLevel();

        public abstract void ShowDescription();

        public void MarkLevelCompleted() {
            TotalLevelsCompleted++;
        }
    }

    class SeaLevel : Level {
        public override void ShowDescription() {
            if (SeaCheck == 0)
                Console.WriteLine("It feels like landing in a body of water, yet all that is ahead is nothing but pitch black darkness.\n" +
                    "Your only option now is to swim up and try to resist the feeling of the viscous liquid clinging to your skin.");
            else {
                Console.WriteLine("Back here.\n" +
                    "Again.\n" +
                    "And again.\n" +
                    "And again.\n" +
                    "Does either of them even remember how to swim anymore?");
            }
            SeaCheck++;
        }
        public void SwimFast() {
            int energy = Silas.Energy;
            if (energy > 50) {
                energy -= 10;
                Console.WriteLine("Gathering all his strength, Silas pushes forward, gripping Armaros' hand and tugging him along.");
                SeaTurns -= 1;
                SeaLevelPass = true;
            } else
                Console.WriteLine("Silas doesn't have the energy to swim that fast.");
        }

        public void SwimSlow() {
            Silas.Energy -= 6;
            Console.WriteLine("Slow and steady finishes the hike, so Silas decides not to rush.");
            SeaTurns -= 1;
            SeaLevelPass = true;
        }

        public void GiveUp() {
            Console.WriteLine("Silas gives up on trying, and the two of them slowly sink down.");
            SeaTurns -= 1;
            Silas.IncreaseAnger(12);
            SeaLevelPass = false;
        }

        public void PressOn() {
            SeaTurns -= 1;
            if (Silas.Energy > 40 && Silas.Willpower > 30) {
                Console.WriteLine("Despite everything, they persist and push forward.");
                Silas.Willpower += 12;
                Silas.HOPE += 20;
                SeaLevelPass = true;
            } else {
                Console.WriteLine("Silas does not have the energy to persist.");
                Silas.IncreaseAnger(30);
                SeaLevelPass = false;
            }
        }

        public override bool IsCompleted => SeaTurns <= 0;

        public override Level GetNextLevel() {
            MarkLevelCompleted();
            return new GroundLevel();
        }
    }

    class FreeFall : Level {
        public override void ShowDescription() {
            if (FallCheck == 0)
                Console.WriteLine("The way down seems to be stretching on and on, but it's too early to lose hope.\n" +
                    "Eventually, they'll have to reach the ground again, or at least that cursed sea, right?");
            else
                Console.WriteLine("Again and again they go further down.\n" +
                    "Is there any hope left of them ever getting out of here alive?");
            FallCheck++;
        }

        public void Fly() {
            if (Armaros.GetEnergy() > 50) {
                Console.WriteLine("Silas clings tightly to his angelic companion, looking down as they fly in an attempt to reach the next plane.");
                FreeFallPass = true;
                Armaros.Energy -= 5;
                FallTurns -= 1;
            } else {
                Console.WriteLine("Armaros doesn't have the energy to fly.");
            }
        }

        public void Fall() {
            Console.WriteLine("Having no other choice, the two entrapped souls let themselves fall...");
            FreeFallPass = false;
            FallTurns -= 1;
        }
        public override bool IsCompleted => FallTurns <= 0;
        public override Level GetNextLevel() {
            MarkLevelCompleted();

            int sequence = TotalLevelsCompleted % 3;

            switch (sequence) {
                case 0: return new GroundLevel(); // Ground -> Sea -> Fall -> Ground
                case 1: return new SeaLevel();    // Sea -> Fall -> Ground -> Sea  
                case 2: return new FreeFall();    // Fall -> Ground -> Sea -> Fall
                default: return new GroundLevel();
            }
        }

    }

    class GroundLevel : Level {
        public override void ShowDescription() {
            if (GroundCheck == 0)
                Console.WriteLine("Meeting solid ground again after all that falling and water feels like a blessing.\n" +
                    "Even if it is more dangerous to exist on this plane, it gives the two a chance to startegize, to rest and to gather their bearings.\n" +
                    "It's not just swimming and flying and falling over and over again.");
            else
                Console.WriteLine("Back in the building again... How many days have passed? Weeks? Years? Centuries?");
            GroundCheck++;
        }
        public void Walk() {
            Console.WriteLine("Everything seems relatively quiet right now, so they decide to take it slow and carefully walk ahead.");
            if (!fight.hasFightHappened) {
                fight.TriggerFight();
            } else {
                if (fight.isFightOver) {
                    GroundTurns -= 1;
                    GroundLevelPass = true;
                }
            }
        }
        public void Run() {
            if (Silas.Energy >= 34) {
                Console.WriteLine("Silas takes Armaros' hand once again, giving it a firm squeeze before they take off running along the invisible floors of the Abyss.");
                Silas.Energy -= 6;
                if (!fight.hasFightHappened) {
                    fight.TriggerFight();
                } else if (fight.isFightOver) {
                    GroundTurns -= 1;
                    GroundLevelPass = true;
                }
            } else {
                Console.WriteLine("Silas does not have the energy to run.");
                Silas.IncreaseAnger(30);
            }
        }
        public void Fly() {
            Console.WriteLine("Silas clings tightly to his angelic companion, looking down as they fly in an attempt to reach the next plane.");
            if (fight.isFightOver) {
                GroundTurns -= 1;
                GroundLevelPass = true;
            }
        }
        public void Rest() {
            Console.WriteLine("Feeling tired from everything they've been through, Silas calls for timeout.");
            if (fight.isFightOver) {
                randomScene.TriggerRandomScene();
                GroundTurns -= 1;
            }
        }

        public override bool IsCompleted => GroundTurns <= 0;

        public override Level GetNextLevel() {
            MarkLevelCompleted();
            return new FreeFall();
        }
    }
}