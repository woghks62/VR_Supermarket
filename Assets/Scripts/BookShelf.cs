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

    // public void Select()
    // {   
    //     _sockets[_socketIndex].showInteractableHoverMeshes = false;
    //     _socketIndex++;
    //     if (_socketIndex >= _sockets.Length)
    //     {
    //         return;
    //     }
    //     _sockets[_socketIndex].socketActive = true;
    // }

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
    
    
    
}
