using UnityEngine;
using UnityEngine.UIElements;

public class InGameUI : MenuScript
{
    VisualElement hpFillPlayer;
    VisualElement hpFillEnemy;
    VisualElement poiseFillPlayer;
    VisualElement poiseFillEnemy;

    protected override void OnRootReady()
    {
        
    }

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
