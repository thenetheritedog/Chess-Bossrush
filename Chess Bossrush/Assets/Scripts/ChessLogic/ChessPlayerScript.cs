using System;
using System.Collections;
using System.IO;
using ChessEngine.Bot;
using ChessEngine.Core;
using UnityEngine;
using UnityEngine.Rendering;
using UnityEngine.Rendering.Universal;
using UnityEngine.UI;

public class ChessPlayerScript : MonoBehaviour, IDataPersistence
{
    [Header("Items")]
    [NonSerialized] public Item itemUsing;
    public Item timeStopItem;
    public Item bestMoveItem;

    [Header("LogicNeeded")]
    public EquinPieceLogic pieceUsing;
    public BoardLogic board;
    public Vector2 mousePos;
    [SerializeField] bool isPromotion = false;
    [SerializeField] LayerMask boardLayer;
    
    [Header("Cool effects :3")]
    [SerializeField] UniversalRendererData universalRenderData;
    public FullScreenPassRendererFeature feature;
    [SerializeField] Animation fromAnim;
    [SerializeField] Animation toAnim;

    [NonSerialized] public Move? bestMove;

    
    Vector3 mouseMoveCam;
    Position promotionSquare;
    [SerializeField]float timeElapsed = 0f;
    private void Start()
    {
        DataPersitenceManager.instance.SetUpNewScene();
        Application.targetFrameRate = 60;
        universalRenderData.TryGetRendererFeature(out feature);
        feature.passMaterial = null;
        timeStopItem.NeededVars("StopTimeThing",this);
        bestMoveItem.NeededVars("BestMoveIEnumerator", this);
        
    }

    public void SaveData(ref GameData data)
    {
        data.timeStopAmount = timeStopItem.amount;
        data.bestMoveAmount = bestMoveItem.amount;
    }
    
    public void LoadData(GameData data)
    {
        timeStopItem.amount = data.timeStopAmount;
        bestMoveItem.amount = data.bestMoveAmount;
    }
    private void Update()
    {
        transform.forward = new Vector3(Mathf.Sin(Time.time / 5f) / 250f, Mathf.Cos(Time.time / 1.67f + 1.987f) / 200f, 1f);
        transform.forward += mouseMoveCam;
        if (itemUsing == null)
            timeElapsed += Time.deltaTime;
        else
        {
            timeElapsed += itemUsing.activated ? Time.deltaTime : -Time.deltaTime;
            if (timeElapsed < itemUsing.length && timeElapsed > 0f)
            {
                if (feature != null)
                    feature.passMaterial.SetFloat("_TimeAmount", timeElapsed / itemUsing.length);
                //Time.timeScale = 1 - Mathf.Sin(timeElapsed / itemUsing.length * Mathf.PI) / 1.2f;
            }
        }
        
    }
    public void FindPiece()
    {
        EquinPieceLogic pieceOld = pieceUsing;
        isPromotion = false;
        if (Physics.Raycast(Camera.main.ScreenPointToRay(mousePos), out RaycastHit hit, 50f) && !board.blackTurn)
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

    public void SetUpItem(string enumerator)
    {
        universalRenderData.TryGetRendererFeature(out feature);
        feature.passMaterial = itemUsing.material;
        if (!itemUsing.activated)
            timeElapsed = -50;
        StartCoroutine(enumerator);
    }
    IEnumerator StopTimeThing()
    {
        yield return new WaitForSecondsRealtime(itemUsing.timeDelay);
        timeElapsed = itemUsing.activated ? itemUsing.length : 0f;
        itemUsing.activated = !itemUsing.activated;
        Timer.timerInstance.StopTimer();
        yield return new WaitForSeconds(itemUsing.length);
        feature.passMaterial.SetFloat("_TimeAmount", itemUsing.activated ? 1f: 0f);
        Time.timeScale = 1f;
        itemUsing.clickedDelay = false;
        if (!itemUsing.activated)
            itemUsing = null;
    }

    public async void SetBestMove(Engine engine)
    {
        ChessBot bot = new ChessBot(PieceColor.White, engine);
        Move result = await bot.ChooseBestAsync();
        Debug.Log($"BestMoveFound it is {result.From} to {result.To}");
        if (bestMove == null)
            bestMove = result;
    }
    IEnumerator BestMoveIEnumerator()
    {
        timeElapsed = itemUsing.activated ? itemUsing.length : 0f;
        itemUsing.activated = !itemUsing.activated;
        yield return new WaitForSecondsRealtime(itemUsing.length);
        feature.passMaterial.SetFloat("_TimeAmount", itemUsing.activated ? 1f : 0f);
        if (bestMove == null && itemUsing.activated)
            yield return new WaitUntil(() => bestMove!=null);
        Time.timeScale = 1f;
        itemUsing.clickedDelay = false;
        if (!itemUsing.activated)
        {
            itemUsing = null;

            fromAnim.Play("DisableLockOn");
            toAnim.Play("DisableLockOn");

        }
        else
        {
            fromAnim.Play("LockOn");
            toAnim.Play("LockOn");
            fromAnim.transform.position = board.transform.GetChild(bestMove.Value.From.ToIndex()).transform.position;
            fromAnim.transform.position = Vector3.Lerp(fromAnim.transform.position, transform.position, 0.5f);
            fromAnim.transform.forward = fromAnim.transform.position - transform.position;
            toAnim.transform.position = board.transform.GetChild(bestMove.Value.To.ToIndex()).transform.position;
            toAnim.transform.position = Vector3.Lerp(toAnim.transform.position, transform.position, 0.5f);
            toAnim.transform.forward = toAnim.transform.position - transform.position;
        }
    }
    
}

[System.Serializable]
public class Item
{
    public int amount;
    public string enumerator;
    public AudioClip audio;
    public Material material;
    public ChessPlayerScript playerScript;
    public float timeElapsed = 0f;
    public float timeDelay = 0f;
    public float length = 1f;
    public bool activated = false;
    public bool clickedDelay = false;
    public void NeededVars(string enumSet, ChessPlayerScript player)
    {
        enumerator = enumSet;
        playerScript = player;
    }

    public int CanUseItem()
    {
        if (clickedDelay || (playerScript.board.blackTurn && !activated))
            return amount;
        if (amount <= 0 && !activated)
            return 0;
        else if (!activated)
            amount--;
        clickedDelay = true;
        AudioClipTemp.PlayAudio(audio, playerScript.transform.position);
        if (playerScript.itemUsing != this && playerScript.itemUsing != null)
            playerScript.itemUsing.activated = false;
        playerScript.itemUsing = this;
        playerScript.SetUpItem(enumerator);
        return amount;
    }
}
