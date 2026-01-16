using UnityEngine;

//Class to manage the visual representation of a player's hand in the UI
public class HandView : MonoBehaviour
{
    [SerializeField] private GameObject cardPrefab; //Prefab for the card UI element
    [SerializeField] private Transform handContainer; //Container to hold the card UI elements

    //Method to render the hand of cards in the UI
    public void RenderHand(Hand hand, GameManager gm)
    {
        //Clear existing card views
        ClearHand();

        //Create a card view for each card in the hand
        foreach (Card card in hand.GetCards())
        {
            GameObject cardObject = Instantiate(cardPrefab, handContainer); //Instantiate the game object in the hand container
            CardView cardView = cardObject.GetComponent<CardView>(); //Get the card view
            cardView.SetCard(card, gm); //Set the sprite
        }
        Debug.Log("Rendering hand with " + hand.CardCount() + " cards");
    }

    //Method to clear existing card views from the hand container
    private void ClearHand()
    {
        //Destroy all child objects in the hand container
        for(int i = handContainer.childCount - 1; i >= 0; i--)
        {
            Destroy(handContainer.GetChild(i).gameObject);
        }
    }
}
