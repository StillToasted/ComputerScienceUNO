//A class to store all game constants
public class Constants
{
    //The probability of pulling a wild card
    public const float WILD_CARD_PULL = 0.08f;
    //The probability of pulling either a wild card or wild plus four, from a successful wild card roll
    public const float WILD_CARD_OR_FOUR = 0.5f;
    //The number of starting cards dealt
    public const int STARTING_CARDS = 7;
    //One second of real time
    public const float ONE_SECOND = 1f;

    //A class for game difficulty settings
    public class DifficultySettings
    {
        //Defines the min and max window for a user to call UNO
        public float unoWindowMin;
        public float unoWindowMax;

        //Defines how likely CPUs are to call UNO on themselves
        public float cpuSelfCallChance;
        //Defines how likely CPUs are to call UNO on others
        public float cpuCallerChance;
        
        //The pause CPUs take before playing their move
        public float cpuStartDelay;
        //The pause CPUs take after drawing a playable card, before playing it
        public float cpuDrawPlayablePause;
        
        //The min and max ratio of when a CPU might call UNO on itself
        public float selfMinRatio;
        public float selfMaxRatio;

        //The min and max ratio of when a CPU might call UNO on other players
        public float callerMinRatio;
        public float callerMaxRatio;
    }

    //Game settings on normal mode
    public static DifficultySettings normalSettings = new DifficultySettings
    {
        unoWindowMin = 1.2f,
        unoWindowMax = 3.0f,

        cpuSelfCallChance = 0.75f,
        cpuCallerChance = 0.55f,

        cpuStartDelay = 1.0f,
        cpuDrawPlayablePause = 1.0f,

        selfMinRatio = 0.20f,
        selfMaxRatio = 0.55f,
        callerMinRatio = 0.60f,
        callerMaxRatio = 0.95f
        
    };

    //Game settings on hard mode
    public static DifficultySettings hardSettings = new DifficultySettings
    {
        unoWindowMin = 0.6f,
        unoWindowMax = 1.6f,

        cpuSelfCallChance = 0.95f,
        cpuCallerChance = 0.85f,

        cpuStartDelay = 0.6f,
        cpuDrawPlayablePause = 0.6f,

        selfMinRatio = 0.35f,
        selfMaxRatio = 0.70f,
        callerMinRatio = 0.70f,
        callerMaxRatio = 0.98f
    };
}

