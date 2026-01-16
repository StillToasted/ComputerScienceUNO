using System.Collections.Generic;
using UnityEngine;

[CreateAssetMenu(menuName = "UNO/Card Sprite Database")]
//Simple map to lookup sprites depending on a card's attributes
public class CardSpriteDatabase : ScriptableObject
{
    //Set up a list of entries of type CardSpriteEntry
    public List<CardSpriteEntry> entries;

    //Create a dictionary that maps strings to sprites
    private Dictionary<string, Sprite> lookup;

    //Initialize the dictionary when the game begins
    public void Initialize()
    {
        lookup = new Dictionary<string, Sprite>(); //Initialize the dictionary

        //For every single entry, setup its key and value
        foreach (var entry in entries)
        {
            string key = $"{entry.colour}_{entry.value}"; //Key will always look like Colour_Value
            lookup[key] = entry.sprite; //The key accesses the respective sprite, set up in the inspector
        }
    }

    //Get the correct sprite
    public Sprite GetSprite(Card card)
    {
        string key = $"{card.Colour}_{card.Value}"; //Get the key
        return lookup[key]; //Look up the sprite
    }
}

[System.Serializable]
//A class that gives each card its own entry
public class CardSpriteEntry
{
    public CardColour colour; //A colour
    public CardValue value; //A value
    public Sprite sprite; //A sprite
}
