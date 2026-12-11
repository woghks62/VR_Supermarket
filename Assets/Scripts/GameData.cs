using UnityEngine;

[CreateAssetMenu(fileName = "GameData", menuName = "Data/GameData")]
public class GameData : ScriptableObject
{
    private const int TOTAL_PRODUCTS = 40;
    [SerializeField] private int _organizedProduct;
    
    
    public int TotalProducts => TOTAL_PRODUCTS;
    public int OrganizedProduct {get => _organizedProduct; set => _organizedProduct = value;}
    
}
