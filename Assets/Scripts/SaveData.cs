using UnityEngine;
using System.IO;
using System.Runtime.Serialization.Formatters.Binary;
using System.Collections.Generic;
using System.Linq.Expressions;

public class SaveData : MonoBehaviour
{

    public int current_global_score = 0;
    public int current_highest_endless = 0;
    public int current_day1_score = 0;
    public int current_day2_score = 0;
    public int current_day3_score = 0;
    public int current_day4_score = 0;
    public int current_day5_score = 0;
    public int current_last_death = 0;
    public int current_last_day = 0;

    protected virtual void Start()
    {
        CreateFile();
        LoadFile();
        SaveFile(new Dictionary<string, int> { { "last_death", current_last_death } });
    }

    public void CreateFile(bool overwrite = false)
    {
        // Get our file
        string destination = Application.persistentDataPath + "/save.dat";
        FileStream file;

        // Verify file exists. If it doesn't, make one
        if (File.Exists(destination))
        {
            // Stop if we don't want to overwrite the existing file.
            if (!overwrite) return;
            file = File.OpenWrite(destination);
        }
        else file = File.Create(destination);

        // Format new data
        GameData data = new GameData(current_global_score, current_highest_endless, current_day1_score, current_day2_score, current_day3_score, current_day4_score, current_day5_score, current_last_death, current_last_day);
        BinaryFormatter bf = new BinaryFormatter();
        bf.Serialize(file, data);
        file.Close();
    }

    public void SaveFile(Dictionary<string, int> save_data)
    {
        // Get our file
        string destination = Application.persistentDataPath + "/save.dat";
        FileStream file;

        // Verify it exists, return error if it doesn't
        // Open to read
        if (File.Exists(destination)) file = File.OpenRead(destination);
        else
        {
            Debug.LogError("File not found");
            return;
        }

        BinaryFormatter bf = new BinaryFormatter();
        GameData data = (GameData)bf.Deserialize(file);
        file.Close();

        // Update save file with data we want to save
        foreach (var entry in save_data)
        {
            if (entry.Key == "global_score") data.global_score = entry.Value;
            if (entry.Key == "highest_endless") data.highest_endless = entry.Value;
            if (entry.Key == "day1_score") data.day1_score = entry.Value;
            if (entry.Key == "day2_score") data.day2_score = entry.Value;
            if (entry.Key == "day3_score") data.day3_score = entry.Value;
            if (entry.Key == "day4_score") data.day4_score = entry.Value;
            if (entry.Key == "day5_score") data.day5_score = entry.Value;
            if (entry.Key == "last_death") data.last_death = entry.Value;
            if (entry.Key == "last_day") data.last_day = entry.Value;
        }

        // Verify it exists, return error if it doesn't
        // Open to write
        if (File.Exists(destination)) file = File.OpenWrite(destination);
        else
        {
            Debug.LogError("File not found");
            return;
        }

        bf.Serialize(file, data);
        file.Close();

        Debug.Log("Global score: " + data.global_score);
        Debug.Log("Highest endless: " + data.highest_endless);
        Debug.Log("Day 1 score: " + data.day1_score);
        Debug.Log("Day 2 score: " + data.day2_score);
        Debug.Log("Day 3 score: " + data.day3_score);
        Debug.Log("Day 4 score: " + data.day4_score);
        Debug.Log("Day 5 score: " + data.day5_score);
        Debug.Log("Last death: " + data.last_death);
        Debug.Log("Last day: " + data.last_day);
    }

    public void LoadFile()
    {
        // Get our file
        string destination = Application.persistentDataPath + "/save.dat";
        FileStream file;

        // Verify it exists, return error if it doesn't
        if (File.Exists(destination)) file = File.OpenRead(destination);
        else
        {
            Debug.LogError("File not found");
            return;
        }

        BinaryFormatter bf = new BinaryFormatter();
        GameData data = (GameData)bf.Deserialize(file);
        file.Close();

        // Update current scores with saved scores
        current_global_score = data.global_score;
        current_highest_endless = data.highest_endless;
        current_day1_score = data.day1_score;
        current_day2_score = data.day2_score;
        current_day3_score = data.day3_score;
        current_day4_score = data.day4_score;
        current_day5_score = data.day5_score;
        current_last_death = data.last_death;
        current_last_day = data.last_day;

        Debug.Log("Global score: " + data.global_score);
        Debug.Log("Highest endless: " + data.highest_endless);
        Debug.Log("Day 1 score: " + data.day1_score);
        Debug.Log("Day 2 score: " + data.day2_score);
        Debug.Log("Day 3 score: " + data.day3_score);
        Debug.Log("Day 4 score: " + data.day4_score);
        Debug.Log("Day 5 score: " + data.day5_score);
        Debug.Log("Last death: " + data.last_death);
        Debug.Log("Last day: " + data.last_day);
    }
}