using UnityEngine;
using UnityEngine.PlayerLoop;
using UnityEngine.XR.Interaction.Toolkit.Interactables;
using UnityEngine.XR.Interaction.Toolkit.Interactors;

public class ProductShelf : MonoBehaviour
{
    [SerializeField] private XRSocketInteractor[] _sockets;
    [SerializeField] private int _socketIndex;

    [SerializeField] private ProductCategory _productCategory;
    public ProductCategory ProductCategory => _productCategory;

    [SerializeField] private int _clearCount;
    //[SerializeField] private int _currentCount;
    [SerializeField] private int _currentClearCount;

    [SerializeField] private string _id = "";
    
    private void Start()
    {
        _sockets[_socketIndex].socketActive = true;
        _clearCount = _sockets.Length;
    }

    public void UpdateSockets()
    {
        bool foundEmptySocket = false;

        foreach (var socket in _sockets)
        {
            if (socket.hasSelection)
            {
                socket.showInteractableHoverMeshes = false;
                socket.socketActive = true;
                continue;
            }
            else
            {
                socket.showInteractableHoverMeshes = true;
            }
            
            if (!foundEmptySocket)
            {
                socket.socketActive = true;
                foundEmptySocket = true;
            }
            else
            {
                socket.socketActive = false;
            }
        }
    }

    public void Select()
    {
        Debug.Log("Select");
        Test();
    }

    private void Test()
    {
        Debug.Log("Test");
        if (_id == "")
        {
            Debug.Log("id 없음");
            // id가 null이고 0번째 인덱스에 오브젝트가 있을때
            if (_sockets[0].hasSelection)
            {
                if (_sockets[0].interactablesSelected[0].transform.TryGetComponent<Product>(out var product))
                {
                    _id = product.ProductData.Id;
                    Debug.Log($"id={_id}");    
                }
            }    
        }

        foreach (var socket in _sockets)
        {
            if (socket.hasSelection)
            {
                if (socket.interactablesSelected[0].transform.TryGetComponent<Product>(out var product))
                {
                    if (_id == product.ProductData.Id)
                    {
                        _currentClearCount++;
                        Debug.Log($"count={_currentClearCount}");
                        

                        if (_currentClearCount == _clearCount)
                        {
                            Clear();
                        }
                    }
                }
            }
        }

        _currentClearCount = 0;
    }
    
    
    public void Deselect()
    {
        if (!_sockets[0].hasSelection)
        {
            _id = "";
        }
        
        
        Debug.Log("Deselect");

    }

    private void Clear()
    {
        // 클리어 이펙트 추가
        UIManager.Instance.PhoneText.SelectShelf();
        Debug.Log("Select Clear");
    }
    
    
    
}
