using System.Collections.Generic;
using UnityEngine;

// Class for locations of type Corridor

[CreateAssetMenu(menuName = "Location/Corridor")]
public class Corridor : LocationSO
{
    [Header("Hotspots")]
    public List<HotspotData> hotspots;      // Interactable buttons for navigation and interaction

}