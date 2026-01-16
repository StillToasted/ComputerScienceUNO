
using UnityEngine;

//Handle ingame sound effects
public class SoundFXManager : MonoBehaviour
{
    //Create a reference to the SoundFXManager
    public static SoundFXManager instance;

    [SerializeField] private AudioSource soundFXObject; //Container for a prefab that will play a sound and immediately die

    [Header("Sounds")]
    [SerializeField] public AudioClip clickButton; //The sound for clicking a button
    [SerializeField] public AudioClip drawCard; //The sound for drawing a card
    [SerializeField] public AudioClip pressUNO; //The sound for clicking the UNO button
    [SerializeField] public AudioClip gameOver; //The sound when the game ends

    //Method to play a sound
    public void PlaySound(AudioClip clip, Transform transform, float volume)
    {
        //Instantiate the audio source
        AudioSource audioSource = Instantiate(soundFXObject, transform.position, Quaternion.identity);
        audioSource.clip = clip; //Initialize its audioclip
        audioSource.volume = volume; //Set volume
        audioSource.Play(); //Play the clip
        float clipLength = audioSource.clip.length; //Access its length
        Destroy(audioSource.gameObject, clipLength); //Destroy the object once it finishes playing
    }
}
