using UnityEngine;
using UnityEngine.UI;

//UI for the wild colour popup
public class WildColourUI : MonoBehaviour
{
    [SerializeField] private GameObject panel; //Popup panel
    [SerializeField] private Button redButton; //Red button
    [SerializeField] private Button yellowButton; //Yellow button
    [SerializeField] private Button greenButton; //Green button
    [SerializeField] private Button blueButton; //Blue button
    [SerializeField] private SoundFXManager sound; //Central sound effects manager

    private GameManager gameManager; //Reference to a game manager
    private Card pendingCard; //Store the wild card that was just played

    //Manually construct the UI
    public void Initialize(GameManager gm)
    {
        gameManager = gm;

        //Each button will call the same function, only passing in different colours
        redButton.onClick.AddListener(() => ChooseColour(CardColour.Red));
        yellowButton.onClick.AddListener(() => ChooseColour(CardColour.Yellow));
        greenButton.onClick.AddListener(() => ChooseColour(CardColour.Green));
        blueButton.onClick.AddListener(() => ChooseColour(CardColour.Blue));

        panel.SetActive(false); //Deactivate the panel by default
    }

    //Show the panel
    public void Show(Card wildCard)
    {
        pendingCard = wildCard; //Set the pending card to the played wild card
        panel.SetActive(true); //Activate the panel
    }

    //Choose a new colour for the wild card instead of 'Wild'
    private void ChooseColour(CardColour colour)
    {
        if (pendingCard == null) return; //If there isn't a pending card, return

        //Set the card's colour to the selected colour
        pendingCard.Colour = colour;
        
        //Forward the pending card to the game manager
        gameManager.OnPlayerCardChosenWild(pendingCard);

        //Set the pending card to null for future interactions
        pendingCard = null;
        sound.PlaySound(sound.clickButton, transform, 1f); //Play a sound
        panel.SetActive(false); //Deactivate the panel
    }
}
