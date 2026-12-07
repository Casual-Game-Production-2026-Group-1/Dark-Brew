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
    // 0 = lepi, 1 = acro, 2 = ari, 3 = phobo, 4 = than
    public int last_death;
    public int last_day;

    public GameData(int global_scoreInt, int highest_endlessInt, int day1_scoreInt, int day2_scoreInt, int day3_scoreInt, int day4_scoreInt, int day5_scoreInt, int last_deathInt, int last_dayInt)
    {
        global_score = global_scoreInt;
        highest_endless = highest_endlessInt;
        day1_score = day1_scoreInt;
        day2_score = day2_scoreInt;
        day3_score = day3_scoreInt;
        day4_score = day4_scoreInt;
        day5_score = day5_scoreInt;
        last_death = last_deathInt;
        last_day = last_dayInt;
    }
}