using System.Collections.Generic;
using System.Linq;

namespace Balatro
{
    public class Hand
    {
        public List<Card> Cards { get; }
        private readonly HashSet<Card> _selectedCards;

        public IReadOnlyCollection<Card> SelectedCards => _selectedCards;

        public Hand()
        {
            Cards = new List<Card>();
            _selectedCards = new HashSet<Card>();
        }

        // 1. Kaarten selecteren (alleen als ze in de hand zitten)
        public void SelectCards(IEnumerable<Card> cardsToSelect)
        {
            foreach (Card card in cardsToSelect)
            {
                if (Cards.Contains(card))
                {
                    _selectedCards.Add(card);
                }
            }
        }

        // Handige overload voor één kaart
        public void SelectCard(Card card)
        {
            if (Cards.Contains(card))
            {
                _selectedCards.Add(card);
            }
        }

        // 2. Kaarten deselecteren
        public void DeselectCards(IEnumerable<Card> cardsToDeselect)
        {
            foreach (Card card in cardsToDeselect)
            {
                _selectedCards.Remove(card);
            }
        }

        public void DeselectAll()
        {
            _selectedCards.Clear();
        }

        // 3. Kaarten toevoegen aan de hand
        public void AddCards(IEnumerable<Card> cardsToAdd)
        {
            Cards.AddRange(cardsToAdd);
        }

        public void AddCard(Card card)
        {
            Cards.Add(card);
        }

        // 4. Geselecteerde kaarten uit de hand halen en retourneren
        public List<Card> PopSelectedCards()
        {
            List<Card> removedCards = Cards.Where(c => _selectedCards.Contains(c)).ToList();

            Cards.RemoveAll(c => _selectedCards.Contains(c));
            _selectedCards.Clear();

            return removedCards;
        }
    }
}