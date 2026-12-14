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
    
    private void Start()
    {
        _sockets[_socketIndex].socketActive = true;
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

        /*
        foreach (var socket in _sockets)
        {
            if (socket.hasSelection)
            {
                var interactable = socket.interactablesSelected[0];
                CheckProduct(interactable);
            }
        }
        */
        
        // GameManager.Instance.GameData.OrganizedProduct += 1;
        // UIManager.Instance.PhoneText.SetText();
    }
    
    public void Deselect()
    {
        Debug.Log("Deselect");
        // GameManager.Instance.GameData.OrganizedProduct -= 1;
        // UIManager.Instance.PhoneText.SetText();
    }

    /*public void CheckProduct(IXRSelectInteractable interactable)
    {
        Debug.Log("CheckProduct");

        if (interactable.transform.TryGetComponent<Product>(out var product))
        {
            if (product.ProductData.Category != _productCategory)
            {
                Debug.Log("카테고리가 달라요");
                product.ChangeColor();
            }
        } 
        
        Debug.Log(interactable.transform.gameObject.name);
    }*/
    
    
}
