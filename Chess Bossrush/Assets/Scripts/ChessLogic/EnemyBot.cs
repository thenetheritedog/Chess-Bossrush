using UnityEngine;
using ChessEngine.Core;
using System.Linq;
using System.Collections;
using NUnit.Framework;
using ChessEngine.Bot;
using System.Threading.Tasks;

public class EnemyBot : MonoBehaviour
{
    [SerializeField] BoardLogic board;
    ChessBot bot;

    private void Start()
    {
        
    }


    public async void MakeMove(Engine engine)
    {
        if (bot == null)
            bot = new ChessBot(PieceColor.Black, engine);
        var move = await bot.ChooseBestAsync();
        
        StartCoroutine(MovingToPosAnimation(move.From,move.To,move.Promotion));
    }

    IEnumerator MovingToPosAnimation(Position from, Position to, PieceType? promotion)
    {
        if (board.equinBoardState[from.ToIndex()] == null)
            yield return new WaitForSeconds(0.1f);
        if (promotion.Value == PieceType.None)
            promotion = null;
        EquinPieceLogic pieceSelected = board.equinBoardState[from.ToIndex()];
        pieceSelected.UsePiece();
        pieceSelected.UpdatePiecePos(board.transform.GetChild(from.ToIndex()).transform.localPosition);
        pieceSelected.isSelectedRightNow = true;
        yield return new WaitForSeconds(0.5f);
        pieceSelected.UpdatePiecePos(board.transform.GetChild(to.ToIndex()).transform.localPosition);
        yield return new WaitForSeconds(0.5f);
        board.UpdateBoardPos(from, to, promotion);
        board.RemoveAllLitUpSquares();
        
    }
}
