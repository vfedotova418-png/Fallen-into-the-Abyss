using System;
using System.Collections.Generic;
using System.Linq;
using System.Security.Principal;
using System.Text;
using System.Threading.Tasks;

namespace Fallen_into_the_Abyss {
    public class Player {
        public int Health = 67;
        protected int MaxHealth = 100;
        public int Willpower = 34;
        protected int MaxWillpower = 100;
        public int Anger = 0;
        protected int MaxAnger = 100;
        public int Energy = 87;
        protected int MaxEnergy = 100;
        public int HOPE = 12;
        protected int MaxHOPE = 100;
        public int RelationshipArmaros = 45;


        public void DecreaseHealth(int health) {
            Health -= health;
            if (Health < 0)
                Health = 0;
            HOPE -= 6;
            if (HOPE < 0)
                HOPE = 0;

        }

        public void IncreaseHealth(int health) {
            Health += health;
            if (Health > MaxHealth)
                Health = MaxHealth;
            HOPE += 12;
            if (HOPE > MaxHOPE)
                HOPE = MaxHOPE;
        }

        public void IncreaseAnger(int anger) {
            Anger += anger;
            if (Anger > MaxAnger)
                Anger = MaxAnger;
        }

        public void DecreaseAnger(int anger) {
            Anger -= anger;
            if (Anger < 0)
                Anger = 0;
        }

        public int GetRelationshipStatus() {
            return RelationshipArmaros;
        }

        public void HugArmaros() {
            var status = GetRelationshipStatus();
            if (status > 50)
                Console.WriteLine("Hope of getting out of this cursed place alive is slowly dwindling.\n" +
                    "Silas is shaken, badly. How long have they spent here? It feels like it's been centuries.\n" +
                    "In this moment he can't help but think that his immortality is a curse. It would be so much easier to just die now...\n" +
                    "Tears fill hos eyes before he knows it. His gaze locks onto Armaros, and he hugs the angel, clinging to him tightly.\n" +
                    "Armaros is equally surprised, but with a heavy sigh, he hugs back, his miracilously still soft wings wrapping around him.");
            else
                Console.WriteLine("Hope of getting out of this cursed place alive is slowly dwindling.\n" +
                    "Silas is shaken, badly. How long have they spent here? It feels like it's been centuries.\n" +
                    "In this moment he can't help but think that his immortality is a curse. It would be so much easier to just die now...\n" +
                    "Tears fill hos eyes before he knows it. His gaze locks onto Armaros, and he hugs the angel, clinging to him tightly.\n" +
                    "Armaros looks like he wants to push him away, but doesn't. He awkwardly puts an arm around the human's back, giving it a few pats.\n");
            HOPE += 20;
            if (HOPE > MaxHOPE)
                HOPE = MaxHOPE;
            RelationshipArmaros += 13;
        }
    }
}