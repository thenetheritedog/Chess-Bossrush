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
    Vector3 defaultRotation;

    public Position boardPos;

    public bool isSelectedRightNow;

    public PieceType pieceType;


    AnimationCurve moveCurve;

    void Start()
    {
        defaultRotation = transform.localEulerAngles;
        boardLogic = FindAnyObjectByType<BoardLogic>();
        if (transform.localPosition.z > -0.1f)
            moveCurve = boardLogic.moveCurve;
        else
            StartCoroutine(DoThePromoteAnimation());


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
        boardPos = new Position(xBase, yBase);
        boardLogic.equinBoardState[boardPos.ToIndex()] = this;

        pos *= 3f / 8f;
        pos -= Vector3.one * 3f / 16f;
        if (pos.z < -0.10f)
            pos.z = transform.localPosition.z;
        else
            pos.z = 0;

        transform.localPosition = pos;
        oldPosition = pos;
        pos.z = 0;
        wantedPosition = pos;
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
        elapsedDuration += Time.deltaTime * 600;
        if (moveCurve == boardLogic.promoteUpmove)
        {
            elapsedDuration -= Time.deltaTime * 5f;
            transform.localEulerAngles = Vector3.LerpUnclamped(defaultRotation, defaultRotation + Vector3.forward * 230, boardLogic.promoteRotation.Evaluate(elapsedDuration));
        }
        if (transform.localPosition != wantedPosition)
            transform.localPosition = Vector3.LerpUnclamped(oldPosition, wantedPosition, moveCurve.Evaluate(elapsedDuration));
        

    }

    public void UpdatePiecePos(Vector3 piecePos)
    {

        piecePos += Vector3.back / 4;
        Position checkIfPieceIsHere = new Position(Mathf.CeilToInt(piecePos.x * 8 / 3) + 4, Mathf.CeilToInt(piecePos.y * 8 / 3) + 4);
        if (boardLogic.equinBoardState[checkIfPieceIsHere.ToIndex()] != null && boardLogic.equinBoardState[checkIfPieceIsHere.ToIndex()] != this)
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
        oldPosition = transform.localPosition;
        elapsedDuration = 0;


        position.x = Mathf.Ceil(position.x * 8 / 3);
        position.y = Mathf.Ceil(position.y * 8 / 3);

        int xBase = (int)position.x;
        xBase += 4;
        int yBase = (int)position.y;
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

    public IEnumerator DoThePromoteAnimation()
    {
        Debug.Log("PromoteAnimationInbound");
        
        boardLogic = FindAnyObjectByType<BoardLogic>();
        elapsedDuration = 0f;
        moveCurve = boardLogic.promoteUpmove;
        yield return new WaitUntil(() => isSelectedRightNow);
        Debug.Log("ended :3");
        moveCurve = boardLogic.moveCurve;

    }
}
