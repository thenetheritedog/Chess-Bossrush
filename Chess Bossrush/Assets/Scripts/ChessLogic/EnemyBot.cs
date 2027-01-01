using UnityEngine;
using ChessEngine.Core;
using System.Linq;
using System.Collections;
using NUnit.Framework;
using ChessEngine.Bot;
using System.Threading;

public class EnemyBot : MonoBehaviour
{
    [SerializeField] BoardLogic board;
    public ChessBot bot;
    bool playerStoppedTime;
    public enum StateOfCalc
    {
        None,
        Calculating,
        MakingMove,
    }
    public StateOfCalc stateOfCalc;

    private void Start()
    {

    }


    public async void MakeMove(Engine engine)
    {
        stateOfCalc = StateOfCalc.Calculating;
        if (!Timer.timerInstance.stopTime)
        {
            playerStoppedTime = false;
            Timer.timerInstance.StopTimer();
        }
        else
            playerStoppedTime = true;

        var move = await bot.ChooseBestAsync();

        if (stateOfCalc == StateOfCalc.None || this == null)
        {
            return;
        } 
        stateOfCalc = StateOfCalc.MakingMove;
        StartCoroutine(MovingToPosAnimation(move.From,move.To,move.Promotion));
    }

    public IEnumerator MovingToPosAnimation(Position from = new Position(), Position to = new Position(), PieceType? promotion = null)
    {
        if (promotion.Value == PieceType.None)
            promotion = null;
        EquinPieceLogic pieceSelected = board.equinBoardState[from.ToIndex()];
        if (stateOfCalc != StateOfCalc.MakingMove)
            yield break;
        if (Time.timeScale != 1f)
            yield return new WaitUntil(() => Time.timeScale == 1f);
        pieceSelected.UsePiece();
        pieceSelected.UpdatePiecePos(board.transform.GetChild(from.ToIndex()).transform.localPosition);
        pieceSelected.isSelectedRightNow = true;
        yield return new WaitForSeconds(0.5f);
        if (stateOfCalc != StateOfCalc.MakingMove)
            yield break;
        pieceSelected.UpdatePiecePos(board.transform.GetChild(to.ToIndex()).transform.localPosition);
        yield return new WaitForSeconds(0.5f);
        if (stateOfCalc != StateOfCalc.MakingMove)
            yield return null;
        board.UpdateBoardPos(from, to, promotion);
        board.RemoveAllLitUpSquares();
        stateOfCalc = StateOfCalc.None;
        if (!playerStoppedTime && Timer.timerInstance.stopTime)
            Timer.timerInstance.StopTimer();
    }
}
