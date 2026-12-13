using UnityEngine;
using UnityEngine.XR.Interaction.Toolkit.Interactables;

[RequireComponent(typeof(Rigidbody))]
public class CartController : MonoBehaviour
{
    [SerializeField] private Transform _player;
    [SerializeField] private XRGrabInteractable _grabInteractable;
    
    [SerializeField] private Vector3 _positionOffset;
    

    [Header("Movement")]
    [SerializeField, Min(0f)] private float _moveSpeed = 4f;
    [SerializeField, Min(0f)] private float _rotationSpeed = 120f;

    private Rigidbody _body;
    private Quaternion _rotationOffset;
    private bool _isMoving;

    private void Awake()
    {
        _body = GetComponent<Rigidbody>();
    }

    public void Select()
    {
        if (_grabInteractable.interactorsSelecting.Count != 2)
            return;

        _isMoving = true;
    }

    public void Deselect()
    {
        if (_grabInteractable.interactorsSelecting.Count < 2)
            _isMoving = false;
    }

    private void FixedUpdate()
    {
        if (!_isMoving)
            return;

        Vector3 targetPosition = _player.TransformPoint(_positionOffset);
        targetPosition.y = _body.position.y;

        Quaternion targetRotation = Quaternion.Euler(
            0f, _player.eulerAngles.y, 0f
        );
        
        _body.MovePosition(Vector3.MoveTowards(
            _body.position, targetPosition, _moveSpeed * Time.fixedDeltaTime));
        _body.MoveRotation(Quaternion.RotateTowards(
            _body.rotation, targetRotation, _rotationSpeed * Time.fixedDeltaTime));
    }
}
