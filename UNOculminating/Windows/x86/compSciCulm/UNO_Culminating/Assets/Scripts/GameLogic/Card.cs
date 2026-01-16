//Class defining what a Card is, and what properties it has
public class Card
{
    //Make Card Colour and Value a common attribute for all cards
    public CardColour Colour;
    public CardValue Value;

    //Constructor for the Card class
    public Card(CardColour colour, CardValue value)
    {
        Colour = colour;
        Value = value;
    }

    //Card value as a string object if needed
    public override string ToString()
    {
        return $"{Colour} {Value}";
    }
}

//List of Card Colours, Wild cards aren't coloured, but must be typed anyways
public enum CardColour
{
    Red,
    Yellow,
    Green,
    Blue,
    Wild
}

//List of Card Values
public enum CardValue
{
    Zero, One, Two, Three, Four, Five, Six, Seven, Eight, Nine,
    Skip, Reverse, DrawTwo,
    Wild, WildDrawFour
}
