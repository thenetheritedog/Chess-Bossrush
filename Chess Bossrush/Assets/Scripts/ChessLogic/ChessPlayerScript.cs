using ChessEngine.Core;
using ChessEngine.Core.Pieces;
using UnityEngine;
using UnityEngine.UI;

public class ChessPlayerScript : MonoBehaviour
{
    

    [SerializeField] EquinPieceLogic pieceUsing;
    [SerializeField] BoardLogic board;
    public Vector2 mousePos;
    [SerializeField] bool isPromotion = false;
    Position promotionSquare;

    [SerializeField] LayerMask boardLayer;
    private void Start()
    {
        Application.targetFrameRate = 60;
    }
    public void FindPiece()
    {
        EquinPieceLogic pieceOld = pieceUsing;
        isPromotion = false;
        if (Physics.Raycast(Camera.main.ScreenPointToRay(mousePos), out RaycastHit hit, 15f))
        {
            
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
                        isPromotion = board.UpdateBoardPos(pieceUsing.boardPos, hitPiece.boardPos);
                        if (!isPromotion)
                            pieceUsing = null;
                        else
                        {
                            pieceUsing.isSelectedRightNow = true;
                            promotionSquare = hitPiece.boardPos;
                        }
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
                PieceType pieceType = hit.collider.GetComponent<SelectUpgrade>().ClickOnUpgrade(pieceUsing.transform.position, pieceUsing.GetComponent<Renderer>().material);
                board.UpdateBoardPos(pieceUsing.boardPos,promotionSquare,pieceType);
                Destroy(pieceUsing.gameObject);
                pieceUsing = null;
            }
            else
            {
                int xHit = Mathf.CeilToInt((hit.point.x-board.transform.position.x) * 8/3) + 4;
                int yHIt = Mathf.CeilToInt((hit.point.z - board.transform.position.z) * 8 / 3) + 4;
                Debug.Log($"{xHit},{yHIt}");
                if (pieceUsing != null)
                    isPromotion = board.UpdateBoardPos(pieceUsing.boardPos, new Position(xHit, yHIt));
                if (!isPromotion)
                    pieceUsing = null;
                else
                {
                    pieceUsing.isSelectedRightNow = true;
                    promotionSquare = new Position(xHit, yHIt);
                }
                board.RemoveAllLitUpSquares();
            }
            if (pieceOld != null && !isPromotion)
                pieceOld.isSelectedRightNow = false;
        }
    }

    public void MovePiece(Vector2 mousePos)
    {
        if (pieceUsing != null && !isPromotion)
        {
            if (Physics.Raycast(Camera.main.ScreenPointToRay(mousePos), out RaycastHit hit, 15f, boardLayer))
            {
                if (hit.collider.gameObject.GetComponent<Image>() != null)
                    pieceUsing.UpdatePiecePos(hit.collider.transform.localPosition);

            }
        }
    }
}
