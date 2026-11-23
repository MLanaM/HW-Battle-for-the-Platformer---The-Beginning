using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.Pool;

public class CoinSpawner : MonoBehaviour
{
    private const float TimeBetweenCoins = 10f;

    [SerializeField] private Coin _coinPrefab;
    [SerializeField] private Transform[] _spawnPositions;

    private Queue<int> _availablePositionIndices;
    private ObjectPool<Coin> _pool;

    private Coroutine _coroutine;
    private WaitForSeconds _timeToCreateNewCoin = new(TimeBetweenCoins);
    private int MaxPoolSize;

    private void Awake()
    {
        FillSpawnPositions();

        MaxPoolSize = _spawnPositions.Length;

        _pool = new ObjectPool<Coin>(
            createFunc: CreateNewCoin,
            actionOnGet: ActivateCoin,
            actionOnRelease: coin => coin.gameObject.SetActive(false),
            actionOnDestroy: DestroyCoin,
            collectionCheck: true,
            defaultCapacity: MaxPoolSize,
            maxSize: MaxPoolSize);

        AddStartCoins();
    }

    private void OnEnable()
    {
        _coroutine = StartCoroutine(CreateCoinRoutine());
    }

    private void OnDisable()
    {
        if (_coroutine == null)
            return;

        StopCoroutine(_coroutine);
        _coroutine = null;
    }

    private void FillSpawnPositions()
    {
        _availablePositionIndices = new Queue<int>();

        for (int i = 0; i < _spawnPositions.Length; i++)
            _availablePositionIndices.Enqueue(i);
    }

    private void AddStartCoins()
    {
        int coinsToCreateCount = _availablePositionIndices.Count;

        for (int i = 0; i < coinsToCreateCount; i++)
            _pool.Get();
    }

    private IEnumerator CreateCoinRoutine()
    {
        while (enabled)
        {
            yield return new WaitUntil(() => _availablePositionIndices.Count > 0);
            yield return _timeToCreateNewCoin;

            _pool.Get();
        }
    }

    private Coin CreateNewCoin()
    {
        Coin newCoin = Instantiate(_coinPrefab);
        newCoin.Collected += TurnOffCoin;

        return newCoin;
    }

    private void ActivateCoin(Coin coin)
    {
        int positionIndex = _availablePositionIndices.Dequeue();

        coin.transform.position = _spawnPositions[positionIndex].position;
        coin.SetSpawnPositionIndex(positionIndex);
        coin.gameObject.SetActive(true);
    }

    private void TurnOffCoin(Coin coin)
    {
        _pool.Release(coin);
        _availablePositionIndices.Enqueue(coin.SpawnPositionIndex);
    }

    private void DestroyCoin(Coin coin)
    {
        coin.Collected -= TurnOffCoin;
        Destroy(coin.gameObject);
    }
}
