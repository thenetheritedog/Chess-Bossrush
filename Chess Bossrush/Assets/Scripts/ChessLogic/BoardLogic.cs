
using System;
using System.Collections;

using System.Xml.Linq;
using TMPro;
using UnityEngine;
using UnityEngine.SceneManagement;
using UnityEngine.TextCore.Text;
using UnityEngine.UI;
using ChessEngine.Core;
using UnityEngine.Rendering;

public class BoardLogic : MonoBehaviour
{



    public EquinPieceLogic[] equinBoardState = new EquinPieceLogic[64]; 


    public bool blackTurn = false;

    [Header("PieceInstances")]
    [SerializeField] GameObject pawn;
    [SerializeField] GameObject bishop;
    [SerializeField] GameObject knight;
    [SerializeField] GameObject rook;
    [SerializeField] GameObject queen;
    [SerializeField] GameObject king;
    [SerializeField] Material white;
    [SerializeField] Material black;

    [Header("Neccesary")]
    [SerializeField] GameObject litSquareInst;
    [SerializeField] GameObject upgradeShow;
    [SerializeField] Canvas endGameScreen;
    [SerializeField] TextMeshProUGUI winText;
    [Header("Effects")]
    public AnimationCurve moveCurve;
    public AnimationCurve promoteRotation;
    public AnimationCurve promoteUpmove;
    [SerializeField] ParticleSystem destroyParticles;
    [SerializeField] ParticleSystem lightning;
    [SerializeField] ParticleSystem coolEffect1;
    [SerializeField] ParticleSystem coolEffect2;
    [SerializeField] ParticleSystem coolEffect3;
    [SerializeField] Volume volume;
    [SerializeField] AudioClip take;
    Engine chessEngine = Engine.CreateNewGame();

    string relayFEN;
    [SerializeField] EnemyBot enemyBot;

    Vector3 upgradeShowDefaultPlace;


    private void Start()
    {
        for (int i = 0; i < 64; i++)
        {
            Instantiate(litSquareInst, transform);
        }

        upgradeShowDefaultPlace = upgradeShow.transform.position;
        upgradeShow.transform.position = upgradeShowDefaultPlace + Vector3.left * 10;

        enemyBot.MakeMove(chessEngine);

    }

    private void Update()
    {
        if (Time.timeScale != 1f)
            volume.weight += Time.deltaTime * 60f;
        else
            volume.weight -= Time.deltaTime * 6;
        volume.weight = Mathf.Clamp01(volume.weight);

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

    public bool UpdateBoardPos(Position from, Position to, PieceType? promotion = null) 
    {
        Debug.Log("updating");
        var result = promotion is null? chessEngine.TryMove(from,to) : chessEngine.TryMove(from,to,promotion.Value);
        if (result)
        {
            if (result.Applied?.Type == MoveType.CastleKingSide || result.Applied?.Type == MoveType.CastleQueenSide)
            {
                bool castleKingSide = result.Applied?.Type == MoveType.CastleKingSide;
                int yLevel = blackTurn ? 8 : 1;
                int xLevel = castleKingSide ? 8 : 1;
                Position rookFrom = new Position(xLevel, yLevel);
                Position rookTo = new Position(castleKingSide ? 6 : 4, yLevel);
                equinBoardState[rookFrom.ToIndex()].MovePieceToSquare(transform.GetChild(rookTo.ToIndex()).transform.localPosition);
                equinBoardState[rookTo.ToIndex()] = equinBoardState[rookFrom.ToIndex()];
                equinBoardState[rookFrom.ToIndex()] = null;
            }

            if (result.Applied?.CaptureSquare is Position cap)
            {
                destroyParticles.transform.localPosition = transform.GetChild(to.ToIndex()).transform.localPosition;
                Destroy(equinBoardState[cap.ToIndex()].gameObject);
                AudioClipTemp.PlayAudio(take, Vector3.zero);
                destroyParticles.Emit(40);
                
                
            }
            Debug.Log(to.ToIndex());
            equinBoardState[from.ToIndex()].MovePieceToSquare(transform.GetChild(to.ToIndex()).transform.localPosition);
            equinBoardState[to.ToIndex()] = equinBoardState[from.ToIndex()];
            equinBoardState[from.ToIndex()] = null;
            if (promotion != null)
            {
                lightning.Play();
                coolEffect1.Play();
                coolEffect2.Play();
                coolEffect3.Play();
                StartCoroutine(OverTheTopEffects());
                destroyParticles.transform.position = transform.GetChild(to.ToIndex()).transform.position;
            }

            if (result.Applied.Value.Type == MoveType.EnPassant)
            {
                lightning.Play();
                coolEffect1.Play();
                coolEffect2.Play();
                coolEffect3.Play();
                StartCoroutine(OverTheTopEffects());
                destroyParticles.transform.position = transform.GetChild(to.ToIndex()).transform.position;
                equinBoardState[to.ToIndex()].isSelectedRightNow = false;
                StartCoroutine(equinBoardState[to.ToIndex()].DoThePromoteAnimation());
            }
            blackTurn = !blackTurn;
            Debug.Log("moveIsValid");
        }
        if (chessEngine.Status == GameStatus.Finished)
            EndGame();
        if (result.Reason == MoveError.MissingPromotion)
        {
            upgradeShow.transform.position = upgradeShowDefaultPlace;
            return true;
        }
        else
        {
            upgradeShow.transform.position = upgradeShowDefaultPlace - Vector3.right * 10;
            if (chessEngine.Status != GameStatus.Finished)
                enemyBot.MakeMove(chessEngine);
            return false;
        }
        
    }

    public void RemoveAllLitUpSquares()
    {
        for (int i = 0; i < transform.childCount; i++)
        {
            transform.GetChild(i).gameObject.GetComponent<Image>().color = Color.clear;
        }
    }

    

    

    public void EndGame()
    {
        if (chessEngine.Winner == PieceColor.Black)
        {
            endGameScreen.enabled = true;
            winText.text = "Black wins!";
        }
        else if (chessEngine.Winner == PieceColor.White)
        {
            endGameScreen.enabled = true;
            winText.text = "White wins!";
        }
        else
        {
            RematchGame();
        }
    }




    public static void RematchGame()
    {
        SceneManager.LoadScene(SceneManager.GetActiveScene().buildIndex);
    }


    public void FlipBoardToFEN()
    {
        relayFEN = chessEngine.Fen;
        Debug.Log(relayFEN);
        
    }

    public void LoadFEN()
    {
        if (relayFEN == null)
        {
            Debug.LogWarning("What the hell man there isn't anything here, what do you expect of me to do I just wanted to help");
            return;
        }
        chessEngine = Engine.CreateFromFen(relayFEN);
        blackTurn = chessEngine.CurrentColor == PieceColor.Black;
        for (int i = 1; i <= 8; i++)
        {
            for (int j = 1; j <= 8; j++) 
            {
                Position position = new Position(i,j);
                Piece piece = chessEngine.PieceAt(position);
                if (!piece.IsNone|| equinBoardState[position.ToIndex()] != null)
                {
                    if (piece.IsNone)
                    {
                        Destroy(equinBoardState[position.ToIndex()].gameObject);
                        equinBoardState[position.ToIndex()] = null;
                    }
                    else 
                    {
                        if (equinBoardState[position.ToIndex()] != null)
                            Destroy(equinBoardState[position.ToIndex()].gameObject);
                        string whatToPick = piece.FenIndicator;
                        bool isItBlack = whatToPick == whatToPick.ToLower();
                        whatToPick = whatToPick.ToLower();
                        GameObject instanceOfNewObj = LoadPiece(whatToPick);
                        
                        instanceOfNewObj.GetComponent<Renderer>().material = isItBlack ? black : white;
                        instanceOfNewObj.transform.parent = transform.parent;
                        instanceOfNewObj.transform.localPosition = transform.GetChild(position.ToIndex()).localPosition;
                        equinBoardState[position.ToIndex()] = instanceOfNewObj.GetComponent<EquinPieceLogic>();
                    }

                }
            }
        }
    }

    GameObject LoadPiece(string whatToPick)
    {
        switch (whatToPick)
        {
            case "p":
                return Instantiate(pawn);
            case "b":
                return Instantiate(bishop);
            case "n":
                return Instantiate(knight);
            case "r":
                return Instantiate(rook);
            case "q":
                return Instantiate(queen);
            case "k":
                return Instantiate(king);
            default:
                Debug.LogError("Error: Could not find the instance you were looking for (Maybe double check whether your names are correct?)");
                break;
        }
        return null;
    }
    public static IEnumerator OverTheTopEffects()
    {
        yield return new WaitForSecondsRealtime(1f);
        Time.timeScale = 0.1f;
        yield return new WaitForSecondsRealtime(0.15f);
        Time.timeScale = 1f;

    }
}