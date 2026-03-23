using UnityEngine;

[CreateAssetMenu(fileName = "NewGameConfig", menuName = "Game Data/Game Config")]
public class GameConfig : ScriptableObject
{
    public int startingLives = 3;
    public float baseMoveSpeed = 5.5f;
    public int scoreToWin = 1000;
}