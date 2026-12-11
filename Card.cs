using System;

namespace Balatro
{
    public class Card
    {
        public Rank Rank { get; }
        public Suit Suit { get; }

        public Card(Rank rank, Suit suit)
        {
            Rank = rank;
            Suit = suit;
        }

        public void PrintMe()
        {
            Console.WriteLine($"{Rank} of {Suit}");
        }

        public override string ToString()
        {
            return $"{Rank} of {Suit}";
        }
    }
}