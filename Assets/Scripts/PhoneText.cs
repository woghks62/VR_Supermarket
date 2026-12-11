using System;
using System.Collections.Generic;
using TMPro;
using UnityEngine;

public class PhoneText : MonoBehaviour
{
    [SerializeField] private TextMeshProUGUI _productText;
    private Dictionary<string,int> _productCount = new Dictionary<string, int>();

    private void Start()
    {
        _productText.text = "No Product";
    }

    public void SetText()
    {
        _productText.text = $"{GameManager.Instance.GameData.OrganizedProduct} / {GameManager.Instance.GameData.TotalProducts}";
    }

    public void SelectCount(string productName)
    {
        Debug.Log("SelectCount");
        // 키가 존재하면 currentCount에 값을 담아오고, 없으면 기본값(0)이 들어갑니다.
        _productCount.TryGetValue(productName, out int currentCount);
        _productCount[productName] = currentCount + 1;
        UpdateText();
    }

    private void UpdateText()
    {
        Debug.Log("UpdateText");

        _productText.text = null;

        foreach (var count in _productCount)
        {
            _productText.text += count.Key + ": " + count.Value.ToString() + "\n";
        }
    }
}
