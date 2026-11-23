using UnityEngine;

public class DrugSpawner : MonoBehaviour
{
    [SerializeField] private Drug _drugPrefab;
    [SerializeField] private Transform[] _spawnPositions;

    public void Awake()
    {
        for (int i = 0; i < _spawnPositions.Length; i++)
        {
            Drug newDrug = Instantiate(_drugPrefab);
            newDrug.transform.position = _spawnPositions[i].position;
        }
    }
}
