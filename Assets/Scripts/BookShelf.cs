using UnityEngine;
using UnityEngine.XR.Interaction.Toolkit.Interactors;

public class BookShelf : MonoBehaviour
{
    [SerializeField] private XRSocketInteractor[] _sockets;
    [SerializeField] private int _socketIndex;

    private void Start()
    {
        _sockets[_socketIndex].socketActive = true;
    }

    public void Select()
    {
        _sockets[_socketIndex].showInteractableHoverMeshes = false;
        _socketIndex++;
        if (_socketIndex >= _sockets.Length)
        {
            return;
        }
        _sockets[_socketIndex].socketActive = true;
    }
    
    
    
}
