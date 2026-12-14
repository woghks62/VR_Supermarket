using UnityEngine;

public class SpawnArea : MonoBehaviour
{
    [SerializeField] private Vector3 _spawnAreaSize;

    public Vector3 RandomSpawnArea()
    {
        Vector3 randomPosition =
            new Vector3(
                Random.Range(-_spawnAreaSize.x, _spawnAreaSize.x),
                0f,
                Random.Range(-_spawnAreaSize.z, _spawnAreaSize.z)
            );
        
        return transform.TransformPoint(randomPosition);
    }
    
    private void OnDrawGizmos()
    {
        Gizmos.color = Color.green;
        Gizmos.matrix = transform.localToWorldMatrix;
        Gizmos.DrawWireCube(Vector3.zero, _spawnAreaSize*2);
    }
}
