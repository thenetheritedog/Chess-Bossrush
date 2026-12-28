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


}
