using System.Collections;
using UnityEngine;

//UI for the CPU's UNO popup UI text
public class CpuUnoPopupUI : MonoBehaviour
{
    //Three fields to store each CPU's respective UNO call UI location
    [SerializeField] private GameObject cpu1Uno; //Left
    [SerializeField] private GameObject cpu2Uno; //Top
    [SerializeField] private GameObject cpu3Uno; //Right

    //Tracker for what Couroutines are currently running
    private Coroutine[] running = new Coroutine[3];

    //Initially set all UI images to off upon starting
    private void Awake()
    {
        if (cpu1Uno) cpu1Uno.SetActive(false);
        if (cpu2Uno) cpu2Uno.SetActive(false);
        if (cpu3Uno) cpu3Uno.SetActive(false);
    }

    //Function to show the UNO UI game object for the respective CPU
    public void ShowUnoForCpu(int cpuIndex)
    {
        //If the value passed in is outside of the permissible 0 - 2, return
        if (cpuIndex < 0 || cpuIndex > 2) return;

        //Prevent multiple timers from colliding
        if (running[cpuIndex] != null)
            StopCoroutine(running[cpuIndex]); //Stop the coroutine

        //Launch a new coroutine for the CPU
        running[cpuIndex] = StartCoroutine(ShowRoutine(cpuIndex));
    }

    //Function to show the UI and disable it after
    private IEnumerator ShowRoutine(int cpuIndex)
    {
        //Get the correct UI element from the CPU index
        GameObject go = GetGo(cpuIndex);
        if (go == null) yield break; //If something is missing, exit

        //Set the object active
        go.SetActive(true);
        //Wait one second
        yield return new WaitForSeconds(Constants.ONE_SECOND);
        //Deactivate it
        go.SetActive(false);

        //Set this object's coroutine to null, so it doesn't crash in the future
        running[cpuIndex] = null;
    }

    //Map the correct UI element to the CPU index
    private GameObject GetGo(int cpuIndex)
    {
        //Iterate through each index
        switch (cpuIndex)
        {
            case 0: return cpu1Uno; //0 -> CPU1
            case 1: return cpu2Uno; //1 -> CPU2
            case 2: return cpu3Uno; //2 -> CPU3
        }
        return null; //Otherwise, return null
    }
}
