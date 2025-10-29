using Unity.AppUI.UI;
using UnityEngine;

// Class for locations of type Classroom

[CreateAssetMenu(menuName = "Location/Classroom")]
public class Classroom : LocationSO
{
    public LocationSO nextLocation;     // Location that loads when room is exited

    [Header("Special")]
    public bool isSpecialRoom;          // Rooms that are not common rooms and have specific dialog
    public int specialID;               // ID for special rooms

    [Header("Puzzle")]
    public bool opensPuzzle;            // Rooms that open a puzzle when entered
    public string topic;                // Puzzle topic
}