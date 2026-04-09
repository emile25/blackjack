using System;
using System.Collections.Generic;
using System.Diagnostics.Eventing.Reader;
using System.Security.Policy;
using System.Text;

namespace blackjack
{
    internal class schuffledeck
    {
        // We gebruiken een List zodat we kaarten kunnen 'trekken' (verwijderen uit de stapel)
        List<string> deck = new List<string> {
            "2-Hearts", "3-Hearts", "4-Hearts", "5-Hearts", "6-Hearts", "7-Hearts", "8-Hearts", "9-Hearts", "10-Hearts", "J-Hearts", "Q-Hearts", "K-Hearts", "A-Hearts",
            "2-Diamonds", "3-Diamonds", "4-Diamonds", "5-Diamonds", "6-Diamonds", "7-Diamonds", "8-Diamonds", "9-Diamonds", "10-Diamonds", "J-Diamonds", "Q-Diamonds", "K-Diamonds", "A-Diamonds",
            "2-Spades", "3-Spades", "4-Spades", "5-Spades", "6-Spades", "7-Spades", "8-Spades", "9-Spades", "10-Spades", "J-Spades", "Q-Spades", "K-Spades", "A-Spades",
            "2-Clubs", "3-Clubs", "4-Clubs", "5-Clubs", "6-Clubs", "7-Clubs", "8-Clubs", "9-Clubs", "10-Clubs", "J-Clubs", "Q-Clubs", "K-Clubs", "A-Clubs"
        };

        public void Shuffle()
        {
            Random random = new Random();
            int n = deck.Count;
            while (n > 1)
            {
                n--;
                int k = random.Next(n + 1);
                string value = deck[k];
                deck[k] = deck[n];
                deck[n] = value;
            }
        }

    
        public int GetCardValue(string card)
        {
        
            string rank = card.Split('-')[0];

            if (rank == "J" || rank == "Q" || rank == "K")
            {
                return 10;
            }
            if (rank == "A")
            {
               
                return 11;

            }

            return int.Parse(rank);
        }

     
    }





}
    