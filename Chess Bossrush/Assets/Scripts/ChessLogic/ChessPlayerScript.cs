using ChessEngine.Core;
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

    Vector3 mouseMoveCam;
    private void Start()
    {
        Debug.Log(typeof(ChessEngine.Core.Engine).Assembly.GetName().Version);
        Application.targetFrameRate = 60;
    }

    private void Update()
    {
        transform.forward = new Vector3(Mathf.Sin(Time.time/5f) / 250f, Mathf.Cos(Time.time / 1.23f + 1.2151f)/200f,1f);
        transform.forward += mouseMoveCam;
    }
    public void FindPiece()
    {
        EquinPieceLogic pieceOld = pieceUsing;
        isPromotion = false;
        if (Physics.Raycast(Camera.main.ScreenPointToRay(mousePos), out RaycastHit hit, 15f) && !board.blackTurn)
        {
            
            if (hit.collider.GetComponent<EquinPieceLogic>() != null)
            {
                EquinPieceLogic hitPiece = hit.collider.GetComponent<EquinPieceLogic>();
                
                if (pieceUsing != hitPiece && !hitPiece.black)
                {
                    pieceUsing = hitPiece;
                    pieceUsing.isSelectedRightNow = true;
                    pieceUsing.UsePiece();
                }
                else if (pieceUsing != null)
                {
                    if (hitPiece.black)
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
        float xDir = mousePos.x / Screen.width - .5f;
        float yDir = mousePos.y / Screen.height - .5f;
            
        Vector3 moveCameraThing = new Vector2(xDir, yDir) * 2f;
        mouseMoveCam = Vector3.Lerp(moveCameraThing,moveCameraThing.normalized, moveCameraThing.magnitude)/50f;
        
    }
}
