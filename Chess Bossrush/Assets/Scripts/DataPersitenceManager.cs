using ChessEngine.Core;
using NUnit.Framework;
using System.Linq;
using Unity.VisualScripting;
using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class DataPersitenceManager : MonoBehaviour 
{
    private GameData gameData;
    private List<IDataPersistence> dataPersitenceObjects;

    public static DataPersitenceManager instance { get; private set; }


    private void Awake()
    {
        if (instance != null)
            Debug.Log("Found more than one Data Persistence Manager in scene");
        instance = this;
    }

    private void Start()
    {
        this.dataPersitenceObjects = FindAllDataPersistenceObjects();
        LoadGame();
    }
    public void NewGame()
    {
        gameData = new GameData();
    }

    public void LoadGame()
    {
        if (gameData == null)
        {
            Debug.Log("Nothing was found creating new game");
            NewGame();
        }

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
    }

    private List<IDataPersistence> FindAllDataPersistenceObjects()
    {
        IEnumerable<IDataPersistence> dataPersistences = FindObjectsOfType<MonoBehaviour>().OfType<IDataPersistence>();

        return new List<IDataPersistence>(dataPersistences);
    }
}
