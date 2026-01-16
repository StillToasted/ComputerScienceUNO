using UnityEngine;
using UnityEngine.UI;

public class OpponentHandView : MonoBehaviour
{
    [SerializeField] public Text nameText; //The opponent's name
    [SerializeField] public Text cardCountText; //The number of cards they have
    [SerializeField] public Transform cardContainer; //The visual representation of their hand
    [SerializeField] public GameObject cardBackPrefab; //The back of a card
    [SerializeField] public GameObject cardOutline; //A small sprite encapsulating the card number element

    private Participant participant; //Reference to a participant
    private bool isTurn = false; //Check if its the CPU's turn

    //Initializes the participant and renders their hand
    public void SetParticipant(Participant p)
    {
        participant = p;
        Render(); //Draw the UI
    }

    //Draw every aspect of the CPU's UI
    public void Render()
    {
        //Return if participant is null
        if (participant == null) return;

        //If the name of the CPU isn't null
        if (nameText != null)
        {
            //If it is a CPU's turn, show (TURN) under their name for easy readability
            nameText.text = isTurn ? $"{participant.Name}\n(TURN)" : participant.Name;
        }

        //If the card count isn't null
        if (cardCountText != null)
        {
            //Get the number of cards
            int count = participant.Hand.CardCount();
            cardCountText.text = $"{count}"; //Update the card count UI
            
        }

        //Destroy all cards before re-rendering
        Clear();

        //Reset the card count for safety
        int cardCount = participant.Hand.CardCount();
        //Redraw every card in the CPU's deck
        for (int i = 0; i < cardCount; i++)
        {
            Instantiate(cardBackPrefab, cardContainer);
        }
    }

    //Sets if the CPU's is the current turn
    public void SetIsTurn(bool value)
    {
        isTurn = value;
        Render(); //Re-renders to accomodate for this
    }

    //Destroy the UI elements in the container
    private void Clear()
    {
        //Destroy every element
        for (int i = cardContainer.childCount - 1; i >= 0; i--)
        {
            Destroy(cardContainer.GetChild(i).gameObject);
        }
    }
}
