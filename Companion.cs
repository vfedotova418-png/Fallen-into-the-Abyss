using System;
using System.Collections.Generic;
using System.Linq;
using System.Runtime.CompilerServices;
using System.Text;
using System.Threading.Tasks;

namespace Fallen_into_the_Abyss {
    public class Companion {
        public int Corruption = 0;
        private int MaxCorruption = 100;
        private int DivinePower = 75;
        private int MaxDivinePower = 75;
        public int Energy = 56;
        public int RelationshipSilas = 43;
        int MaxRelationship = 100;

        public Player? Silas;


        public void IncreaseCorruption(int corruption, int divinePower) {
            Corruption += corruption;
            if (Corruption > MaxCorruption)
                Corruption = MaxCorruption;
            DivinePower -= divinePower;
            if (DivinePower < 0)
                DivinePower = 0;
        }

        public void Purify(int corruption, int divinePower) {
            Corruption -= corruption;
            if (Corruption < 0)
                Corruption = 0;
            DivinePower += divinePower;
            if (DivinePower > MaxDivinePower)
                DivinePower = MaxDivinePower;
        }

        public int GetRelationshipStatus() {
            return RelationshipSilas;
        }

        public int GetDivinePower() {
            return DivinePower;
        }

        public int GetEnergy() {
            return Energy;
        }

        public void ComfortSilas() {
            var status = GetRelationshipStatus();
            if (status > 50)
                Console.WriteLine("Armaros can't stand to see Silas suffering like this.\n" +
                    "He approaches his human companion and places a gentle hand on his shoulder.\n" +
                    "\"Hey. We'll get our of here together. I promise you. Don't lose hope now.\"");
            else
                Console.WriteLine("Begrudgingly, Armaros approaches Silas, awkwardly patting his back.\n" +
                    "\"Hey. We'll get through this. Come on, get yourself together.\"");
            RelationshipSilas += 4;
            if (RelationshipSilas > MaxRelationship)
                RelationshipSilas = MaxRelationship;
        }

        public void HealSilas(int amount) {
            var power = GetDivinePower();
            int healAmount = 0;

            switch (power) {
                case >= 50: healAmount = amount; break;
                case >= 40: healAmount = (amount * 60) / 100; break;
                case >= 30: healAmount = (amount * 45) / 100; break;
                case >= 20: healAmount = (amount * 25) / 100; break;
                case >= 10: healAmount = (amount * 15) / 100; break;
                case > 0: healAmount = (amount * 5) / 100; break;
                case 0:
                    Console.WriteLine("Armaros is too weak to heal Silas.");
                    return;
            }

            Silas.IncreaseHealth(healAmount);
            Console.WriteLine($"Armaros heals Silas.");
            Energy -= 3;
            if (Energy < 0) Energy = 0;
        }
    }
}