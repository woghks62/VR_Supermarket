using UnityEngine;

[CreateAssetMenu(fileName = "GameData", menuName = "Data/GameData")]
public class GameData : ScriptableObject
{
    private const int TOTAL_SHELFS = 1;
    private const int TOTAL_PRODUCTS = 260;
    [SerializeField] private int _organizedShelf;
    [SerializeField] private int _organizedProduct;

    public int TotalShelfs => TOTAL_SHELFS;
    public int TotalProducts => TOTAL_PRODUCTS;
    public int OrganizedShelf {get => _organizedShelf; set => _organizedShelf = value;}
    public int OrganizedProduct {get => _organizedProduct; set => _organizedProduct = value;}
    
}
