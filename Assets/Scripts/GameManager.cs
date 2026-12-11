using UnityEngine;

public class GameManager : MonoBehaviour
{
    public static GameManager Instance;

    [SerializeField] private GameData _gameData;
    public GameData GameData => _gameData;
    
    private void Awake()
    {
        Instance = this;
    }
}
