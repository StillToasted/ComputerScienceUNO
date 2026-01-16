using UnityEngine;
using UnityEngine.SceneManagement;
using UnityEngine.UI;

//Class to show the end game UI panel
public class EndGameUI : MonoBehaviour
{
    [Header("UI")]
    [SerializeField] private GameObject rootPanel; //Field for the actual panel
    [SerializeField] private Text detailText; //Text indicating who won
    [SerializeField] private SoundFXManager sound; //Reference to the sound manager

    //Function to enable the show winner panel
    public void ShowWinner(Participant winner)
    {
        //Return if the winner participant is null
        if (winner == null) return;

        //Enable the root panel if it isn't enabled
        if (rootPanel != null)
            rootPanel.SetActive(true);

        //Update the winner text
        if (detailText != null)
            detailText.text = $"Winner: {winner.Name}";
    }

    //Function to hide the UI panel
    public void Hide()
    {
        //Disable the panel
        if (rootPanel != null)
            rootPanel.SetActive(false);
    }

    //Function to restart the game
    public void Restart()
    {
        //Play a sound on click
        sound.PlaySound(sound.clickButton, transform, 1f);
        //Load the loading screen scene
        SceneManager.LoadScene(1);
    }

    //Function to quit to title screen
    public void Quit()
    {
        //Play a sound on click
        sound.PlaySound(sound.clickButton, transform, 1f);
        //Load the title screen
        SceneManager.LoadScene(0);
    }
}
