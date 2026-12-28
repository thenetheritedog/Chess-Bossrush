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
    [SerializeField] string fileName;
    private GameData gameData;
    List<IDataPersistence> dataPersitenceObjects;

    public static DataPersitenceManager instance { get; private set; }
    FileDataHandler fileDataHandler;

    
    private void Awake()
    {
        if (instance != null && instance != this)
        {
            Debug.Log("Found more than one Data Persistence Manager in scene");
            Destroy(gameObject);
            return;
        }
        NewGame();
        instance = this;
        DontDestroyOnLoad(gameObject);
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
        IEnumerable<IDataPersistence> dataPersistences = FindObjectsOfType<MonoBehaviour>().OfType<IDataPersistence>();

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
