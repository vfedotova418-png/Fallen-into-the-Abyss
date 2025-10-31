using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Fallen_into_the_Abyss {
    public class LastStretch {
        public Player? Silas;

        public void TriggerFight() {
            Console.WriteLine("Silas and Armaros get into a shouting much, and not before long it turns into a physical fight.\n" +
                "Aro held up way better throughout this whole ordeal, so of course it took him little to no effort to beat Silas.\n" +
                "Blood trickled down the human's nose as he was knocked unconscious onto the floor.");
        }

        public void CalmDown() {
            Console.WriteLine("Silas tries his best to get himself together but the insistent whispering\n" +
                "and growling of the beasts surrounding him sound like too much.");
            Silas.IncreaseAnger(100);

            Console.WriteLine();
            Console.WriteLine("=== AVAILABLE ACTIONS ===");
            Console.WriteLine("1 - Calm down");
            Console.WriteLine("2 - OVERTHRONE");
            Console.Write("Choose an action: ");
            string input = Console.ReadLine().ToLower();
            Console.WriteLine();

            while (input == "1") {
                Console.WriteLine("Silas tries to calm down again, but all he sees is red. He can no longer calm down.");
                Console.WriteLine();
                Console.WriteLine("=== AVAILABLE ACTIONS ===");
                Console.WriteLine("1 - Calm down");
                Console.WriteLine("2 - OVERTHRONE");
                Console.Write("Choose an action: ");
                input = Console.ReadLine().ToLower();
                Console.WriteLine();
                if (input == "2") {
                    OVERTHRONE();
                    break;
                }
            }
        }

        public void OVERTHRONE() {
            Console.WriteLine("The more and more this wretched place and its rotten God taunts him,\n" +
                "commands him to lay his life down at their feet, the more his anger starts to rise.\n" +
                "\"I've spent all this time... All THIS GOD DAMN TIME, fighting for my life and you want me to give it over to you? Just like that?\"\n" +
                "\"No... No. It's my life. I've made my way over here, not to give up now. It's my life, it's mine to keep.\n" +
                "IT'S MINE\n" +
                "IT'S MINE\n" +
                "IT'S MINE\n" +
                "IT'S MINE!\"\n" +
                "A dark, powerful energy starts to swirl around his body, his strong emotions so overencomposing and all consuming that it forces the Void to unite within him.\n" +
                "Silas pounces on the God, feeling immense, dreadful power run through his body like an electric jolt.\n" +
                "His mind is clouded by his anger, anger for everything that they went through while stuck down here. And all because of two selfish Gods.\n" +
                "He's not quite himself when he reaches into the God's chest.\n" +
                "He's not quite himself when he rips it out, hearing the disgusting squelch of blood and crunch of bones through which he broke. He didn't even know that Gods have an anatomy so similar to humans.\n" +
                "And by the point when he hears those same gross noises coming from his own mouth as he devours the heart of God, he's fully out of it, controlled by a new, beastly instinct that drives him forward.\n" +
                "It forces him to awake again, grabbing his friend like a ragdoll and sprinting through the Abyss as if it were nothing more than a mere playground.\n" +
                "\n" +
                "The last thing he remembers is light. Warm, orange, welcoming light of fire. And at his side, lays his friend. And in front of him is a familiar curly-haired angel, standing mortified and in complete shock.\n" +
                "\"Little star...?\"");
        }
    }
}