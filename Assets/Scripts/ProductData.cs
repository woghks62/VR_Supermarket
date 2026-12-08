using UnityEngine;

/// <summary>
/// 상품 한 종류의 정의 데이터. 새 상품 종류는 이 에셋을 추가해 등록한다.
/// </summary>
[CreateAssetMenu(fileName = "SO_ProductData", menuName = "Data/Product Data")]
public class ProductData : ScriptableObject
{
    [SerializeField] private string _id;
    [SerializeField] private string _displayName;
    [SerializeField] private ProductCategory _category;
    //[SerializeField] private GameObject _prefab;
    [SerializeField] private int _spawnAmount;

    // -------------------------------------- 공개 프로퍼티
    public string Id => _id;
    public string DisplayName => _displayName;
    public ProductCategory Category => _category;
    //public GameObject Prefab => _prefab;
    public int SpawnAmount => _spawnAmount;
    // -------------------------------------- 공개 프로퍼티
}
