using UnityEngine;
using ChessEngine.Core;
using System.Linq;
using System.Collections;
using NUnit.Framework;

public class EnemyBot : MonoBehaviour
{
    [SerializeField] BoardLogic board;



    public void MakeMove(Engine engine)
    {
        var legalMoves = engine.LegalMoves;
        int ranMove = Random.Range(0, legalMoves.Count);
        
        StartCoroutine(MovingToPosAnimation(legalMoves[ranMove].From, legalMoves[ranMove].To));
    }

    IEnumerator MovingToPosAnimation(Position from, Position to)
    {
        if (board.equinBoardState[from.ToIndex()] == null)
            yield return new WaitForSeconds(0.1f);
        EquinPieceLogic pieceSelected = board.equinBoardState[from.ToIndex()];
        pieceSelected.UsePiece();
        pieceSelected.isSelectedRightNow = true;
        yield return new WaitForSeconds(0.01f);
        pieceSelected.UpdatePiecePos(board.transform.GetChild(to.ToIndex()).transform.localPosition);
        yield return new WaitForSeconds(0.01f);
        if (board.UpdateBoardPos(from, to)) 
        {
            board.UpdateBoardPos(from, to, PieceType.Queen);
        }
        
    }
}
