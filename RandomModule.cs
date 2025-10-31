using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Fallen_into_the_Abyss {
    public class RandomScene {
        public Companion? Armaros;
        public Player? Silas;
        List<string> scenes = new List<string> {
            "As they sit side by side with one another, Silas can't help but ask:\n" +
            "\"Hey... Do you think we'll ever get out of here? Be honest.\"\n" +
            "\"...I don't know.\"\n" +
            "\"Not very hopeful... But I understand where you're coming from.\"\n" +
            "The awkwardness prevents them from continuing thr conversation, as each one is deep in their own thoughs.",
            "The silence stretches on, making everything even more tense, and Aro decides to break it:\n" +
            "\"Hey... Silas, right? Were you... Were you close with The High Seraphim?\"\n" +
            "\"You mean Lucifer? Yeah... Yeah, I was.\"\n" +
            "He doesn't say anything anymore. Armaros can see the tears welling up in his eyes.",
            "Silas is lost in his own world when he notices the angel shaking.\n" +
            "Armaros is looking up at his halo, which started turning black.\n" +
            "But the man realizes that the change in color is not what troubles his companion.\n" +
            "\"...Once we escape, we're gonna get your veil back.\"\n" +
            "In return he hears nothing but silence.",
            "Silas decided to try and take a short nap. He's laying across Aro's legs,\n" +
            "while the latter combs through his hair. They have grown out long,\n" +
            "reaching all the way down to his feet. Not to mention, they turned\n" +
            "completely pitch black...",
            "Armaros and Silas are sitting back to back, prepared to get up and run and/or continue fighting.\n" +
            "Everything seems quiet so far, but it's far too dangerous to completely relax.\n" +
            "Saying nothing, Silas reaches back to take Armaros' hand.\n" +
            "The support may not be a way out, but hope and the will to go on is everything they can rely on now."
        };

        public void TriggerRandomScene() {
            Random random = new Random();
            Console.WriteLine(scenes[random.Next(0,scenes.Count())]);
            Silas.RelationshipArmaros += 30;
            Silas.HOPE += 50;
            Silas.Willpower += 50;
            Armaros.RelationshipSilas += 30;
            Silas.DecreaseAnger(12);
        }
    }

    public class RandomFight {
        public Companion? Armaros;
        public Player? Silas;
        public bool isFightOver = true;
        public bool hasFightHappened = false;

        public void Attack() {
            Armaros.Energy -= 20;
            if (Armaros.Corruption > 60)
                Console.WriteLine("Armaros is too weak to fight.");
            else {
                var power = Armaros.GetDivinePower();
                if (power > 30) {
                    Console.WriteLine("The fight is intense, the creatures trying to claw and grab at the two intruders of their domain,\n" +
                        "pointed sharp teeth practically begging to sink into their tender flesh.\n" +
                        "Still, with whatever Divine power Armaros still has in him, he manges to ward them off and force the beasts to scatter.");
                    isFightOver = true;
                } else {
                    Console.WriteLine("Armaros tries his best, but he can only do so much with his Divine power slowly succumbing to corruption.\n" +
                        "As a human, Silas is not much help against these mad things either. So there's only one other option.");
                }
            }
        }

        public void Run() {
            Console.WriteLine("Having no other choice, the duo run as fast and as far as possible.");
            Silas.IncreaseAnger(12);
            Silas.Energy -= 6;
            isFightOver = true;
        }

        public void TriggerFight() {
            hasFightHappened = true;
            isFightOver = false;
            Console.WriteLine("As the duo moves through the dark envirnment of the Abyss, they begin to feel overwhelming power,\n" +
                "dread and tension, all coiled into one tight string that's just waiting to snap.\n" +
                "They know what this is. They've been through this beefore so, so many times.\n" +
                "It's the creatures. They're here.");
        }

        public void ResetFight() {
            hasFightHappened = false;
            isFightOver = true;
        }
    }
}