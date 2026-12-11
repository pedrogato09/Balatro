using System;
using System.Collections.Generic;
using Balatro;

// 1. Test losse kaart aanmaken
Card mijnKaart = new Card(Rank.ACE, Suit.HEARTS);
mijnKaart.PrintMe();

Console.WriteLine("---");

// 2. Test deck van 52 kaarten en pakken van kaarten
Deck deck = new Deck();
Console.WriteLine($"Start aantal beschikbare kaarten: {deck.AvailableCards.Count}");
Console.WriteLine($"Start aantal gebruikte kaarten: {deck.UsedCards.Count}");

deck.Shuffle();

List<Card> getrokkenKaarten = new List<Card>();
for (int i = 0; i < 5; i++)
{
    Card? kaart = deck.DrawCard();
    if (kaart != null)
    {
        getrokkenKaarten.Add(kaart);
    }
}

Console.WriteLine($"Na trekken van 5 kaarten -> Beschikbaar: {deck.AvailableCards.Count}, Gebruikt: {deck.UsedCards.Count}");

Console.WriteLine("---");

// 3. Test Hand: toevoegen, selecteren, deselecteren en geselecteerde kaarten weghalen
Hand hand = new Hand();
hand.AddCards(getrokkenKaarten);
Console.WriteLine($"Kaarten in hand ({hand.Cards.Count}): {string.Join(", ", hand.Cards)}");

// Selecteer eerste 3 kaarten, deselecteer de 2e kaart
hand.SelectCards(hand.Cards.Take(3));
hand.DeselectCards(new[] { hand.Cards[1] });
Console.WriteLine($"Geselecteerd ({hand.SelectedCards.Count}): {string.Join(", ", hand.SelectedCards)}");

// Haal geselecteerde kaarten uit de hand en toon ze
List<Card> gespeeldeKaarten = hand.PopSelectedCards();
Console.WriteLine($"Uit hand gehaald ({gespeeldeKaarten.Count}): {string.Join(", ", gespeeldeKaarten)}");
Console.WriteLine($"Over in hand ({hand.Cards.Count}): {string.Join(", ", hand.Cards)}");