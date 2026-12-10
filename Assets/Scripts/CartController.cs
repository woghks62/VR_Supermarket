using UnityEngine;
using UnityEngine.XR.Interaction.Toolkit.Interactables;

public class CartController : MonoBehaviour
{
    [SerializeField] private Transform _player;
    [SerializeField] private XRGrabInteractable _grabInteractable;

    private Transform _originalParent;

    private void Awake()
    {
        _originalParent = transform.parent;
    }

    public void Select()
    {
        if (_grabInteractable.interactorsSelecting.Count == 2)
        {
            transform.SetParent(_player, true);
        }
    }

    public void Deselect()
    {
        if (_grabInteractable.interactorsSelecting.Count < 2)
        {
            transform.SetParent(_originalParent, true);
        }
    }
}