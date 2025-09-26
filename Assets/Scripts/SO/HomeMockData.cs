using UnityEngine;

[CreateAssetMenu(fileName = "HomeMockData", menuName = "WarRumble/Home Mock Data")]
public class HomeMockData : ScriptableObject
{
    public PlayerProfile profile = new PlayerProfile { username = "Silvester", gold = 1234 };
    public string[] news = {
        "Season 5 begins!",
        "New mini: Footie Elite",
        "Double gold weekend"
    };
}
