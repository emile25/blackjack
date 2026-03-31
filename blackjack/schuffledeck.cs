using System;
using System.Collections.Generic;
using System.Security.Policy;
using System.Text;

namespace blackjack
{
    internal class schuffledeck
    {


       
        int x = 52;
        string[] deck = {
    "2-Hearts", "3-Hearts", "4-Hearts", "5-Hearts", "6-Hearts", "7-Hearts", "8-Hearts", "9-Hearts", "10-Hearts", "J-Hearts", "Q-Hearts", "K-Hearts", "A-Hearts",
    "2-Diamonds", "3-Diamonds", "4-Diamonds", "5-Diamonds", "6-Diamonds", "7-Diamonds", "8-Diamonds", "9-Diamonds", "10-Diamonds", "J-Diamonds", "Q-Diamonds", "K-Diamonds", "A-Diamonds",
    "2-Spades", "3-Spades", "4-Spades", "5-Spades", "6-Spades", "7-Spades", "8-Spades", "9-Spades", "10-Spades", "J-Spades", "Q-Spades", "K-Spades", "A-Spades",
    "2-Clubs", "3-Clubs", "4-Clubs", "5-Clubs", "6-Clubs", "7-Clubs", "8-Clubs", "9-Clubs", "10-Clubs", "J-Clubs", "Q-Clubs", "K-Clubs", "A-Clubs"
};


        public void shuffle()
        {
            Random random = new Random();
            for (int i = 0; i < x; i++)
            {
                int j = random.Next(i, x);
                string temp = deck[i];
                deck[i] = deck[j];
                deck[j] = temp;



                // gemini code
                int waarde = getCardValue(deck[i]);
                Console.WriteLine($"Kaart {deck[i]} heeft waarde {waarde}");
            // -
            
            }
        }

        int getCardValue(string card)
        {
            string rank = card.Split('-')[0];
            if (rank == "J" || rank == "Q" || rank == "K")
                return 10;
            else if (rank == "A")
                return 11;
            else
                return int.Parse(rank);
        }
}


    



    }
    