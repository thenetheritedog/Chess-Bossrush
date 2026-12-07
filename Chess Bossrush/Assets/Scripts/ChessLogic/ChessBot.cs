using UnityEngine;
using ChessEngine.Core;

class ChessBot : MonoBehaviour
{
    
    public static bool UseTheBot(string FEN)
    {
        var engine = Engine.CreateFromFen(FEN);
        if (engine.Status == GameStatus.Checkmate)
            return true;
        return false;
    }

}

