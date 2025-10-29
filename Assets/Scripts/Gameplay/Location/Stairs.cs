using UnityEngine;

// Class for locations of type Stairs

[CreateAssetMenu(menuName = "Location/Stairs")]
public class Stairs : LocationSO
{
    [Header("Navigation")]
    public LocationSO nextLocation;     // Location that loads from transition
}