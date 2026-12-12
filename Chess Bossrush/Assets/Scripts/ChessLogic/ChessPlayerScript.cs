using UnityEngine;
using UnityEngine.UI;

public class ChessPlayerScript : MonoBehaviour
{
    

    [SerializeField] PieceLogic pieceUsing;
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
            if (hit.collider.GetComponent<PieceLogic>() != null)
            {
                PieceLogic hitPiece = hit.collider.GetComponent<PieceLogic>();
                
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
                        board.MovePiece(pieceUsing, hit.point);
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
                if (pieceUsing != null)
                    board.MovePiece(pieceUsing, hit.point);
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
