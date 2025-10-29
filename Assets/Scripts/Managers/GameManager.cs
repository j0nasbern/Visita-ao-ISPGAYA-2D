using System.Collections.Generic;
using System.Linq;
using UnityEngine;
using UnityEngine.SceneManagement;

public class GameManager : MonoBehaviour
{
    public static GameManager Instance;

    [HideInInspector]
    public SaveData currentSave;

    public LocationSO newGameStartLocation;     // Start location for new games

    // Creates Instance OnAwake
    private void Awake()
    {
        if (Instance == null)
        {
            Instance = this;
            DontDestroyOnLoad(gameObject);
        }
        else
        {
            Destroy(gameObject);
        }
    }

    // Creates and initializes new save data
    public void StartNewGame()
    {
        Debug.Log("Starting new game");
        currentSave = new SaveData();
        currentSave.currentLocationID = newGameStartLocation.id;
        currentSave.hasSeenIntro = false;
        currentSave.completedPuzzles = 0;
    }

    // Loads game data from save file
    public void LoadGame()
    {
        Debug.Log("Loading game");
        currentSave = SaveManager.Load();
        if (currentSave == null)
        {
            StartNewGame();     // Starts new game if no save file is found
        }
    }

    // Saves current location on save file
    public void SaveCurrentLocation()
    {
        Debug.Log("Saving current location");
        if (LocationManager.Instance != null)
        {
            currentSave.currentLocationID = LocationManager.Instance.GetCurrentLocationID();
        }
        SaveManager.Save(currentSave);
    }

    // Saves puzzle locations after they are assigned
    public void SavePuzzleLocation(Dictionary<string, LocationSO> puzzleLocations)
    {
        Debug.Log("Saving puzzle locations");
        if (LocationDatabase.Instance != null && PuzzleManager.Instance != null)
        {
            for (int i = 0; i < puzzleLocations.Count; i++)
            {
                PuzzleSaveData puzzleData = new PuzzleSaveData(puzzleLocations.ElementAt(i).Value.id, puzzleLocations.ElementAt(i).Key, false, 0);
                currentSave.puzzleProgress.Add(puzzleData);
            }
        }
        SaveManager.Save(currentSave);
    }

    // Updates puzzle data when a puzzle is completed
    public void UpdatePuzzleInfo(string puzzleTopic, int answers)
    {
        Debug.Log("Updating puzzle info for puzzle: " + puzzleTopic);
        for (int i = 0; i < currentSave.puzzleProgress.Count; i++)
        {
            if (currentSave.puzzleProgress[i].topic == puzzleTopic)
            {
                currentSave.puzzleProgress[i].correctAnswers = answers;
                currentSave.puzzleProgress[i].isCompleted = true;
                break;
            }
        }

        currentSave.completedPuzzles++;
        
        SaveManager.Save(currentSave);
    }

    public void UpdateIntro()
    {
        Debug.Log("Updating intro status to seen");
        currentSave.hasSeenIntro = true;
        SaveManager.Save(currentSave);
    }

    // Resets save and managers when game ends
    public void EndGame()
    {
        LocationManager.Instance.ResetInstance();
        PuzzleManager.Instance.ResetInstance();
        LocationDatabase.Instance.ResetInstance();
        SaveManager.DeleteSave();
        SceneManager.LoadScene("MenuScene");
    }

    // Starts game scene with location in save file
    public void InitializeGameScene()
    {
        string id = currentSave.currentLocationID;
        if (!string.IsNullOrEmpty(id))
        {
            LocationManager.Instance.LoadLocationByID(id);
        }
    }
}
