using UnityEngine;
using ChessEngine.Core;
using System.Linq;
using System.Collections;
using NUnit.Framework;
using ChessEngine.Bot;

public class EnemyBot : MonoBehaviour
{
    [SerializeField] BoardLogic board;
    ChessBot bot;

    private void Start()
    {
        bot = new ChessBot(PieceColor.Black,board.ChessEngine);
    }


    public void MakeMove(Engine engine)
    {
        var move = bot.ChooseBest(4);
        
        StartCoroutine(MovingToPosAnimation(move.From,move.To,move.Promotion));
    }

    IEnumerator MovingToPosAnimation(Position from, Position to, PieceType? promotion)
    {
        if (board.equinBoardState[from.ToIndex()] == null)
            yield return new WaitForSeconds(0.1f);
        EquinPieceLogic pieceSelected = board.equinBoardState[from.ToIndex()];
        pieceSelected.UsePiece();
        pieceSelected.isSelectedRightNow = true;
        yield return new WaitForSeconds(0.01f);
        pieceSelected.UpdatePiecePos(board.transform.GetChild(to.ToIndex()).transform.localPosition);
        yield return new WaitForSeconds(0.01f);
        board.UpdateBoardPos(from, to, promotion);
        
        
    }
}
