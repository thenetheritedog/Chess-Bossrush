using System.Collections;
using UnityEngine;
using UnityEngine.ProBuilder.Shapes;

public class PieceLogic : MonoBehaviour
{
    public bool black;
    [SerializeField] protected BoardLogic boardLogic;


    float elapsedDuration;

    Vector3 oldPosition;
    Vector3 wantedPosition;

    public int xBase;
    public int yBase;

    public bool isSelectedRightNow;


    AnimationCurve moveCurve;
    protected virtual void Start()
    {

        boardLogic = FindAnyObjectByType<BoardLogic>();
        moveCurve = boardLogic.moveCurve;

        Vector3 pos = transform.localPosition;
        pos.x = Mathf.Floor(transform.localPosition.x * 8 / 3);
        pos.y = Mathf.Floor(transform.localPosition.y * 8 / 3);

        xBase = (int)pos.x;
        xBase += 4;
        yBase = (int)pos.y;
        yBase += 4;
        gameObject.name = gameObject.name[0].ToString();
        if (GetComponent<Renderer>().material.color.b < 0.5f)
        {
            black = true;
            gameObject.name = gameObject.name.ToLower();
        }

        boardLogic.boardState[xBase + yBase * 8] = this;

        pos *= 3f / 8f;
        pos += Vector3.one * 3f / 16f;
        pos.z = 0;
        transform.localPosition = pos;
        wantedPosition = transform.localPosition;
    }
    public virtual void UsePiece()
    {
        if (black == boardLogic.blackTurn)
            StartCoroutine(IsSelected());
        boardLogic.RemoveAllLitUpSquares();
    }

    private void Update()
    {
        elapsedDuration += Time.deltaTime * 6;
        if (transform.localPosition != wantedPosition)
            transform.localPosition = Vector3.LerpUnclamped(oldPosition,wantedPosition, moveCurve.Evaluate(elapsedDuration));
        transform.forward = Vector3.RotateTowards(transform.forward, transform.forward + wantedPosition, moveCurve.Evaluate(elapsedDuration),1);
        
    }

    public void UpdatePiecePos(Vector3 piecePos)
    {

        piecePos += Vector3.back / 4;
        if (piecePos != wantedPosition)
        {
            oldPosition = transform.localPosition;
            elapsedDuration = 0;
        }
        wantedPosition = piecePos;
    }
    protected virtual void Movement(int xMove, int yMove)
    {
        int x = xBase + xMove;
        int y = yBase + yMove;
        if (xMove == 0 && yMove == 0)
            return;

        while (boardLogic.CheckIfValidMove(x, y, this))
        {
            x += xMove;
            y += yMove;
        }

    }

    public virtual void UpdatePos(Vector3 pos)
    {
        boardLogic.boardState[xBase + yBase * 8] = null;
        xBase = (int)pos.x + 4;
        yBase = (int)pos.z + 4;
        if (boardLogic.boardState[xBase + yBase * 8] != null)
            if (this is Pawn || boardLogic.boardState[xBase + yBase * 8].yBase == yBase)
                Destroy(boardLogic.boardState[xBase + yBase * 8].gameObject);
        boardLogic.boardState[xBase + yBase * 8] = this;
        wantedPosition = boardLogic.transform.GetChild(xBase + yBase * 8).localPosition;
        oldPosition = transform.localPosition;
        elapsedDuration = 0;
        if (boardLogic.enPassentPos != 0)
            if (boardLogic.boardState[boardLogic.enPassentPos].yBase != (int)Mathf.Floor(boardLogic.enPassentPos / 8))
                boardLogic.boardState[boardLogic.enPassentPos] = null;
        boardLogic.enPassentPos = 0;
    }

    public virtual bool CanCheck(int xMove, int yMove, bool oneAway, bool blackPiece)
    {

        return false;
    }

    public IEnumerator IsSelected()
    {
        if (!isSelectedRightNow)
            yield break;
        elapsedDuration = 0f;
        wantedPosition = boardLogic.transform.GetChild(xBase + yBase * 8).localPosition;
        oldPosition = transform.localPosition;
        wantedPosition += Vector3.back / 4;
        yield return new WaitUntil(() => !isSelectedRightNow);
        elapsedDuration = 0f;
        oldPosition = transform.localPosition;
        wantedPosition = boardLogic.transform.GetChild(xBase + yBase * 8).localPosition;
    }




    
}
