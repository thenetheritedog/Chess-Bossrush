

using ChessEngine.Core;

[System.Serializable]
public class GameData
{
    public string savedFENGame;

    public GameData()
    {
        savedFENGame = Engine.CreateNewGame().Fen;
    }
}

