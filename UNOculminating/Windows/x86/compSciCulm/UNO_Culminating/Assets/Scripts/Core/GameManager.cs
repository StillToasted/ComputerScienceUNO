
using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.SceneManagement;
using UnityEngine.UI;

//The primary conductor file, accessing all other classes to run game loop
public class GameManager : MonoBehaviour
{
    [Header("Turn UI")]
    [SerializeField] private GameObject directionImageLeft; //Show clockwise
    [SerializeField] private GameObject directionImageRight; //Show counter-clockwise

    [Header("References")]
    //UI references to draw the game on screen
    [SerializeField] private Button unoButton; //The button to call UNO
    [SerializeField] private Button quitGame; //The button to quit the game to the main menu
    [SerializeField] private WildColourUI wildColourUI; //The UI panel for a wild card
    [SerializeField] private OpponentHandView[] opponentHandViews; //Array of opponent hand views
    [SerializeField] private CardSpriteDatabase spriteDatabase; //The dictionary of card sprites
    [SerializeField] private HandView playerHandView; //The player's deck
    [SerializeField] private Image discardPileImage; //The discard pile
    [SerializeField] private DrawnCardUI drawnCardUI; //The panel for playable drawn cards
    [SerializeField] private CpuUnoPopupUI cpuUnoPopupUI; //A CPUs UNO call UI
    [SerializeField] private EndGameUI endGameUI; //End of the game panel
    [SerializeField] private SoundFXManager sound; //Central sound manager

    private Game game; //Game class, essentially a rules engine

    private bool gameOver = false; //Check for if game is over
    private Participant pendingUnoParticipant = null; //The person who just played a card, and has one left
    private Card pendingPlayedCard = null; //The card they just played
    private Coroutine pendingUnoCoroutine = null; //The time frame the CPU has to call UNO on itself
    private Coroutine pendingSelfCallCoroutine = null; //The time frame the player has to call UNO on themselves
    private readonly List<Coroutine> pendingCallerCoroutines = new(); //The time frame that other CPUs will call UNO on the other players

    //The function called immediately once the game begins
    void Start()
    {
        //Initialize the sprite dictionary
        spriteDatabase.Initialize();

        //Setup the game settings, either hard or normal depending on the user's selection
        var settings = (Settings.Difficulty == DifficultyMode.Hard)
            ? Constants.hardSettings
            : Constants.normalSettings;

        //Initialize the game, passing in CPU count, game settings, and the player's name
        game = new Game(Settings.CpuCount, settings, Settings.PlayerName);

        //Draw the CPU card panels
        SetupOpponentViews();
        UpdateDiscardPileView(game.TopDiscard); //Update the top card in the discard pile

        wildColourUI.Initialize(this); //Initialize the wild colour UI panel
        drawnCardUI.Initialize(this); //Initialize the drawn card UI panel

        unoButton.onClick.AddListener(CallPlayerUno); //Set up the UNO button, and pass a listener for the CallPlayerUno function
        unoButton.gameObject.SetActive(true); //Activate the UNO button by default
        unoButton.interactable = false; //Keep it uninteractable

        RefreshTurnUI(); //Sync UI with the initial state
        StartCoroutine(DealStartingCards()); //Start a coroutine for dealing the starting cards
    }
    private int CpuCount => Mathf.Max(0, game.Participants.Count - 1); //CPU count getter
    private int SlotsToUse => Mathf.Min(CpuCount, opponentHandViews.Length); //UI slots to use

    //Sets up the opponent hand views in the scene
    private void SetupOpponentViews()
    {
        //Loop through 0 to SlotsToUse
        for (int i = 0; i < SlotsToUse; i++)
        {
            opponentHandViews[i].gameObject.SetActive(true); //Enable the hand view
            opponentHandViews[i].cardOutline.SetActive(true); //Enable the card outline
            opponentHandViews[i].SetParticipant(game.Participants[i + 1]); //Render their hand
        }

        //Loop through SlotsToUse to the number of opponent hand views (should be 3)
        for (int i = SlotsToUse; i < opponentHandViews.Length; i++)
        {
            opponentHandViews[i].gameObject.SetActive(false); //Disable the hand view
            opponentHandViews[i].cardOutline.SetActive(false); //Disable the card outline
        }
    }

    //Refreshes the clockwise/counterclockwise indicator in the game scene
    private void RefreshTurnUI()
    {
        //If there isn't an active game, return
        if (game == null) return;

        //Otherwise, choose which arrow to display
        if (directionImageLeft != null && directionImageRight != null)
        {
            bool clockwise = game.TurnDirection == 1; //Check what game defines as clockwise
            //Set the arrows active or inactive depending on clockwise
            directionImageLeft.SetActive(clockwise);
            directionImageRight.SetActive(!clockwise);
        }

        //Get the current participant
        Participant current = game.Current;

        //Loop from 0 to slots, and set each CPU's turn state
        for (int i = 0; i < SlotsToUse; i++)
        {
            Participant cpu = game.Participants[i + 1];
            opponentHandViews[i].SetIsTurn(cpu == current); //Set the current CPU's turn state to either on or off
        }
    }

    //Re-render all hands, update turn indicators, and start CPU turn if needed
    private void RefreshAllUIAndMaybeStartCpu(float cpuDelay)
    {
        if (gameOver) return; //Return if the game is over

        playerHandView.RenderHand(game.Participants[0].Hand, this); //Render the player's hand
        for (int i = 0; i < SlotsToUse; i++) //Render all CPU hands
            opponentHandViews[i].Render();

        RefreshTurnUI(); //Refresh the turn UI

        if (!game.Current.IsPlayer)
            StartCoroutine(DoTurnRoutine(cpuDelay)); //If the current turn isn't the players, run the CPU's turn logic
    }

    private int CpuIndexOf(Participant p) => game.Participants.IndexOf(p) - 1; //Get the CPU's index

    //Render the CPU
    private void RenderCpu(Participant p)
    {
        int idx = CpuIndexOf(p); //Get the index of the CPU
        if (idx >= 0 && idx < SlotsToUse) 
            opponentHandViews[idx].Render(); //Render the CPU hand if the index is within range
    }

    //Show the UNO call UI popup for the CPU
    private void ShowCpuUnoPopup(Participant p)
    {
        //Return if there isn't a popup UI, there isn't a participant, or if the participant is the player
        if (cpuUnoPopupUI == null || p == null || p.IsPlayer) return;

        //Get the index
        int idx = CpuIndexOf(p);
        if (idx >= 0 && idx < SlotsToUse)
            cpuUnoPopupUI.ShowUnoForCpu(idx); //Activate the UNO popup panel
    }

    //Update the discard pile UI
    public void UpdateDiscardPileView(Card card)
    {
        if (discardPileImage != null)
            discardPileImage.sprite = spriteDatabase.GetSprite(card); //Change the sprite to whatever was just played
    }

    //Trigger endgame sequence
    private void TriggerEndGame()
    {
        if (gameOver) return; //If the game is already over, just return
        gameOver = true; //Set gameOver to true
        StopAllUnoCoroutines(); //Stop all other coroutines, prioritize this sequence instead
        unoButton.interactable = false; //Make the unoButton uninteractable

        if (drawnCardUI != null) drawnCardUI.gameObject.SetActive(false); //Deactivate the drawn card UI
        if (wildColourUI != null) wildColourUI.gameObject.SetActive(false); //Deactivate the wild card UI

        StartCoroutine(DoEndGame()); //Begin the DoEndGame() coroutine
    }

    //Execute the end game sequence
    private IEnumerator DoEndGame()
    {
        //Get the winner
        int winnerIndex = game.GetWinnerIndex();
        //Get the CPU view index if a CPU won
        int viewIndex = winnerIndex - 1;

        if (winnerIndex > 0 && viewIndex >= 0 && viewIndex < opponentHandViews.Length) //If a CPU won
        {
            var t = opponentHandViews[viewIndex].nameText; //Get the name text
            if (t != null) //If the CPU has a name (which it will)
            {
                sound.PlaySound(sound.gameOver, transform, 1f); //Play a sound
                for (int i = 0; i < 3; i++) //Flash green and white for three seconds
                {
                    t.color = Color.green; //Change colour to green
                    yield return new WaitForSeconds(Constants.ONE_SECOND*0.5f); //Wait half a second
                    t.color = Color.white; //Change colour to white
                    yield return new WaitForSeconds(Constants.ONE_SECOND*0.5f); //Wait half a second
                }
            } 
        }
        if (endGameUI != null && game.Winner != null) //Display the end game UI panel
                endGameUI.ShowWinner(game.Winner);
    }

    //Verify UNO conditions on a participant, if so, run the UNO sequence. Also access the card they played to obtain the UNO state
    private bool CheckUno(Participant p, Card playedCardForUno = null)
    {
        if (gameOver) return false; //Just return false if the game is over

        if (pendingUnoParticipant != null) return false; //Return false if there is already a player with the UNO status
        if (!p.HasOneCard || p.UnoCalled) return false; //Return false if the participant doesn't have one card or already called UNO on themselves

        //Create a window for the participant to call UNO on themselves
        float waitTime = Random.Range(game.Settings.unoWindowMin, game.Settings.unoWindowMax);

        pendingUnoParticipant = p; //Set the current participant to pending UNO
        pendingPlayedCard = playedCardForUno; //Set the pendingPlayedCard to what they played to obtain UNO status

        unoButton.interactable = true; //Make the UNO button interactable

        //Start the participant's stopwatch, and put the stopwatch in a coroutine
        pendingUnoCoroutine = StartCoroutine(UnoWindowTimer(p, waitTime));

        //If the person who is in UNO staus isn't the player, start the CPU self-call clock, and put the clock in a coroutine
        if (!p.IsPlayer)
            pendingSelfCallCoroutine = StartCoroutine(CpuSelfCallUno(p, waitTime));

        //Clear all of the caller routines before this event
        pendingCallerCoroutines.Clear();
        //Iterate through all of the participants in the game
        foreach (var candidate in game.Participants)
        {
            if (candidate == p) continue; //If the caller is the person who's in UNO state, skip
            if (candidate.IsPlayer) continue; //If the caller is the player, skip, since there is a different sequence for the player

            //Add the callers to the list of caller coroutines
            pendingCallerCoroutines.Add(StartCoroutine(CpuAttemptCallUno(candidate, p, waitTime)));
        }

        return true; //This participant is in UNO state, return true
    }

    //The global timer for the UNO window
    private IEnumerator UnoWindowTimer(Participant target, float waitTime)
    {
        //How much time has elapsed since UNO state
        float elapsed = 0f;

        while (elapsed < waitTime) //While the game is still in UNO state
        {
            if (gameOver) yield break; //If the game is over, break out of the loop

            if (target.UnoCalled) //If the target called UNO on themselves
            {
                ResolveUno(target, calledInTime: true); //Resolve the UNO state
                yield break; //Break out of the loop
            }

            elapsed += Time.deltaTime; //Add the frame time the elapsed time
            yield return null; //Pause for the next frame
        }

        if (gameOver) yield break; //If the game is over, break out of the function

        if (!target.IsPlayer) //If the UNO state participant isn't the player
        {
            target.UnoCalled = true; //They successfully called UNO in time
            Debug.Log($"{target.Name} called UNO (timeout)!"); //Log the state
            ShowCpuUnoPopup(target); //Display the UI
            ResolveUno(target, calledInTime: true); //Resolve the game state
        }
        else
        {
            Participant caller = ChooseRandomCaller(target); //Choose a random caller from the list
            Debug.Log($"{(caller != null ? caller.Name : "CPU")} called UNO on {target.Name}!"); //Log the caller's success

            target.DrawCard(2); //Force the player to draw two cards for failing to call UNO
            playerHandView.RenderHand(target.Hand, this); //Render the player's hand view

            ResolveUno(target, calledInTime: false); //Resolve the game state
        }
    }

    //The CPU calling UNO on itself
    private IEnumerator CpuSelfCallUno(Participant target, float waitTime)
    {
        if (Random.value > game.Settings.cpuSelfCallChance) yield break; //If the RNG fails, the CPU never even tries to call UNO

        float minDelay = Mathf.Clamp(waitTime * game.Settings.selfMinRatio, 0.05f, waitTime * 0.9f); //The minimum delay for a CPU to call UNO on itself
        float maxDelay = Mathf.Clamp(waitTime * game.Settings.selfMaxRatio, minDelay + 0.01f, waitTime * 0.95f); //The maximum delay for a CPU to call UNO on itself
        yield return new WaitForSeconds(Random.Range(minDelay, maxDelay)); //Pick a number between those two wait times

        if (gameOver) yield break; //If the game is over, break out of the function
        if (pendingUnoParticipant != target || target.UnoCalled) yield break; //If the participant with UNO state isn't the target, or the target already called UNO, break out

        target.UnoCalled = true; //The target called UNO
        sound.PlaySound(sound.pressUNO, transform, 1f); //Play a sound
        Debug.Log($"{target.Name} called UNO!"); //Log the game state
        ShowCpuUnoPopup(target); //Display the UI

        ResolveUno(target, calledInTime: true);  
    }

    //The CPU calling UNO on others
    private IEnumerator CpuAttemptCallUno(Participant caller, Participant target, float waitTime)
    {
        if (Random.value > game.Settings.cpuCallerChance) yield break; //If some CPUs choose not to notice the UNO state

        float minDelay = Mathf.Clamp(waitTime * game.Settings.callerMinRatio, 0.05f, waitTime * 0.99f); //The minimum delay for a CPU to call UNO on others
        float maxDelay = Mathf.Clamp(waitTime * game.Settings.callerMaxRatio, minDelay + 0.01f, waitTime * 0.995f); //The maximum delay for a CPU to call UNO on others
        yield return new WaitForSeconds(Random.Range(minDelay, maxDelay)); //Pick a number between those two wait times

        if (gameOver) yield break; //If the game is over, break out of the function
        if (pendingUnoParticipant != target || target.UnoCalled) yield break; //If the participant with UNO state isn't the target, or the target already called UNO, break out

        sound.PlaySound(sound.pressUNO, transform, 1f); //Play a sound
        Debug.Log($"{caller.Name} called UNO on {target.Name}!"); //Log the game state
        ShowCpuUnoPopup(caller); //Display the UI

        target.DrawCard(2); //Force the target to draw two cards
        if (target.IsPlayer) playerHandView.RenderHand(target.Hand, this); //If the target is the player, render their hand
        else RenderCpu(target); //Otherwise, render the CPU's hand

        ResolveUno(target, calledInTime: false); //Resolve the game state
    }

    //Manual UNO button press by user
    public void CallPlayerUno()
    {
        if (gameOver) return; //If the game is over, return
        if (pendingUnoParticipant == null || pendingUnoParticipant.UnoCalled) return; //If the participant with UNO state isn't the target, or the target already called UNO, return

        Participant target = pendingUnoParticipant; //Set the target to the participant with the UNO state
        StopAllUnoCoroutines(); //Stop all coroutines, the user successfully pressed the UNO button

        if (target.IsPlayer) //If the target was the player
        {
            target.UnoCalled = true; //They called UNO on themselves
            Debug.Log("Player called UNO on themselves!"); //Log the game state
            sound.PlaySound(sound.pressUNO, transform, 1f); //Play a sound
            ResolveUno(target, calledInTime: true); //Resolve the game state
        }
        else //Otherwise, the target is a CPU
        {
            Debug.Log("Player called UNO on CPU!"); //Log the game state
            sound.PlaySound(sound.pressUNO, transform, 1f); //Play a sound
            target.DrawCard(2); //Make the target draw two cards
            RenderCpu(target); //Render the target's hand
            ResolveUno(target, calledInTime: false); //Resolve the game state
        }
    }

    //Stop all of the coroutines in the UNO event period
    private void StopAllUnoCoroutines()
    {
        if (pendingUnoCoroutine != null) { StopCoroutine(pendingUnoCoroutine); pendingUnoCoroutine = null; } //If there was an event, stop it, and set it to null
        if (pendingSelfCallCoroutine != null) { StopCoroutine(pendingSelfCallCoroutine); pendingSelfCallCoroutine = null; } //If there was an on-going attempt to self-call, stop it, and set it to null

        foreach (var c in pendingCallerCoroutines) //For every caller in the list of caller coroutines, stop their coroutines
            if (c != null) StopCoroutine(c);
        pendingCallerCoroutines.Clear(); //Clear the list for the next event
    }

    //Restart the gameplay flow after the event
    private void ResolveUno(Participant p, bool calledInTime)
    {
        if (gameOver) return; //If the game is already over, just return

        unoButton.interactable = false; //Set the UNO button to uninteractable

        StopAllUnoCoroutines(); //Stop all of the UNO coroutines
        pendingUnoParticipant = null; //Set the current UNO participant to null
        p.UnoCalled = false; //Set their called state to false

        if (pendingPlayedCard != null) //If the card they played isn't null
        {
            game.EndTurn(pendingPlayedCard); //Play their card with the effects
            pendingPlayedCard = null; //Set the played card to null
        }
        else
        {
            game.EndTurn(); //Otherwise, end the turn
        }

        RefreshAllUIAndMaybeStartCpu(game.Settings.cpuStartDelay); //Refresh the UI, and continue the game as normal
    }

    //Choose a random caller from the list of non-targets
    private Participant ChooseRandomCaller(Participant target)
    {
        var candidates = new List<Participant>(); //Define a list of candidates
        foreach (var x in game.Participants) //Iterate over every participant in the game
            if (x != target) candidates.Add(x); //If they aren't the target, add them to the list of candidates
        //Return a random candidate from the list
        return candidates.Count == 0 ? null : candidates[Random.Range(0, candidates.Count)];
    }

    //Execute the initial card dealing process
    private IEnumerator DealStartingCards()
    {
        for (int i = 0; i < Constants.STARTING_CARDS; i++) //Iterate for however many starting cards is specified
        {
            game.Participants[0].DrawCard(); //Player draws a card
            playerHandView.RenderHand(game.Participants[0].Hand, this); //Update their hand view
            yield return new WaitForSeconds(Constants.ONE_SECOND*0.1f); //Wait for 100 milliseconds

            for (int j = 1; j < game.Participants.Count; j++) //Iterate through the CPU participants
            {
                game.Participants[j].DrawCard(); //CPU draws a card
                sound.PlaySound(sound.drawCard, transform, 1f); //Play a sound
                RenderCpu(game.Participants[j]); //Render the CPU's hand
                yield return new WaitForSeconds(Constants.ONE_SECOND*0.1f); //Wait for 100 milliseconds
            }
        }

        RefreshTurnUI(); //Refresh the turn UI
        if (!game.Current.IsPlayer) //If the current turn isn't the player's, start the turn of the CPU
            StartCoroutine(DoTurnRoutine(game.Settings.cpuStartDelay));
    }

    //Player clicks the draw pile
    public void OnDrawPileClicked()
    {
        if (gameOver) return; //If the game is over, return
        if (!game.Current.IsPlayer) return; //If the current turn isn't the player's, return

        Card drawn = game.Current.DrawCard(); //Draw a card
        sound.PlaySound(sound.drawCard, transform, 1f); //Play a sound
        playerHandView.RenderHand(game.Current.Hand, this); //Render the user's hand

        if (game.IsCardPlayable(drawn)) drawnCardUI.Show(drawn); //If the card is playable, show the drawn card UI
        else EndPlayerTurnAfterDraw(); //Otherwise, end the player's turn after they draw
    }

    //End the player's turn after drawing a card
    public void EndPlayerTurnAfterDraw()
    {
        if (gameOver) return; //If the game is over, return

        if (CheckUno(game.Current)) return; //If the participant reached UNO state, return

        game.EndTurn(); //End the turn
        RefreshAllUIAndMaybeStartCpu(game.Settings.cpuStartDelay); //Refresh all of the UI, and run the next sequence
    }

    //If a player clicks a card in their hand
    public void OnPlayerCardClicked(Card card)
    {
        if (gameOver) return; //If the game is over, return
        if (!game.Current.IsPlayer) return; //If it isn't the player's turn, return

        if (!game.IsCardPlayable(card)) { Debug.Log("Card is not playable"); return; } //Log the game state

        if (card.Colour == CardColour.Wild) { wildColourUI.Show(card); return; } //If the card was a wild card, show the wild card UI panel
        PlayCard(card); //Play the card
    }

    //Once the user chooses a colour from the wild colour UI panel
    public void OnPlayerCardChosenWild(Card chosenWild)
    {
        if (gameOver) return; //If the game is over, return
        PlayCard(chosenWild); //Otherwise, play the chosen wild card
    }

    //Playing a card in hand
    private void PlayCard(Card card)
    {
        if (gameOver) return; //If the game is over, return

        Participant p = game.Current; //Get the current participant's turn

        p.Hand.RemoveCard(card); //Remove the card from their hand
        game.SetTopDiscard(card); //Set the top card in the discard pile to their card
        UpdateDiscardPileView(card); //Update the discard pile

        playerHandView.RenderHand(p.Hand, this); //Render the player's hand

        if (game.CheckForWinner()) //Check if anyone has won
        {
            TriggerEndGame(); //Begin the end game sequence
            sound.PlaySound(sound.gameOver, transform, 1f); //Play a sound
            return;
        }

        if (CheckUno(p, card)) return; //If by playing this card, someone enter's UNO state, return
        sound.PlaySound(sound.clickButton, transform, 1f); //Play a sound
        game.EndTurn(card); //End the turn
        RefreshAllUIAndMaybeStartCpu(game.Settings.cpuStartDelay); //Refresh all UI and run the next sequence
    }

    //Decision making for a CPU's turn
    private IEnumerator DoTurnRoutine(float startDelay)
    {
        if (startDelay > 0f) yield return new WaitForSeconds(startDelay); //If the start delay is greater than 0, wait some time
        if (gameOver) yield break; //If the game is over, break out

        Participant p = game.Current; //Get the current participant
        if (p.IsPlayer) { RefreshTurnUI(); yield break; } //If the current participant is a player, refresh the turn UI, and break out

        Card chosen = p.ChooseCard(game.TopDiscard); //Choose a card based on the top card in the discard pile

        if (chosen == null) //If there aren't any cards to choose
        {
            Card drawn = p.DrawCard(); //Draw a card
            RenderCpu(p); //Render the CPU's hand

            if (!game.IsCardPlayable(drawn)) //Check if the drawn card isn't playable
            {
                game.EndTurn(); //End the turn
                RefreshAllUIAndMaybeStartCpu(game.Settings.cpuStartDelay); //Refresh all UI and run the next sequence
                yield break; //Break out
            }

            yield return new WaitForSeconds(game.Settings.cpuDrawPlayablePause); //Wait for some time
            if (gameOver) yield break; //If the game is over, break out

            chosen = drawn; //The chosen card is what was drawn
        }

        if (chosen.Colour == CardColour.Wild) //If the chosen card is a wild card
            PickAIWildColour(chosen, p); //Pick a colour

        sound.PlaySound(sound.clickButton, transform, 1f); //Play a sound
        p.Hand.RemoveCard(chosen); //Remove a card from the participant's hand
        game.SetTopDiscard(chosen); //Set the top card in the discard pile
        UpdateDiscardPileView(chosen); //Update the discard pile UI
        RenderCpu(p); //Render the CPU's hand

        if (game.CheckForWinner()) //Check if anyone has won
        {
            TriggerEndGame(); //Begin the end game sequence
            yield break; //Break out
        }

        if (CheckUno(p, chosen)) yield break; //If the participant is now in UNO state, break out

        game.EndTurn(chosen); //End the turn
        RefreshAllUIAndMaybeStartCpu(game.Settings.cpuStartDelay); //Refresh all UI and run the next sequence
    }

    //Pick a colour after playing a wild card
    private void PickAIWildColour(Card wildCard, Participant ai)
    {
        int red = 0, yellow = 0, green = 0, blue = 0; //Create comparison values for each colour
        foreach (Card c in ai.Hand.GetCards()) //Iterate through every card to find the mode(red, yellow, green, blue)
        {
            switch (c.Colour) //Iterate through every colour
            {
                case CardColour.Red: red++; break; //If red, red++
                case CardColour.Yellow: yellow++; break; //If yellow, yellow++
                case CardColour.Green: green++; break; //If green, green++
                case CardColour.Blue: blue++; break; //If blue, blue++
            }
        }

        CardColour chosenColour = CardColour.Red; //By default, red is the chosen colour
        int max = red; //Current max
        if (yellow > max) { max = yellow; chosenColour = CardColour.Yellow; } //If the max is yellow, set that to max
        if (green > max) { max = green; chosenColour = CardColour.Green; } //If the max is green, set that to max
        if (blue > max) { max = blue; chosenColour = CardColour.Blue; } //If the max is blue, set that to max

        //Set the colour of the wild card to whichever colour the CPU has most
        wildCard.Colour = chosenColour;
    }

    //Quit the game and go to the main menu
    public void QuitGame()
    {
        if (gameOver) return; //If the game is over, don't do anything

        gameOver = true; //Set gameOver to true

        StopAllUnoCoroutines(); //Stop all persisting coroutines

        //Disable interactive UI to prevent double-clicks
        unoButton.interactable = false;
        quitGame.interactable = false;

        if (drawnCardUI != null)
            drawnCardUI.gameObject.SetActive(false); //Disable the drawn card UI

        if (wildColourUI != null)
            wildColourUI.gameObject.SetActive(false); //Disable the wild card UI

        sound.PlaySound(sound.clickButton, transform, 1f); //Play a sound

        SceneManager.LoadScene(0); //Go to the main menu
    }
}
