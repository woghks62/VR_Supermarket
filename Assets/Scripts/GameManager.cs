using UnityEngine;

public class GameManager : MonoBehaviour
{
    public static GameManager Instance;

    [SerializeField] private GameData _gameData;
    public GameData GameData => _gameData;
    
    private void Awake()
    {
        Instance = this;
        Init();
    }

    private void Init()
    {
        _gameData.OrganizedProduct = 0;
    }
    
    public void AddProduct()
    {
        _gameData.OrganizedProduct += 1;
        if (_gameData.OrganizedProduct >= _gameData.TotalProducts)
        {
            //Debug.Log("clear");
        }
    }

    public void RemoveProduct()
    {
        _gameData.OrganizedProduct -= 1;
    }
}
