using UnityEngine;

public class Product : MonoBehaviour
{
    [SerializeField] private ProductData _productData;
    public ProductData ProductData => _productData;
    
    [SerializeField] private Outline _outline;
    
    public Color _multiplyColor = Color.red; // 곱할 색상
    private Renderer _renderer;
    private MaterialPropertyBlock _propBlock;
    private Color baseColor;

    private void Awake()
    {
        _outline = GetComponentInChildren<Outline>();
        _renderer = GetComponentInChildren<Renderer>();
        _propBlock = new MaterialPropertyBlock();
        InitColor();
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

    private void InitColor()
    {
        // 1. 공유 매테리얼(sharedMaterial)의 원본 색상 가져오기
        // (Built-in 파이프라인이라면 "_BaseColor" 대신 "_Color" 사용)
        baseColor = _renderer.sharedMaterial.GetColor("_BaseColor");
    }

    public void ChangeColor()
    {
        Debug.Log("색 변경");
        // 2. 기존 색상에 원하는 색 곱하기
        Color finalColor = baseColor * _multiplyColor;

        // 3. PropertyBlock에 변경할 색상 담기
        _renderer.GetPropertyBlock(_propBlock);
        _propBlock.SetColor("_BaseColor", finalColor);

        // 4. 이 오브젝트의 렌더러에만 적용 (다른 오브젝트는 그대로 유지)
        _renderer.SetPropertyBlock(_propBlock);
    }

    public void ResetColor()
    {
        Debug.Log("색 초기화");
        _renderer.SetPropertyBlock(null);
    }
    
}
