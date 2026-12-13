using ChessEngine.Core.Pieces;
using UnityEngine;

public class SelectUpgrade : MonoBehaviour
{
    [SerializeField] EquinPieceLogic prefab;
    BoardLogic board;


    private void Start()
    {
        board = FindAnyObjectByType<BoardLogic>();
    }

    public PieceType ClickOnUpgrade(Vector3 newPos, Material material)
    {
        //board.SetupNewPiece(prefab);
        GameObject instance = Instantiate(prefab).gameObject;
        instance.transform.position = newPos;
        instance.transform.parent = board.transform.parent;
        instance.GetComponent<Renderer>().material = material;
        StartCoroutine(instance.GetComponent<EquinPieceLogic>().DoThePromoteAnimation());

        return prefab.pieceType;
    }
}
