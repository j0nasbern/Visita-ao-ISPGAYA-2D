using Unity.VisualScripting;
using UnityEngine;

// Base class for Locations

public class LocationSO : ScriptableObject
{
    [Header("Identification")]
    public string id;       // Location identifier that follows the pattern {locationtype}_{floor}_{roomID/extras}


    [Header("Classification")]
    public int floor;       // Floor that the location is in
    public int roomID;      // Identifier within the floor for that location type

    [Header("Visuals")]
    public Sprite backgroundImage;      // Image sprite for the location

    public void Awake()
    {
        id = this.name;     // Location ID is equal to the name of the GameObject OnAwake
    }
}

// Data class for hotspots

[System.Serializable]
public class HotspotData
{
    public string hotspotName;          // Name of each hotspot
    public Sprite hotspotMask;          // Alpha mask of each hotspot
    public LocationSO linkedLocation;   // Location that the hotspot links to
}