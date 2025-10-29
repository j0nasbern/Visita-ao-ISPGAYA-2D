using System.Collections.Generic;
using System.IO;
using UnityEngine;

// Data class for the game saves

[System.Serializable]
public class SaveData
{
    public string currentLocationID;        // ID of the last saved location
    public bool hasSeenIntro;               // Player has seen introduction dialog
    public int completedPuzzles;            // Amount of completed puzzles
    public List<PuzzleSaveData> puzzleProgress = new List<PuzzleSaveData>();        // List with saved puzzle data
}

// Data class for the saved puzzle data

[System.Serializable]
public class PuzzleSaveData
{
    public string roomID;           // ID of the room where the puzzle appears
    public string topic;            // Puzzle topic
    public bool isCompleted;        // Player has completed the puzzle
    public int correctAnswers;      // Amount of correct answers

    public PuzzleSaveData(string roomID, string topic, bool isCompleted, int correctAnswers)
    {
        this.roomID = roomID;
        this.topic = topic;
        this.isCompleted = isCompleted;
        this.correctAnswers = correctAnswers;
    }
}

public static class SaveManager
{
    private const string SaveKey = "GameSave";     // Save file location

    // Convert data to json format and write it in save file
    public static void Save(SaveData data)
    {
        string json = JsonUtility.ToJson(data, true);
        PlayerPrefs.SetString(SaveKey, json);
        PlayerPrefs.Save();
        Debug.Log("Game saved to PlayerPrefs");
    }

    // Reads data from save file and deserializes it to SaveData format
    public static SaveData Load()
    {
        if (PlayerPrefs.HasKey(SaveKey))
        {
            string json = PlayerPrefs.GetString(SaveKey);
            return JsonUtility.FromJson<SaveData>(json);
        }

        Debug.Log("No saved data found");
        return null;
    }

    // Deletes the save file
    public static void DeleteSave()
    {
        if (PlayerPrefs.HasKey(SaveKey))
        {
            PlayerPrefs.DeleteKey(SaveKey);
            PlayerPrefs.Save();
            Debug.Log("Save deleted");
        }
    }

    // Saves the save file path
    public static string GetSaveFilePath(string fileName)
    {
        string path = PlayerPrefs.GetString(fileName + "-location");

        if (string.IsNullOrEmpty(path))
        {
            path = Application.persistentDataPath + fileName;

            PlayerPrefs.SetString(fileName + "-location", path);
            PlayerPrefs.Save();
        }

        return path;
    }

    // Checks if save file exists
    public static bool SaveExists() => PlayerPrefs.HasKey(SaveKey);
}
