using UnityEngine;
using UnityEngine.InputSystem;
using UnityEngine.SceneManagement;
using UnityEngine.UIElements;

public class TitleScript : MenuScript
{
    VisualElement overview;
    Button continueButton;
    Button fight;
    Button chess;
    Button quit;

    protected override void OnRootReady()
    {
        UnityEngine.Cursor.lockState = CursorLockMode.None;
        continueButton.RegisterCallback<ClickEvent>(RemoveOverview);
        fight.RegisterCallback<ClickEvent>(LoadSceneNeeded);
        chess.RegisterCallback<ClickEvent>(LoadSceneNeeded);
        quit.RegisterCallback<ClickEvent>(Quit);
        if (DataPersitenceManager.instance != null)
            DataPersitenceManager.instance.NewGame();
    }

    void RemoveOverview(ClickEvent evt)
    {
        overview.visible = false;
    }

    void LoadSceneNeeded(ClickEvent evt)
    {
        if (evt.currentTarget == fight)
        {
            SceneManager.LoadScene(2);
        }
        else
            SceneManager.LoadScene(1);
    }

    void Quit(ClickEvent evt)
    {
        Application.Quit();
    }
}
