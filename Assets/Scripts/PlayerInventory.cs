using System.Collections.Generic;
using UnityEngine;

public class PlayerInventory : MonoBehaviour
{
    public static PlayerInventory Instance;
    
    [SerializeField] private int _maxInventory = 6;
    [SerializeField] private int _currentInventory;
    
    private Dictionary<string, int> _productCount = new Dictionary<string, int>();

    private void Awake()
    {
        Instance = this;
    }
    
    public bool TryAddProduct(string productName)
    {
        if (_currentInventory >= _maxInventory)
        {
            return false;
        }
        
        _productCount.TryGetValue(productName, out int currentCount);
        _productCount[productName] = currentCount + 1;
        _currentInventory++;
        return true;
    }
}
