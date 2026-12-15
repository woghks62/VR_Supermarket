using UnityEngine;
using UnityEngine.XR.Interaction.Toolkit;
using UnityEngine.XR.Interaction.Toolkit.Interactors;

public class SocketEventHandler : MonoBehaviour
{
    private XRSocketInteractor _xrSocketInteractor;
    private ProductShelf _productShelf;

    private void Awake()
    {
        _xrSocketInteractor = GetComponent<XRSocketInteractor>();
        _productShelf = GetComponentInParent<ProductShelf>();
    }

    private void OnEnable()
    {
        // 1. 소켓에 꽂힐 때 (등록)
        _xrSocketInteractor.selectEntered.AddListener(OnObjectInserted);
        // 2. 소켓에서 빠질 때 (해제)
        _xrSocketInteractor.selectExited.AddListener(OnObjectRemoved);
    }

    private void OnDisable()
    {
        _xrSocketInteractor.selectEntered.RemoveListener(OnObjectInserted);
        _xrSocketInteractor.selectExited.RemoveListener(OnObjectRemoved);
    }

    private void OnObjectInserted(SelectEnterEventArgs args)
    {
        if (args.interactableObject.transform.TryGetComponent<Product>(out var product))
        {
            if (product.ProductData.Category != _productShelf.ProductCategory)
            {
                Debug.Log("카테고리가 달라요");
                product.ChangeColor();
            }
            else
            {
                PlayManager.Instance.GameData.OrganizedProduct++;
                UIManager.Instance.PhoneText.SetText();
            }
        }
    }

    private void OnObjectRemoved(SelectExitEventArgs args)
    {
        if (args.interactableObject.transform.TryGetComponent<Product>(out var product))
        {
            product.ResetColor();
            
            if (product.ProductData.Category == _productShelf.ProductCategory)
            {
                PlayManager.Instance.GameData.OrganizedProduct--;
                UIManager.Instance.PhoneText.SetText();
            }
        }
    }
}
