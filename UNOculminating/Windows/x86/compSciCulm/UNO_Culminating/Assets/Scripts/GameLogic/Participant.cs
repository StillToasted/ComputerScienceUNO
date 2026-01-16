using System;
using UnityEngine;

//A class that defines what a game participant is and what attributes it gets
public class Participant
{
    //The participant's name
    public string Name;
    //The participant's had
    public Hand Hand;
    //If the participant is a player
    public bool IsPlayer;
    //Continuously updates whether the participant has one card or not
    public bool HasOneCard => Hand.CardCount() == 1;
    //Check if the participant has called UNO
    public bool UnoCalled { get; set; } = false;

    //Constructor for participant class
    public Participant(String name, bool isPlayer) //Accept a name, and whether they're a player or not
    {
        Name = name;
        IsPlayer = isPlayer;
        //Create a new hand
        Hand = new Hand();
    }

    //Draw a card and return the value of the last card drawn
    public Card DrawCard(int count = 1)
    {
        Card lastCard = null;
        //Draw a card for however many times is specified
        for (int i = 0; i < count; i++)
        {
            //Generate a random card
            Card card = CardGenerator.GenerateRandomCard();
            //Add it to the participant's deck
            Hand.AddCard(card);
            //Set the value of the last card drawn to this card
            lastCard = card;
            Debug.Log($"{Name} drew {card.Colour} {card.Value} (Hand size: {Hand.CardCount()})");
        }
        //Return the last drawn card
        return lastCard;
    }

    //Logic for a CPU to choose a card to play
    public Card ChooseCard(Card topDiscard)
    {
        //If this object belongs to a player, return null
        if (IsPlayer) return null;
        //Loop through the entire deck
        foreach (Card c in Hand.GetCards())
        {
            //Return the first card that is playable
            if (
                c.Colour == topDiscard.Colour || 
                c.Value == topDiscard.Value || 
                c.Colour == CardColour.Wild)
            {
                return c;
            }
        }
        //Otherwise, if there are no playable cards, return null
        return null;
    }
}
