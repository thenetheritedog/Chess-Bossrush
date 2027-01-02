
using System;
using System.Collections;
using UnityEditor.Rendering.Fullscreen.ShaderGraph;
using UnityEngine;
using UnityEngine.Rendering;
using UnityEngine.Rendering.Universal;
using UnityEngine.SceneManagement;

using UnityEngine.UIElements;

public class ChessUIScript : MenuScript, IDataPersistence
{
    
    ChessPlayerScript playerScript;
    

    Label minuteUntilSwap;
    Label secondUntilSwap;
    Label milliSecondUntilSwap;
    Timer timer;
    Button theWorld;
    Button bestMove;
    protected override void OnRootReady()
    {
        playerScript = FindAnyObjectByType<ChessPlayerScript>();

        theWorld.RegisterCallback<ClickEvent>(StopTime);
        bestMove.RegisterCallback<ClickEvent>(BestMove);
    }

    void StopTime(ClickEvent evt)
    {
        int value = playerScript.timeStopItem.CanUseItem();
        theWorld.text = "Stop:" + value;
    }

    void BestMove(ClickEvent evt)
    {
        int value = playerScript.bestMoveItem.CanUseItem();
        bestMove.text = "Best:" + value;
    }

    
    public void LoadData(GameData data)
    {
        timer = new Timer(minuteUntilSwap,secondUntilSwap,milliSecondUntilSwap,data.currentFight);
    }

    public void SaveData(ref GameData data)
    {

    }

    private void Update()
    {
        timer.UpdateText();
        
    }
}

class Timer
{
    Label minuteUntilSwap;
    Label secondUntilSwap;
    Label milliSecondUntilSwap;
    int sceneLoadingWhenFin =1;
    float timeDone = 60;
    public bool stopTime { get; private set; } = false;
    public static Timer timerInstance;

    
    public Timer(Label minute, Label second, Label milliSecond, int sceneLoad =1, float timeStart = 60)
    {
        minuteUntilSwap = minute;
        secondUntilSwap = second;
        milliSecondUntilSwap = milliSecond;
        sceneLoadingWhenFin = sceneLoad;
        timeDone = timeStart;
        timerInstance = this;
        Debug.Log(sceneLoadingWhenFin);
    }

    public void StopTimer()
    {
        stopTime = !stopTime;
    }
    public void UpdateText()
    {
        if (Time.timeScale == 0 || stopTime)
            return;
        timeDone -= Time.deltaTime;
        
        if (timeDone <= 0 )
        {
            minuteUntilSwap.text = $"{0}";
            secondUntilSwap.text = $"{0}\n{0}";
            milliSecondUntilSwap.text = $"{0} \n {0}";
            Time.timeScale = 0f;
            DataPersitenceManager.instance.SaveGame();
            SceneManager.LoadScene(sceneLoadingWhenFin);
            return;
        }
        minuteUntilSwap.text = $"{Mathf.Floor(timeDone / 60f)}";
        float decaSecond = timeDone % 60f;
        float second = decaSecond % 10f;
        float deciSecond = second % 1f;
        float centiSecond = deciSecond % 0.1f;
        decaSecond = Mathf.Floor(decaSecond / 10f);
        second = Mathf.Floor(second);
        deciSecond = Mathf.Floor(deciSecond * 10);
        centiSecond = Mathf.Floor(centiSecond * 100);

        secondUntilSwap.text = $"{decaSecond}\n{second}";
        milliSecondUntilSwap.text = $"{deciSecond}\n{centiSecond}";
    }
}
