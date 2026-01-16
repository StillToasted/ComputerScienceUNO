using System;
using System.Collections.Generic;

//The game class that decides rules for a given instance of a game
public class Game
{
    //A list of participants
    public List<Participant> Participants;
    //The current participant
    public int CurrentIndex = 0;

    //The current turn direction
    private int turnDirection = 1;
    public int TurnDirection => turnDirection;

    //The state of the game, initially not over
    public bool IsGameOver { get; private set; } = false;
    //The game's winner, initially null
    public Participant Winner { get; private set; } = null;
    //The current card on the discard pile
    public Card TopDiscard { get; private set; }
    //The current player whose turn it is
    public Participant Current => Participants[CurrentIndex];
    //The difficulty level
    public Constants.DifficultySettings Settings { get; private set; }

    //The game constructor, accepting a number of opponents, difficulty settings, and the player's name
    public Game(int opponentCount, Constants.DifficultySettings settings, String name)
    {
        //Initialize game settings
        Settings = settings;

        //Set a random top discard card
        TopDiscard = CardGenerator.TopDiscardCard();
        //Initialize the participant list with the player's name
        Participants = new List<Participant>
        {
            new Participant(name, true) //Use their name and the fact they are a player
        };

        //Add the CPUs
        for (int i = 0; i < opponentCount; i++)
            Participants.Add(new Participant($"CPU {i + 1}", false));
    }

    //Check for if the game has been won
    public bool CheckForWinner()
    {
        //Trivial check
        if (IsGameOver)
        {
            return Winner!=null; 
        }

        //Loop through participants
        foreach(var p in Participants)
        {
            //Check if the current participant's hand is of size 0
            if (p.Hand.CardCount() == 0)
            {
                //Set IsGameOver to true, winner to the current participant, and return true
                IsGameOver = true;
                Winner = p;
                return true;
            }
        }

        //Otherwise return false
        return false;
    }

    //Get the winner's index
    public int GetWinnerIndex()
    {
        //Loop through the list of participants and return when a participant has 0 cards
        for (int i = 0; i < Participants.Count; i++)
            if (Participants[i].Hand.CardCount() == 0) return i;

        //Otherwise, return -1
        return -1;
    }

    //End the turn of the current player
    public void EndTurn(Card playedCard = null) //Initially set the played card to null
    {
        //If the played card is not null, apply the card's effects
        if (playedCard != null)
            ApplyCardEffects(playedCard);

        //Advance the index using the turn direction, using the formula Index = (prev + direction + participants) % participants
        CurrentIndex = (CurrentIndex + turnDirection + Participants.Count) % Participants.Count;
    }

    //Function to apply card effects
    public void ApplyCardEffects(Card card)
    {
        //Iterate through potential card values
        switch (card.Value)
        {
            //Skip card
            case CardValue.Skip:
                //Advance the index again
                CurrentIndex = (CurrentIndex + turnDirection + Participants.Count) % Participants.Count;
                break;

            //Reverse card
            case CardValue.Reverse:
                //Act like a skip if there are only two players
                if (Participants.Count == 2)
                {
                    CurrentIndex = (CurrentIndex + turnDirection + Participants.Count) % Participants.Count;
                    break;
                }
                //Otherwise, multiply the turn direction by -1 to reverse it
                turnDirection *= -1;
                break;

            //Draw two card
            case CardValue.DrawTwo: 
            {
                //Obtain the next participant
                Participant next = Participants[(CurrentIndex + turnDirection + Participants.Count) % Participants.Count];
                //Draw two cards for the next participant
                next.DrawCard(2);
                //Skip them
                CurrentIndex = (CurrentIndex + turnDirection + Participants.Count) % Participants.Count;
                break;
            }

            case CardValue.Wild:
                //Do nothing, this is handled in UI
                break;

            case CardValue.WildDrawFour: 
            {
                //Obtain the next participant
                Participant next = Participants[(CurrentIndex + turnDirection + Participants.Count) % Participants.Count];
                //Draw four cards
                next.DrawCard(4);
                //Skip them
                CurrentIndex = (CurrentIndex + turnDirection + Participants.Count) % Participants.Count;
                break;
            }
        }
    }

    //Check if the card is playable
    public bool IsCardPlayable(Card card)
    {
        return card.Colour == TopDiscard.Colour || //Check if the colour matches the top discard colour
               card.Value == TopDiscard.Value || // Check if the value matches the top discard value
               card.Colour == CardColour.Wild; // Check if the card is a wild card
    }

    //Set the top card on the discard pile
    public void SetTopDiscard(Card card)
    {
        TopDiscard = card;
    }
}
