using UnityEngine;

public class PlayManager : MonoBehaviour
{
    public static PlayManager Instance;

    [SerializeField] private GameData _gameData;
    public GameData GameData => _gameData;
    
    [SerializeField] private GameObject _exitBox;
    
    private void Awake()
    {
        Instance = this;
        Init();
        _exitBox.SetActive(true);
    }

    private void Init()
    {
        _gameData.OrganizedProduct = 0;
        _gameData.OrganizedShelf = 0;
    }

    public void Clear()
    {
        _exitBox.SetActive(false);
    }
}
