using UnityEngine;

public class Spawner : MonoBehaviour
{
    [SerializeField] private Transform player;
    [SerializeField] private float playerRadius;

    [SerializeField] private GameObject coinPrefab;
    [SerializeField] private CoinPool coinPool;
    [SerializeField] private int prewarmCount = 12;

    [SerializeField] private int maxCoins;
    [SerializeField] private int areaX;
    [SerializeField] private int areaY;
    [SerializeField] private float interval;

    [Header("Elevation Settings")]
    [Tooltip("Which layers count as a platform/floor?")]
    [SerializeField] private LayerMask groundLayer = ~0;
    [Tooltip("How high above the platform should the coin hover?")]
    [SerializeField] private float coinHeightOffset = 0.5f;

    private float _duration;
    private int _totalSpawnedCoins;
    private float _playerRadiusSqr;

    private void Awake()
    {
        _playerRadiusSqr = playerRadius * playerRadius;

        if (coinPool == null)
        {
            coinPool = GetComponent<CoinPool>();
            if (coinPool == null)
            {
                coinPool = gameObject.AddComponent<CoinPool>();
            }
        }
    }

    private void Start()
    {
        _duration = 0f;
        _totalSpawnedCoins = 0;

        if (coinPrefab != null && coinPrefab.TryGetComponent(out Coin prefabCoin))
        {
            int targetPrewarm = Mathf.Max(prewarmCount, maxCoins);
            coinPool.Configure(prefabCoin, targetPrewarm);
        }
    }

    private void Update()
    {
        if (coinPool == null || coinPool.ActiveCount >= maxCoins) return;

        _duration += Time.deltaTime;

        if (_duration >= interval)
        {
            PeriodicCoinsSpawn();
            _duration = 0f;
        }
    }

    private void PeriodicCoinsSpawn()
    {
        Spawn();
        _totalSpawnedCoins++;
    }

    private void Spawn()
    {
        Vector3 spawnPos = Vector3.zero;
        int attempts = 0;
        bool foundValidPosition = false;

        while (attempts < 50)
        {
            attempts++;

            float x = Random.Range((float)-areaX, (float)areaX);
            float z = Random.Range((float)-areaY, (float)areaY);
            Vector3 randomTopPos = transform.position + new Vector3(x, 100f, z);

            if (Physics.Raycast(randomTopPos, Vector3.down, out RaycastHit hit, 200f, groundLayer))
            {
                spawnPos = hit.point + new Vector3(0f, coinHeightOffset, 0f);

                if (player == null || (spawnPos - player.position).sqrMagnitude >= _playerRadiusSqr)
                {
                    foundValidPosition = true;
                    break;
                }
            }
        }

        if (foundValidPosition)
        {
            Coin coin = coinPool.Rent(spawnPos, Quaternion.identity);
            if (coin != null)
            {
                coin.SetBobPhase(_totalSpawnedCoins * 1.1f);
            }
        }
    }

    private void OnDrawGizmosSelected()
    {
        Gizmos.color = new Color(0f, 1f, 0f, 0.4f);
        Vector3 center = transform.position;
        Vector3 size = new Vector3(areaX * 2f, 50f, areaY * 2f);
        Gizmos.DrawWireCube(center, size);

        if (player != null)
        {
            Gizmos.color = new Color(1f, 0f, 0f, 0.3f);
            Gizmos.DrawWireSphere(player.position, playerRadius);
        }
    }
}
