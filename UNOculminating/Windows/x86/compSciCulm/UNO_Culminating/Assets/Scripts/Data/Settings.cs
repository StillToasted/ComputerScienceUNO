//Holds all persisting settings values
public static class Settings
{
    public static string PlayerName = "You"; //Default to "You" if name isn't specified
    public static DifficultyMode Difficulty = DifficultyMode.Normal; //Default to normal mode
    public static int CpuCount = 3; //Default to three CPUs
}

//Enum for normal and hard modes
public enum DifficultyMode { Normal, Hard }