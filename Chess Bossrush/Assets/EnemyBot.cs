using UnityEngine;
using ChessEngine.Core;

public class EnemyBot : MonoBehaviour
{
    BoardLogic board;

    void Start()
    {
        board = FindAnyObjectByType<BoardLogic>();
    }

    public void MakeMove(Engine engine)
    {
        
    }
}
