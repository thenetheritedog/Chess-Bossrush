using UnityEngine;
using UnityEngine.ProBuilder.Shapes;

public class PieceLogic : MonoBehaviour
{
    public bool black;
    [SerializeField] protected BoardLogic boardLogic;

    public int xBase;
    public int yBase;

    protected virtual void Start()
    {

        boardLogic = FindAnyObjectByType<BoardLogic>();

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
    }
    public virtual void UsePiece()
    {
        boardLogic.RemoveAllLitUpSquares();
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
        transform.position = boardLogic.transform.GetChild(xBase + yBase * 8).position;
        if (boardLogic.enPassentPos != 0)
            if (boardLogic.boardState[boardLogic.enPassentPos].yBase != (int)Mathf.Floor(boardLogic.enPassentPos / 8))
                boardLogic.boardState[boardLogic.enPassentPos] = null;
        boardLogic.enPassentPos = 0;
    }

    public virtual bool CanCheck(int xMove, int yMove, bool oneAway, bool blackPiece)
    {

        return false;
    }
}
