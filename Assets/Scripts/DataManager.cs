using UnityEngine;
using System.IO;

public class DataManager : MonoBehaviour
{
public static DataManager Instance;
public string PlayerName;
public string BestPlayerName;
public int BestScore;
    private void Awake()
    {
        if (Instance != null)
        {
            Destroy(gameObject);
            return;
        }
        Instance = this;

        DontDestroyOnLoad(gameObject);

        LoadBestScore();
    }
public void LoadBestScore()
{
    string path = Application.persistentDataPath + "/savefile.json";

    if(File.Exists(path))
    {
        string json = File.ReadAllText(path);
        SaveData data = JsonUtility.FromJson<SaveData>(json);

        BestPlayerName = data.BestPlayerName;
        BestScore = data.BestScore;
    }
}
public void SaveBestScore()
{
    SaveData data = new SaveData();
    data.BestPlayerName = BestPlayerName;
    data.BestScore = BestScore;
    string json = JsonUtility.ToJson(data);
    string path = Application.persistentDataPath + "/savefile.json";
    System.IO.File.WriteAllText(path, json);
}
[System.Serializable]
class SaveData
{
    public string BestPlayerName;
    public int BestScore;
}
   
}
