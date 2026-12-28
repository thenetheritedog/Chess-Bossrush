using UnityEngine;
using UnityEngine.InputSystem;
using UnityEngine.SceneManagement;

public class InputChess : MonoBehaviour
{

    ChessPlayerScript player;
    BoardLogic boardLogic;

    void Start()
    {
        player = GetComponent<ChessPlayerScript>();
        boardLogic = FindAnyObjectByType<BoardLogic>();
        Cursor.lockState = CursorLockMode.None;
    }

    // Update is called once per frame
    
    public void OnPoint(InputValue inputVal)
    {
        player.mousePos = inputVal.Get<Vector2>();
        player.MovePiece(inputVal.Get<Vector2>());
    }

    public void OnClick(InputValue inputVal)
    {
        if (inputVal.Get<float>() > 0.5f)
            player.FindPiece();

    }

    public void OnMenu(InputValue inputVal)
    {
        DataPersitenceManager.instance.NewGame();
        SceneManager.LoadScene(0);
    }

    //public void OnJump(InputValue inputVal)
    //{
    //    boardLogic.EndGame();
    //}
    public void OnPrevious(InputValue inputVal)
    {
        if (Time.timeScale == 1f)
            Time.timeScale = 60f;
        else
            Time.timeScale = 1f;
        if (Timer.timerInstance.stopTime)
            Timer.timerInstance.StopTimer();
    }
    public void OnNext(InputValue inputVal)
    {
        Timer.timerInstance.StopTimer();
        Time.timeScale = 1f;
    }

}
