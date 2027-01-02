

using ChessEngine.Core;

[System.Serializable]
public class GameData
{
    public string savedFENGame;
    public int currentFight;

    public float healthPlayer;
    public float poisePlayer;

    public float healthBoss;
    public float poiseBoss;

    public int timeStopAmount;
    public int bestMoveAmount;

    public GameData()
    {
        savedFENGame = "rnbqkbnr/pppppppp/8/8/8/8/PPPPPPPP/RNBQKBNR w KQkq - 0 1";

        currentFight = 2;

        healthPlayer = 1f;
        poisePlayer = 0f;

        healthBoss = 1f;
        poiseBoss = 0f;

        timeStopAmount = 4;
        bestMoveAmount = 2;
    }
}

