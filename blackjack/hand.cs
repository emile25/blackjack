using System.Collections.Generic;

namespace blackjack
{
    internal class Hand
    {
        public List<string> Cards = new List<string>();

        public void Add(string card) => Cards.Add(card);
        public void Clear() => Cards.Clear();

        public int GetScore()
        {
            int score = 0;
            foreach (string card in Cards)
                score += Card.GetValue(card);
            return score;
        }
    }
}