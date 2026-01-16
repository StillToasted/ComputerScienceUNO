using UnityEngine;

//Class to define random card generation
public class CardGenerator
{
    //Function that randomly generates a card object
    public static Card GenerateRandomCard()
    {
        //Choose a random colour and value
        CardColour colour = (CardColour)Random.Range(0, 4); //Exclusive range from Red (0) -> Blue (3)
        CardValue value = (CardValue)Random.Range(0, 13); //Exclusive range from Zero (0) -> DrawTwo (12)

        //Roll for the odds of generating a wild card
        if (Random.value < Constants.WILD_CARD_PULL)
        {
            //If successful, set the value of the Card to either a Wild Card or Wild Draw Four (50/50 odds)
            value = Random.value < Constants.WILD_CARD_OR_FOUR ? CardValue.Wild : CardValue.WildDrawFour;
            colour = CardColour.Wild;
        }

        //Return the newly generated card
        return new Card(colour, value);
    }

    public static Card TopDiscardCard()
    {
        //Choose a random colour and value
        CardColour colour = (CardColour)Random.Range(0, 4); //Exclusive range from Red (0) -> Blue (3)
        CardValue value = (CardValue)Random.Range(0, 10); //Exclusive range from Zero (0) -> DrawTwo (12)
        return new Card(colour, value);
    }
}
