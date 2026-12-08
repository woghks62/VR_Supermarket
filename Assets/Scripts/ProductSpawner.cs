using UnityEngine;

public class ProductSpawner : MonoBehaviour
{
    [SerializeField] private Product[] _product;
    [SerializeField] private SpawnArea[] _spawnAreas;

    private void Start()
    {
        Spawn();
    }

    private void Spawn()
    {
        foreach (SpawnArea spawnArea in _spawnAreas)
        {
            foreach (Product product in _product)
            {
                for (int i = 0; i < product.ProductData.SpawnAmount; i++)
                {
                    Vector3 spawnAreaPosition = spawnArea.RandomSpawnArea();
                    Product a = Instantiate(product, spawnAreaPosition, Quaternion.identity);    
                    a.transform.SetParent(spawnArea.transform);
                }
            }
            
        }
    }
}
