using System.Collections.Generic;
using System.IO;
using System.Linq;
using UnityEngine;

public class SaveManager : MonoBehaviour
{
    private string saveFilePath;
    public static bool RunActive;

    [RuntimeInitializeOnLoadMethod(RuntimeInitializeLoadType.SubsystemRegistration)]
    private static void ResetRunState()
    {
        RunActive = false;
    }

    private void Awake()
    {
        saveFilePath = Application.persistentDataPath + "/save.json";
    }

    private void OnApplicationQuit()
    {
        if (RunActive)
        {
            SaveGame();
        }
    }

    public void SaveGame()
    {
        Save data = new Save();

        IEnumerable<ISaveable> saveables = FindObjectsByType<MonoBehaviour>(
                FindObjectsInactive.Include,
                FindObjectsSortMode.None
            )
            .OfType<ISaveable>();

        foreach (ISaveable saveable in saveables)
        {
            saveable.SaveData(data);
        }

        string json = JsonUtility.ToJson(data, true);
        File.WriteAllText(saveFilePath, json);
    }

    public void LoadGame()
    {
        if (!File.Exists(saveFilePath))
        {
            return;
        }

        string json = File.ReadAllText(saveFilePath);
        Save data = JsonUtility.FromJson<Save>(json);

        IEnumerable<ISaveable> saveables = FindObjectsByType<MonoBehaviour>(
                FindObjectsInactive.Include,
                FindObjectsSortMode.None
            )
            .OfType<ISaveable>();

        foreach (ISaveable saveable in saveables)
        {
            saveable.LoadData(data);
        }

        RunActive = true;
    }

    public void DeleteSave()
    {
        RunActive = false;

        if (File.Exists(saveFilePath))
        {
            File.Delete(saveFilePath);
        }
    }
}