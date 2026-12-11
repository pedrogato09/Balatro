using System;
using System.Collections.Generic;

namespace Balatro
{
    public class Deck
    {
        public List<Card> AvailableCards { get; private set; }
        public List<Card> UsedCards { get; private set; }

        private static readonly Random _rng = new Random();

        public Deck()
        {
            AvailableCards = new List<Card>();
            UsedCards = new List<Card>();

            foreach (Suit suit in Enum.GetValues(typeof(Suit)))
            {
                foreach (Rank rank in Enum.GetValues(typeof(Rank)))
                {
                    AvailableCards.Add(new Card(rank, suit));
                }
            }
        }

        public void Shuffle()
        {
            for (int i = AvailableCards.Count - 1; i > 0; i--)
            {
                int j = _rng.Next(i + 1);
                (AvailableCards[i], AvailableCards[j]) = (AvailableCards[j], AvailableCards[i]);
            }
        }

        public Card? DrawCard()
        {
            if (AvailableCards.Count == 0)
            {
                return null;
            }

            Card drawnCard = AvailableCards[0];
            AvailableCards.RemoveAt(0);
            UsedCards.Add(drawnCard);
            return drawnCard;
        }

        public List<Card> Draw(int count)
        {
            if (count < 0)
            {
                throw new ArgumentOutOfRangeException(nameof(count));
            }

            List<Card> drawnCards = new List<Card>();

            for (int i = 0; i < count; i++)
            {
                Card? card = DrawCard();

                if (card == null)
                {
                    break;
                }

                drawnCards.Add(card);
            }

            return drawnCards;
        }
    }
}