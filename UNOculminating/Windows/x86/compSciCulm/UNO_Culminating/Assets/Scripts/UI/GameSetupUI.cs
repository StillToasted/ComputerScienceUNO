using TMPro;
using UnityEngine;
using UnityEngine.SceneManagement;
using UnityEngine.UI;

//The Main Menu Controller
public class GameSetupUI : MonoBehaviour
{
    [SerializeField] private GameObject mainMenu; //Main Menu container
    [SerializeField] private SoundFXManager sound; //Central sound manager
    [SerializeField] private GameObject setupPanel; //The setup panel game object

    [Header("Input")]
    [SerializeField] private TMP_InputField nameInput; //An input field for a user to enter their name

    [Header("Difficulty Toggles")]
    [SerializeField] private Toggle normalToggle; //The normal mode toggle
    [SerializeField] private Toggle hardToggle; //The hard mode toggle

    [Header("CPU Toggles")]
    //Represents how many CPUs a player wants
    [SerializeField] private Toggle cpu1Toggle;
    [SerializeField] private Toggle cpu2Toggle;
    [SerializeField] private Toggle cpu3Toggle;

    //Runs when active
    private void OnEnable()
    {
        //If the name input isn't null
        if (nameInput != null)
        {
            nameInput.Select();
            nameInput.ActivateInputField(); //Allow the user to enter a name
        }
    }

    //Enable the setup UI panel
    public void StartSetup()
    {
        sound.PlaySound(sound.clickButton, transform, 1f); //Play a sound
        setupPanel.SetActive(true); //Enable the object
    }

    //Disable the setup UI panel
    public void ExitSetup()
    {
        sound.PlaySound(sound.clickButton, transform, 1f); //Play a sound
        setupPanel.SetActive(false); //Disable the object
    }

    //Function to start the game
    public void StartGame()
    {
        //Get the user's name, if null or empty, set it to "You"
        string n = nameInput != null ? nameInput.text.Trim() : "";
        if (string.IsNullOrEmpty(n)) n = "You";

        //Check if the game difficulty is hard or not
        bool hard = hardToggle != null && hardToggle.isOn;

        //Default the CPU count to 3
        int cpuCount = 3;
        if (cpu1Toggle != null && cpu1Toggle.isOn) cpuCount = 1; //CPU1 is on -> 1 CPU
        else if (cpu2Toggle != null && cpu2Toggle.isOn) cpuCount = 2; //CPU2 is on -> 2 CPUs
        else if (cpu3Toggle != null && cpu3Toggle.isOn) cpuCount = 3; //CPU3 is on -> 3 CPUs

        //Save global settings to the settings file
        Settings.PlayerName = n;
        Settings.Difficulty = hard ? DifficultyMode.Hard : DifficultyMode.Normal;
        Settings.CpuCount = cpuCount;

        //Play a sound, and then load the loading screen scene
        sound.PlaySound(sound.clickButton, transform, 1f);
        SceneManager.LoadScene(1);
    }

    //Quit the game
    public void QuitGame()
    {
        sound.PlaySound(sound.clickButton, transform, 1f); //Play a sound
        Application.Quit(); //Quit the application
    }

    //Move the main menu left
    public void MoveMainMenuLeft()
    {
       sound.PlaySound(sound.clickButton, transform, 1f); //Play a sound
       mainMenu.transform.position -= new Vector3(550, 0, 0); //Subtract 550 from the x-value of the main menus's transform
    }

    //Move the main menu right
    public void MoveMainMenuRight()
    {
       sound.PlaySound(sound.clickButton, transform, 1f); //Play a sound
       mainMenu.transform.position += new Vector3(550, 0, 0); //Add 550 from the x-value of the main menus's transform
    }
}