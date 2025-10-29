using UnityEngine;
using System.Collections.Generic;
using System.Linq;

public class LocationDatabase : MonoBehaviour
{
    public static LocationDatabase Instance { get; private set; }
    private Dictionary<string, LocationSO> locationDict;
    private Dictionary<string, LocationSO> puzzleLocations;

    // Creates Instance OnAwake
    void Awake()
    {
        if (Instance == null)
        {
            Instance = this;
            DontDestroyOnLoad(gameObject);
            LoadAllLocations();
            AssignPuzzles();
        }
        else
        {
            Destroy(gameObject);
        }
        GameManager.Instance.InitializeGameScene();
    }

    // Loads all locations from resources and creates a dictionary with ID + location pairs
    private void LoadAllLocations()
    {
        locationDict = new Dictionary<string, LocationSO>();
        LocationSO[] allLocations = Resources.LoadAll<LocationSO>("Locations");

        foreach (var loc in allLocations)
        {
            if (!locationDict.ContainsKey(loc.id))
            {
                locationDict.Add(loc.id, loc);
            } 
            else
            {
                Debug.LogWarning($"Duplicate location ID found: {loc.id}");
            }   
        }
    }

    // Searches dictionary for the location with specified ID
    public LocationSO GetLocationByID(string id)
    {
        if (locationDict.TryGetValue(id, out var loc))
        {
            return loc;
        }
        else
        {
            Debug.LogError($"Location with ID '{id}' not found!");
            return null;
        }
    }

    // Assigns puzzles to classrooms
    public void AssignPuzzles()
    {
        puzzleLocations = new Dictionary<string, LocationSO>();

        // Creates a list of all classrooms
        List<Classroom> classroomList = new List<Classroom>();

        for (int i = 0; i < locationDict.Count; i++)
        {
            if (locationDict.ElementAt(i).Value is Classroom classroom)
            {
                classroom.opensPuzzle = false;
                classroom.topic = "";
                classroomList.Add(classroom);
            }
        }

        // Checks if save has puzzle data
        if (GameManager.Instance.currentSave.puzzleProgress.Any())
        {
            Debug.Log("Loading puzzle locations");

            List<PuzzleSaveData> puzzleProgress = GameManager.Instance.currentSave.puzzleProgress;

            for (int i = 0; i < puzzleProgress.Count; i++)
            {
                for (int j = 0; j < classroomList.Count; j++)
                {
                    // Updates classroom data with saved puzzle data
                    if (classroomList[j].id == puzzleProgress[i].roomID && !puzzleProgress[i].isCompleted)
                    {
                        classroomList[j].opensPuzzle = true;
                        classroomList[j].topic = puzzleProgress[i].topic;

                        puzzleLocations.Add(classroomList[j].topic, classroomList[j]);

                        Debug.Log("Room " + classroomList[j].id + " has puzzle " + classroomList[j].topic);

                        break;
                    }
                }
            }
        }
        else
        {
            Debug.Log("Creating puzzle locations");

            for (int i = 0; i < PuzzleManager.Instance.puzzleTypes.Length; i++)
            {
                // Randomly selects rooms to place assign puzzles
                int roomIndex = Random.Range(0, classroomList.Count);

                while (classroomList[roomIndex].opensPuzzle || classroomList[roomIndex].isSpecialRoom)
                {
                    roomIndex = Random.Range(0, classroomList.Count);
                }

                classroomList[roomIndex].opensPuzzle = true;
                classroomList[roomIndex].topic = PuzzleManager.Instance.puzzleTypes[i];

                puzzleLocations.Add(classroomList[roomIndex].topic, classroomList[roomIndex]);

                Debug.Log("Room " +  classroomList[roomIndex].id + " has puzzle " + classroomList[roomIndex].topic);

                
            }

            // Saves data
            GameManager.Instance.SavePuzzleLocation(puzzleLocations);
        }
    }
    // Resets LocationDatabase Instance
    public void ResetInstance()
    {
        Debug.Log("Reseting LocationDatabase Instance");
        Destroy(gameObject);
    }
}
