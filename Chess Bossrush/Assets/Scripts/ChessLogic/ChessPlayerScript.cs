using ChessEngine.Core;
using UnityEngine;
using UnityEngine.UI;

public class ChessPlayerScript : MonoBehaviour
{
    

    [SerializeField] EquinPieceLogic pieceUsing;
    [SerializeField] BoardLogic board;
    public Vector2 mousePos;

    [SerializeField] LayerMask boardLayer;
    private void Start()
    {
        Application.targetFrameRate = 60;
    }
    public void FindPiece()
    {
        

        if (Physics.Raycast(Camera.main.ScreenPointToRay(mousePos), out RaycastHit hit, 15f))
        {
            if (pieceUsing != null)
                pieceUsing.isSelectedRightNow = false;
            if (hit.collider.GetComponent<EquinPieceLogic>() != null)
            {
                EquinPieceLogic hitPiece = hit.collider.GetComponent<EquinPieceLogic>();
                
                if (pieceUsing != hitPiece && hitPiece.black == board.blackTurn)
                {
                    pieceUsing = hitPiece;
                    pieceUsing.isSelectedRightNow = true;
                    pieceUsing.UsePiece();
                }
                else if (pieceUsing != null)
                {
                    if (hitPiece.black != pieceUsing.black)
                    {
                        //board.MovePiece(pieceUsing, hit.point);
                        board.UpdateBoardPos(pieceUsing.boardPos, hitPiece.boardPos);
                        pieceUsing = null;
                        board.RemoveAllLitUpSquares();
                    }
                    else
                    {
                        pieceUsing = null;
                        board.RemoveAllLitUpSquares();
                    }
                }
                else 
                { 
                    pieceUsing = null; 
                    board.RemoveAllLitUpSquares();
                }

            }
            else if (hit.collider.GetComponent<SelectUpgrade>() != null)
            {
                hit.collider.GetComponent<SelectUpgrade>().ClickOnUpgrade();
            }
            else
            {
                int xHit = Mathf.CeilToInt((hit.point.x-board.transform.position.x) * 8/3) + 4;
                int yHIt = Mathf.CeilToInt((hit.point.z - board.transform.position.z) * 8 / 3) + 4;
                Debug.Log($"{xHit},{yHIt}");
                if (pieceUsing != null)
                    board.UpdateBoardPos(pieceUsing.boardPos, new Position(xHit,yHIt));
                pieceUsing = null;
                board.RemoveAllLitUpSquares();
            }
        }
    }

    public void MovePiece(Vector2 mousePos)
    {
        if (pieceUsing != null)
        {
            if (Physics.Raycast(Camera.main.ScreenPointToRay(mousePos), out RaycastHit hit, 15f, boardLayer))
            {
                if (hit.collider.gameObject.GetComponent<Image>() != null)
                    pieceUsing.UpdatePiecePos(hit.collider.transform.localPosition);

            }
        }
    }
}
