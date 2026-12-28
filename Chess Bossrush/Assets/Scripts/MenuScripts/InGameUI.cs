using UnityEngine;
using UnityEngine.UIElements;

public class InGameUI : MenuScript, IDataPersistence
{
    
    VisualElement hpFillPlayer;
    VisualElement hpFillEnemy;
    VisualElement poiseFillPlayer;
    VisualElement poiseFillEnemy;
    Label minuteUntilSwap;
    Label secondUntilSwap;
    Label milliSecondUntilSwap;
    Timer timer;
    protected override void OnRootReady()
    {
        timer = new Timer(minuteUntilSwap, secondUntilSwap, milliSecondUntilSwap);
    }
    private void Update()
    {
        timer.UpdateText();
    }

    public void LoadData(GameData data) 
    {
        SetPlayerHealth(data.healthPlayer);
        SetEnemyHealth(data.healthBoss);
    }
    public void SaveData(ref GameData data) { }
    public void SetPlayerHealth(float percentage)
    {
        hpFillPlayer.style.width = new StyleLength(Length.Percent(percentage * 100));
    }

    public void SetEnemyHealth(float percentage)
    {
        hpFillEnemy.style.width = new StyleLength(Length.Percent(percentage * 100));
    }

    public void SetPlayerPoise(float percentage)
    {
        poiseFillPlayer.style.width = new StyleLength(Length.Percent(percentage * 100));
    }

    public void SetEnemyPoise(float percentage)
    {
        poiseFillEnemy.style.width = new StyleLength(Length.Percent(percentage * 100));
    }

}
