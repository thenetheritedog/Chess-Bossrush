using UnityEngine;
using System.Collections;
using ChessEngine.Core;



public class EquinPieceLogic : MonoBehaviour
{
    public bool black;
    [SerializeField] protected BoardLogic boardLogic;


    float elapsedDuration;

    Vector3 oldPosition;
    Vector3 wantedPosition;

    public Position boardPos;

    public bool isSelectedRightNow;


    AnimationCurve moveCurve;

    protected virtual void Start()
    {

        boardLogic = FindAnyObjectByType<BoardLogic>();
        moveCurve = boardLogic.moveCurve;

        Vector3 pos = transform.localPosition;
        pos.x = Mathf.Ceil(transform.localPosition.x * 8 / 3);
        pos.y = Mathf.Ceil(transform.localPosition.y * 8 / 3);

        int xBase = (int)pos.x;
        xBase += 4;
        int yBase = (int)pos.y;
        yBase += 4;
        gameObject.name = gameObject.name[0].ToString();
        if (GetComponent<Renderer>().material.color.b < 0.5f)
        {
            black = true;
            gameObject.name = gameObject.name.ToLower();
        }
        boardPos = new Position(xBase,yBase);
        boardLogic.equinBoardState[boardPos.ToIndex()] = this;

        pos *= 3f / 8f;
        pos -= Vector3.one * 3f / 16f;
        pos.z = 0;
        transform.localPosition = pos;
        wantedPosition = transform.localPosition;
    }
    public virtual void UsePiece()
    {
        if (black == boardLogic.blackTurn)
            StartCoroutine(IsSelected());
        boardLogic.RemoveAllLitUpSquares();
        boardLogic.LightUpPlayableSquares(this);
    }

    private void Update()
    {
        elapsedDuration += Time.deltaTime * 6;
        if (transform.localPosition != wantedPosition)
            transform.localPosition = Vector3.LerpUnclamped(oldPosition, wantedPosition, moveCurve.Evaluate(elapsedDuration));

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

    public void MovePieceToSquare(Vector3 position)
    {
        wantedPosition = position;


        Vector3 pos = transform.localPosition;
        pos.x = Mathf.Ceil(transform.localPosition.x * 8 / 3);
        pos.y = Mathf.Ceil(transform.localPosition.y * 8 / 3);

        int xBase = (int)pos.x;
        xBase += 4;
        int yBase = (int)pos.y;
        yBase += 4;
        boardPos = new Position(xBase,yBase);
    }

    
    public IEnumerator IsSelected()
    {
        if (!isSelectedRightNow)
            yield break;
        elapsedDuration = 0f;
        wantedPosition = boardLogic.transform.GetChild(boardPos.ToIndex()).localPosition;
        oldPosition = transform.localPosition;
        wantedPosition += Vector3.back / 4;
        yield return new WaitUntil(() => !isSelectedRightNow);
        elapsedDuration = 0f;
        oldPosition = transform.localPosition;
        wantedPosition = boardLogic.transform.GetChild(boardPos.ToIndex()).localPosition;
    }
}
