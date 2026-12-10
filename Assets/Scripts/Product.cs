using UnityEngine;

public class Product : MonoBehaviour
{
    [SerializeField] private ProductData _productData;
    public ProductData ProductData => _productData;
    
    [SerializeField] private Outline _outline;

    private void Awake()
    {
        _outline = GetComponent<Outline>();
    }

    private void Start()
    {
        OffOutline();
    }
    
    public void OnOutline()
    {
        _outline.enabled = true;
    }

    public void OffOutline()
    {
        _outline.enabled = false;
    }

    public void Select()
    {
        UIManager.Instance.PhoneText.SelectCount(_productData.DisplayName);
        gameObject.SetActive(false);
    }
}
