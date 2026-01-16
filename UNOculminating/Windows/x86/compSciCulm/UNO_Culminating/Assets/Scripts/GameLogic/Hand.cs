using System.Collections.Generic;

//Class to define a player's hand of cards
public class Hand
{
    //List to hold the cards in the hand
    private List<Card> cards = new List<Card>();

    //Method to add a card to the hand
    public void AddCard(Card card)
    {
        cards.Add(card);
    }

    //Method to get the number of cards in the hand
    public int CardCount()
    {
        return cards.Count;
    }

    //Method to get the list of cards in the hand
    public List<Card> GetCards()
    {
        return cards;
    }

    //Method to remove a card from a hand
    public void RemoveCard(Card card)
    {
        cards.Remove(card);
    }
}
