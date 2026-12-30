using System.Collections.Generic;
using UnityEngine;

[System.Serializable]
public class SaveData
{
    public int slotIndex = 0;

    // Player stats
    public float playTime = 0f;
    public int deathCount = 0;
    public int maxHealth = 5;
    public float currentEnergy = 0f;

    // Current room and spawn coordinates
    public string currentRoomName = "Room_01";
    public Vector2 respawnPosition = Vector2.zero;

    // Core abilities
    public bool hasDash = false;
    public bool hasWallJump = false;
    public bool hasDoubleJump = false;

    // Unlimited room flags (doors, keys, pickups, visited rooms, NPC states)
    public List<string> worldFlags = new List<string>();
}
