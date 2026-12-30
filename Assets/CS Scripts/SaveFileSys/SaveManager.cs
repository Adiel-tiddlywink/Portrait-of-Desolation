using System.Collections.Generic;
using System.IO;
using UnityEngine;
using UnityEngine.SceneManagement;

public class SaveManager : MonoBehaviour
{
    public static SaveManager Instance;

    [Header("Dev Toggle")]
    public bool enableSaving = false;
    public int activeSlot = 0;

    [Header("Current Save State")]
    public SaveData data = new SaveData();

    private string mainMenuSceneName = "MainMenu";
    private string SavePath => Path.Combine(Application.persistentDataPath, $"save_{activeSlot}.json");

    private void Awake()
    {
        if (Instance != null && Instance != this)
        {
            Destroy(gameObject);
            return;
        }

        Instance = this;
        DontDestroyOnLoad(gameObject);

        if (enableSaving)
        {
            LoadGame(activeSlot);
        }
    }

    private void OnEnable()
    {
        SceneManager.sceneLoaded += OnSceneLoaded;
    }

    private void OnDisable()
    {
        SceneManager.sceneLoaded -= OnSceneLoaded;
    }

    private void OnSceneLoaded(Scene scene, LoadSceneMode mode)
    {
        if (!enableSaving) return;
        if (scene.name == mainMenuSceneName) return;

        ApplyLoadedPosition();
    }

    private void Update()
    {
        if (!enableSaving) return;
        if (SceneManager.GetActiveScene().name == mainMenuSceneName) return;

        data.playTime += Time.deltaTime;
    }

    public void SaveGame()
    {
        if (!enableSaving) return;

        string json = JsonUtility.ToJson(data, true);
        File.WriteAllText(SavePath, json);
    }

    public void LoadGame(int slot)
    {
        activeSlot = slot;
        if (!enableSaving) return;

        if (!File.Exists(SavePath))
        {
            data = new SaveData { slotIndex = slot };
            return;
        }

        string json = File.ReadAllText(SavePath);
        data = JsonUtility.FromJson<SaveData>(json);

        if (SceneManager.GetActiveScene().name != mainMenuSceneName)
        {
            ApplyLoadedPosition();
        }
    }

    public void SetCheckpoint(string roomName, Vector2 position)
    {
        data.currentRoomName = roomName;
        data.respawnPosition = position;
    }

    public void SetFlag(string flagId)
    {
        if (string.IsNullOrEmpty(flagId)) return;

        if (!data.worldFlags.Contains(flagId))
        {
            data.worldFlags.Add(flagId);
        }
    }

    public bool HasFlag(string flagId)
    {
        return data.worldFlags.Contains(flagId);
    }

    public void RecordDeath()
    {
        data.deathCount++;
        SaveGame();
    }

    private void ApplyLoadedPosition()
    {
        if (string.IsNullOrEmpty(data.currentRoomName)) return;
        if (!File.Exists(SavePath)) return;

        // Collect all unique rooms referenced by RoomExits in the freshly loaded scene
        HashSet<GameObject> sceneRooms = new HashSet<GameObject>();
        RoomExit[] exits = FindObjectsByType<RoomExit>(FindObjectsInactive.Include);
        foreach (RoomExit exit in exits)
        {
            if (exit.currentRoom != null) sceneRooms.Add(exit.currentRoom);
            if (exit.nextRoom != null) sceneRooms.Add(exit.nextRoom);
        }

        GameObject targetRoom = null;
        foreach (GameObject room in sceneRooms)
        {
            bool isSavedRoom = room.name == data.currentRoomName;
            room.SetActive(isSavedRoom);
            if (isSavedRoom) targetRoom = room;
        }

        GameObject player = GameObject.FindGameObjectWithTag("Player");
        if (player != null && targetRoom != null)
        {
            player.transform.position = data.respawnPosition;
            Rigidbody2D body = player.GetComponent<Rigidbody2D>();
            if (body != null) body.position = data.respawnPosition;
            Physics2D.SyncTransforms();

            PlayerHealth health = player.GetComponent<PlayerHealth>();
            if (health != null)
            {
                health.SetRespawnPosition(data.respawnPosition);
            }

            if (CameraFollow.Instance != null)
            {
                CameraFollow.Instance.SnapToTarget();
            }
        }
    }

    [ContextMenu("Delete Active Save File")]
    public void DeleteSaveFile()
    {
        if (File.Exists(SavePath))
        {
            File.Delete(SavePath);
            Debug.Log($"Deleted save file at: {SavePath}");
        }
        data = new SaveData { slotIndex = activeSlot };
    }
}
