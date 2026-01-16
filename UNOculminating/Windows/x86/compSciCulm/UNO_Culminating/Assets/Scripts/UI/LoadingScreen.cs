using System.Collections;
using UnityEngine;
using UnityEngine.SceneManagement;

//Simple script for the loading screen scene
public class LoadingScreen : MonoBehaviour
{
    //Executes immediately
    public void Start()
    {
        StartCoroutine(WaitThenLoad()); //Execute WaitThenLoad()
    }

    //Coroutine that just waits one second
    public IEnumerator WaitThenLoad()
    {
        yield return new WaitForSeconds(1f); //Wait one second
        SceneManager.LoadScene(2); //Load the main game scene
    }
}
