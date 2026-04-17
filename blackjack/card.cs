namespace blackjack
{
    internal class Card
    {
        public static int GetValue(string card)
        {
            string rank = card.Split('-')[0];
            if (rank == "J" || rank == "Q" || rank == "K") return 10;
            if (rank == "A") return 11;
            return int.Parse(rank);
        }
    }
}