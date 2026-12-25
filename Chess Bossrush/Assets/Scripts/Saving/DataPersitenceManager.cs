using ChessEngine.Core;
using NUnit.Framework;
using System.Linq;
using Unity.VisualScripting;
using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class DataPersitenceManager : MonoBehaviour 
{
    [SerializeField] string fileName;
    private GameData gameData;
    List<IDataPersistence> dataPersitenceObjects;

    public static DataPersitenceManager instance { get; private set; }
    FileDataHandler fileDataHandler;

    private void Awake()
    {
        if (instance != null)
            Debug.Log("Found more than one Data Persistence Manager in scene");
        instance = this;
    }

    private void Start()
    {
        this.fileDataHandler = new FileDataHandler(Application.persistentDataPath, fileName);
        this.dataPersitenceObjects = FindAllDataPersistenceObjects();
        LoadGame();
    }
    public void NewGame()
    {
        gameData = new GameData();
        this.LoadGame();
    }

    public void LoadGame()
    {

        this.gameData = fileDataHandler.Load();

        if (gameData == null)
        {
            Debug.Log("Nothing was found creating new game");
            NewGame();
        }

        foreach (IDataPersistence dataPersistenceObj in dataPersitenceObjects)
        {
            dataPersistenceObj.LoadData(gameData);
        }

        Debug.Log(gameData.savedFENGame);
    }

    public void SaveGame()
    {
        foreach (IDataPersistence dataPersistenceObj in dataPersitenceObjects)
        {
            dataPersistenceObj.SaveData(ref gameData);
        }
        Debug.Log($"The Position Saved = {gameData.savedFENGame}");
        fileDataHandler.Save(gameData);
    }

    private List<IDataPersistence> FindAllDataPersistenceObjects()
    {
        IEnumerable<IDataPersistence> dataPersistences = FindObjectsOfType<MonoBehaviour>().OfType<IDataPersistence>();

        return new List<IDataPersistence>(dataPersistences);
    }
}
