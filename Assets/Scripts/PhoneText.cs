using System;
using System.Collections.Generic;
using TMPro;
using UnityEngine;

public class PhoneText : MonoBehaviour
{
    [SerializeField] private GameObject _gamePanel;
    [SerializeField] private GameObject _clearPanel;
    
    [SerializeField] private TextMeshProUGUI _shelfText;
    [SerializeField] private TextMeshProUGUI _productText;
    private Dictionary<string,int> _productCount = new Dictionary<string, int>();
    
    private void Start()
    {
        _clearPanel.SetActive(false);
        SetText();
    }

    public void SetText()
    {
        _productText.text = $"{PlayManager.Instance.GameData.OrganizedProduct} / {PlayManager.Instance.GameData.TotalProducts}";
        _shelfText.text = $"{PlayManager.Instance.GameData.OrganizedShelf} / {PlayManager.Instance.GameData.TotalShelfs}";
    }

    public void SelectShelf()
    {
        PlayManager.Instance.GameData.OrganizedShelf++;
        SetText();
        if (PlayManager.Instance.GameData.OrganizedShelf >= PlayManager.Instance.GameData.TotalShelfs)
        {
            Clear();
        }
    }

    private void Clear()
    {
        _gamePanel.SetActive(false);
        _clearPanel.SetActive(true);
        PlayManager.Instance.Clear();
    }
}
