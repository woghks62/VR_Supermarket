using UnityEngine;

public class UIManager : MonoBehaviour
{
    public static UIManager Instance;
    
    [SerializeField] private PhoneText _phoneText;
    public PhoneText PhoneText => _phoneText;

    private void Awake()
    {
        Instance = this;
    }
    
}
