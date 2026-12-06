[System.Serializable]
public class GameData
{
    public int global_score;
    public int highest_endless;
    public int day1_score;
    public int day2_score;
    public int day3_score;
    public int day4_score;
    public int day5_score;

    public GameData(int global_scoreInt, int highest_endlessInt, int day1_scoreInt, int day2_scoreInt, int day3_scoreInt, int day4_scoreInt, int day5_scoreInt)
    {
        global_score = global_scoreInt;
        highest_endless = highest_endlessInt;
        day1_score = day1_scoreInt;
        day2_score = day2_scoreInt;
        day3_score = day3_scoreInt;
        day4_score = day4_scoreInt;
        day5_score = day5_scoreInt;
    }
}