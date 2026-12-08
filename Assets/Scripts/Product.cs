using UnityEngine;

public class Product : MonoBehaviour
{
    [SerializeField] private ProductData _productData;
    public ProductData ProductData => _productData;
}
