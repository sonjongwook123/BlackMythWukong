using UnityEngine;

public class DataManager : MonoBehaviour
{
    public static DataManager Instance { get; private set; }
    public Enemy.EnemyData EnemyDatabase { get; private set; }

    void Awake()
    {
        if (Instance == null)
        {
            Instance = this;
            DontDestroyOnLoad(gameObject);
            LoadEnemyData();
        }
        else
        {
            Destroy(gameObject);
        }
    }

    private void LoadEnemyData()
    {
        TextAsset jsonFile = Resources.Load<TextAsset>("EnemyData");
        if (jsonFile != null)
        {
            EnemyDatabase = JsonUtility.FromJson<Enemy.EnemyData>(jsonFile.text);
        }
        else
        {
            Debug.LogError("Failed to load EnemyData.json. Make sure it's in a Resources folder.");
        }
    }

    public Enemy.EnemyStats GetEnemyStats(string enemyName)
    {
        foreach (var stats in EnemyDatabase.enemies)
        {
            if (stats.enemyName == enemyName)
            {
                return stats;
            }
        }
        Debug.LogError($"Enemy stats not found for name: {enemyName}");
        return null;
    }
}