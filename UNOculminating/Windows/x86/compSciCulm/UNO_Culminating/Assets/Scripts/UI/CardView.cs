using UnityEngine;
using UnityEngine.UI;
using UnityEngine.EventSystems;

//Create an interactable card UI
public class CardView : MonoBehaviour, IPointerEnterHandler, IPointerExitHandler
{
    //The image component of the card
    [SerializeField] private Image cardImage;
    //An instance of CardSpriteDatabase to lookup sprites
    [SerializeField] private CardSpriteDatabase spriteDatabase;
    //The RectTransform of card
    [SerializeField] private RectTransform cardContent;

    //The card attribute of the CardUI
    private Card card;
    //Access to an instance of GameManager
    private GameManager gameManager;
    //The original position of the card
    private Vector3 originalPosition;

    //Essentially a constructor function for CardUI
    public void SetCard(Card newCard, GameManager gm)
    {
        card = newCard;
        gameManager = gm;
        //Look up the card's sprite from the database and assign it to the image sprite
        cardImage.sprite = spriteDatabase.GetSprite(card);
    }

    //Card getter
    public Card GetCard() => card;

    //When the card is clicked, forward the card to the GameManager
    public void OnClicked()
    {
        gameManager.OnPlayerCardClicked(card);
    }

    //When the mouse hovers over the card on screen
    public void OnPointerEnter(PointerEventData eventData)
    {
        //Store the original position of the card
        originalPosition = cardContent.localPosition;
        //Snap the card up to indicate selection
        cardContent.localPosition = originalPosition + new Vector3(0, 10, 0); // move visual up
    }

    //When the mouse hovers off the card on screen
    public void OnPointerExit(PointerEventData eventData)
    {
        //Snap back to the stored position
        cardContent.localPosition = originalPosition; // snap back
    }
}
