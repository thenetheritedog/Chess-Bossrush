using ChessEngine.Core;
using NUnit.Framework;
using System.Linq;
using Unity.VisualScripting;
using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.SceneManagement;

public class DataPersitenceManager : MonoBehaviour 
{
    

    [SerializeField] string fileName = "Data";
    private GameData gameData;
    List<IDataPersistence> dataPersitenceObjects;

    public static DataPersitenceManager instance { get; private set; }
    FileDataHandler fileDataHandler;

    [RuntimeInitializeOnLoadMethod(RuntimeInitializeLoadType.BeforeSceneLoad)]
    public static void Initialize()
    {
        GameObject managerInst = new GameObject("DataManager");
        DataPersitenceManager managerScriptInst = managerInst.AddComponent<DataPersitenceManager>();
        if (instance != null && instance != managerScriptInst)
        {
            Debug.Log("Found more than one Data Persistence Manager in scene");
            return;
        }
        managerScriptInst.NewGame();
        instance = managerScriptInst;
        DontDestroyOnLoad(managerInst);
    }

    private void Start()
    {
        fileDataHandler = new FileDataHandler(Application.persistentDataPath, fileName);
        dataPersitenceObjects = FindAllDataPersistenceObjects();
        LoadGame();
    }

    
    public void NewGame()
    {
        gameData = new GameData();
        if (fileDataHandler == null)
            fileDataHandler = new FileDataHandler(Application.persistentDataPath, fileName);
        fileDataHandler.Save(gameData);
        LoadGame();
    }

    public void LoadGame()
    {

        gameData = fileDataHandler.Load();

        if (gameData == null)
        {
            Debug.Log("Nothing was found creating new game");
            NewGame();
        }
        if (dataPersitenceObjects == null)
            return;
        foreach (IDataPersistence dataPersistenceObj in dataPersitenceObjects)
        {
            dataPersistenceObj.LoadData(gameData);
        }

    }

    public void SaveGame()
    {
        foreach (IDataPersistence dataPersistenceObj in dataPersitenceObjects)
        {
            dataPersistenceObj.SaveData(ref gameData);
        }
        fileDataHandler.Save(gameData);
    }

    private List<IDataPersistence> FindAllDataPersistenceObjects()
    {
        IEnumerable<IDataPersistence> dataPersistences = FindObjectsByType<MonoBehaviour>(sortMode: FindObjectsSortMode.None).OfType<IDataPersistence>();

        return new List<IDataPersistence>(dataPersistences);
    }

    public void SetUpNewScene()
    {
        fileDataHandler = new FileDataHandler(Application.persistentDataPath, fileName);
        dataPersitenceObjects = FindAllDataPersistenceObjects();
        Time.timeScale = 1f;
        LoadGame();
    }
}
