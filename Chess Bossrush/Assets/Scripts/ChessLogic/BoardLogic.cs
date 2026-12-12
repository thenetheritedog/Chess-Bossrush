
using System;
using System.Collections;

using System.Xml.Linq;
using TMPro;
using UnityEngine;
using UnityEngine.SceneManagement;
using UnityEngine.TextCore.Text;
using UnityEngine.UI;
using ChessEngine.Core;

public class BoardLogic : MonoBehaviour
{
    public int enPassentPos = 0;

    public PieceLogic[] boardState = new PieceLogic[64];
    public EquinPieceLogic[] equinBoardState = new EquinPieceLogic[64]; 

    public King whiteKing;
    public King blackKing;
    public bool blackTurn = false;

    public AnimationCurve moveCurve;

    [SerializeField] GameObject litSquareInst;
    [SerializeField] GameObject upgradeShow;
    [SerializeField] Canvas endGameScreen;
    [SerializeField] TextMeshProUGUI winText;
    [SerializeField] ParticleSystem destroyParticles;
    [SerializeField] AudioClip take;
    Engine chessEngine = Engine.CreateNewGame();

    
    bool checkForLegalMoves;

    int xUpgrade;
    int yUpgrade;
    int xKillPawn;
    int moveCount=0;
    int pawnlessAndNoTakingCount=0;

    Vector3 upgradeShowDefaultPlace;

    private void Start()
    {
        for (int i = 0; i < 64; i++)
        {
            Instantiate(litSquareInst, transform);
        }

        upgradeShowDefaultPlace = upgradeShow.transform.position;
        upgradeShow.transform.position = upgradeShowDefaultPlace + Vector3.left * 10;
        

    }
    public bool CheckIfValidMove(int xCord, int yCord, PieceLogic piece)
    {
        
        upgradeShow.transform.position = upgradeShowDefaultPlace + Vector3.left * 10;
        if (piece != whiteKing)
            whiteKing.ResetKingPos();
        if (piece != blackKing)
            blackKing.ResetKingPos();

        if (xCord > 7 || yCord > 7 || xCord < 0 || yCord < 0)
            return false;
        if (piece.black != blackTurn)
            return false;

        PieceLogic[] newPos = (PieceLogic[])boardState.Clone();
        newPos[piece.xBase + piece.yBase * 8] = null;
        newPos[xCord + yCord * 8] = piece;
        bool kingNotInDanger = true;
        if (piece.black)
        {
            if (blackKing.CheckKingDanger(newPos))
                kingNotInDanger = false; 
        }
        else if (whiteKing.CheckKingDanger(newPos))
            kingNotInDanger = false; 


        GameObject lightUp = transform.GetChild(xCord + yCord * 8).gameObject;
        if (boardState[xCord + yCord * 8] != null)
        {
            if (piece is Pawn || boardState[xCord + yCord * 8].yBase == yCord) 
            { 
                if (piece is Pawn && piece.xBase == xCord)
                    return false;

                if (boardState[xCord + yCord * 8].black != piece.black && kingNotInDanger)
                {        
                    checkForLegalMoves = false;
                    lightUp.GetComponent<Image>().color = Color.red;   
                }

                return false;
            }
        }

        if (piece is Pawn && piece.xBase != xCord)
            return false;

        if (kingNotInDanger)
        {
            lightUp.GetComponent<Image>().color = Color.white;
            checkForLegalMoves = false;
        }
        else if (piece is King)
            return false;

        return true;
        
        
    }

    public void LightUpPlayableSquares(EquinPieceLogic piece)
    {
        foreach (var square in chessEngine.LegalTargets(piece.boardPos))
        {
            int i = square.x;
            i += square.y * 8 - 9;
            transform.GetChild(i).gameObject.GetComponent<Image>().color = Color.white;
        }
    }

    public void UpdateBoardPos(Position from, Position to) 
    {
        Debug.Log("updating");
        if (chessEngine.TryMove(from,to,null,out var reason))
        {
            if (equinBoardState[to.ToIndex()] != null)
            {
                Destroy(equinBoardState[to.ToIndex()].gameObject);
                destroyParticles.transform.localPosition = transform.GetChild(to.ToIndex()).transform.localPosition;
                destroyParticles.Emit(40);
            }
            Debug.Log(to.ToIndex());
            equinBoardState[from.ToIndex()].MovePieceToSquare(transform.GetChild(to.ToIndex()).transform.localPosition);
            equinBoardState[to.ToIndex()] = equinBoardState[from.ToIndex()];
            equinBoardState[from.ToIndex()] = null;

            blackTurn = !blackTurn;
            Debug.Log("moveIsValid");
        }
        if (reason == "Pawn moved to end rank without declaring a promotion (did you mean to add a q?)")
        {
            upgradeShow.transform.position = upgradeShowDefaultPlace;
        }
    }

    public void RemoveAllLitUpSquares()
    {
        for (int i = 0; i < transform.childCount; i++)
        {
            transform.GetChild(i).gameObject.GetComponent<Image>().color = Color.clear;
        }
    }

    public void MovePiece(PieceLogic piece, Vector3 pos)
    {
        
        Vector3 localPos = pos - transform.position;
        localPos.x = Mathf.Floor(localPos.x * 8 / 3);
        localPos.z = Mathf.Floor(localPos.z * 8 / 3);
        if (localPos.x > 3 || localPos.z > 3 || localPos.x < -4 || localPos.z < -4)
            return;
        GameObject lightUp = transform.GetChild((int)localPos.x + 4 + ((int)localPos.z +4) * 8).gameObject;
        if (lightUp.GetComponent<Image>().color != Color.clear)
        {
            if (piece is Pawn && (localPos.z == 3 || localPos.z == -4))
            {
                yUpgrade = (int)localPos.z + 4;
                xUpgrade = (int)localPos.x + 4;
                xKillPawn = piece.xBase;
                upgradeShow.transform.position = upgradeShowDefaultPlace;
                return;
            }
            if (lightUp.GetComponent<Image>().color == Color.red)
            {
                destroyParticles.transform.position = lightUp.transform.position;
                destroyParticles.Emit(40);
                AudioClipTemp.PlayAudio(take, lightUp.transform.position);
            }
                
            piece.UpdatePos(localPos);
            if (blackTurn)
                moveCount++;
            if (piece is Pawn || boardState[(int)localPos.x + 4 + ((int)localPos.z + 4) * 8] != null)
                pawnlessAndNoTakingCount=0;
            else
                pawnlessAndNoTakingCount++;
            blackTurn = !blackTurn;
            RemoveAllLitUpSquares();
            MoveCheckAfterTurn();
        }
        else
        {
            RemoveAllLitUpSquares();
        }
    }

    void MoveCheckAfterTurn()
    {
        //FlipBoardToFEN();
        checkForLegalMoves = true;
        foreach (PieceLogic pieceLogic in boardState)
        {
            if (pieceLogic == null)
                continue;
            if (pieceLogic.black != blackTurn)
                continue;
            pieceLogic.UsePiece();
        }
        RemoveAllLitUpSquares();
        if (checkForLegalMoves == true)
            EndGame();

    }

    public void EndGame()
    {
        if (whiteKing.CheckKingDanger(boardState))
        {
            endGameScreen.enabled = true;
            winText.text = "Black wins!";
        }
        else if (blackKing.CheckKingDanger(boardState))
        {
            endGameScreen.enabled = true;
            winText.text = "White wins!";
        }
        else
        {
            endGameScreen.enabled = true;
            winText.text = "Stalemate";
        }
    }



    public void SetupNewPiece(PieceLogic prefab)
    {
        Material material;
        if (yUpgrade == 0)
        {
            material = boardState[xKillPawn + 8].GetComponent<Renderer>().material;
            Destroy(boardState[xKillPawn + 8].gameObject);
        }
        else 
        {
            material = boardState[xKillPawn + 48].GetComponent<Renderer>().material;
            Destroy(boardState[xKillPawn + 48].gameObject);
        }
        if (boardState[xUpgrade + yUpgrade * 8] != null)
            Destroy(boardState[xUpgrade + yUpgrade * 8].gameObject);
        PieceLogic pieceUpg = Instantiate(prefab);
        pieceUpg.transform.parent = transform.parent;
        pieceUpg.transform.position = transform.GetChild(xUpgrade + yUpgrade * 8).position;
        pieceUpg.GetComponent<Renderer>().material = material;
        upgradeShow.transform.position = upgradeShowDefaultPlace - Vector3.right * 10;
        blackTurn = !blackTurn;
        //enPassentFEN = " -";

    }
    public static void RematchGame()
    {
        SceneManager.LoadScene(SceneManager.GetActiveScene().buildIndex);
    }


    public void FlipBoardToFEN()
    {
        int xEmpty = 0;
        string relayFEN = string.Empty;
        for (int i = 7; i >= 0; i--)
        {
            for (int j = 0; j <= 7; j++)
            {
                if (boardState[j + i * 8] != null)
                {
                    if (boardState[j + i * 8].yBase == i)
                    {
                        if (xEmpty != 0)
                            relayFEN += xEmpty;
                        relayFEN += boardState[j + i * 8].gameObject.name;
                        xEmpty = 0;
                    }
                    else
                        xEmpty++;
                }
                else xEmpty++;
            }
            if (xEmpty != 0)
                relayFEN += xEmpty;
            relayFEN += "/";
            xEmpty = 0;
        }
        
        relayFEN += blackTurn ? " b " : " w ";
        if (!whiteKing.hasMoved)
        {
            if (boardState[7] is Rook rook)
                if (!rook.hasMoved)
                    relayFEN += "K";
            if (boardState[0] is Rook rook2)
                if (!rook2.hasMoved)
                    relayFEN += "Q";
        }
        if (!blackKing.hasMoved)
        {
            if (boardState[63] is Rook rook)
                if (!rook.hasMoved)
                    relayFEN += "k";
            if (boardState[56] is Rook rook2)
                if (!rook2.hasMoved)
                    relayFEN += "q";
        }
        string enPassentFEN = $" {Convert.ToChar(97+enPassentPos % 8)}{enPassentPos/8 + 1}";
        if (enPassentPos == 0)
            enPassentFEN = " -";
        relayFEN += enPassentFEN;
        relayFEN += $" {pawnlessAndNoTakingCount} {moveCount}";
        Debug.Log(relayFEN);
        if (ChessBot.UseTheBot(relayFEN))
            EndGame();
        
    }
    
}