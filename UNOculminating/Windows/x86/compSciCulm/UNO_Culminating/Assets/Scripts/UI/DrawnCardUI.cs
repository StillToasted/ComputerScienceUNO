using UnityEngine;
using UnityEngine.UI;

//Class to show the drawn card UI
public class DrawnCardUI : MonoBehaviour
{
    [SerializeField] private GameObject panel; //The popup element
    [SerializeField] private Button yesButton; //Button for yes
    [SerializeField] private Button noButton; //Button for no
    [SerializeField] private SoundFXManager sound; //Central sound manager

    //Reference to game manager
    private GameManager gameManager;
    //Reference to the drawn card
    private Card drawnCard;

    //Initialize the UI object
    public void Initialize(GameManager gm)
    {
        gameManager = gm;
        panel.SetActive(false); //Initially disable the panel

        //When the yes button is clicked, play the card, otherwise, skip
        yesButton.onClick.AddListener(() => PlayCard());
        noButton.onClick.AddListener(() => SkipCard());
    }

    //Show the UI object
    public void Show(Card card)
    {
        drawnCard = card;
        panel.SetActive(true); //Activate the object
    }

    //Play a card
    private void PlayCard()
    {
        panel.SetActive(false); //Disable the UI object
        sound.PlaySound(sound.clickButton, transform, 1f); //Play a sound 
        gameManager.OnPlayerCardClicked(drawnCard); //Forward the card to the game manager
    }

    private void SkipCard()
    {
        panel.SetActive(false); //Disable the UI object
        sound.PlaySound(sound.clickButton, transform, 1f); //Play a sound
        gameManager.EndPlayerTurnAfterDraw(); //Forward the card to the game manager
    }
}
