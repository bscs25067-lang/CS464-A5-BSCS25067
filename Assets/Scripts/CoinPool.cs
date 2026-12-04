using System.Collections.Generic;
using UnityEngine;

public class CoinPool : MonoBehaviour
{
    [SerializeField] private Coin coinPrefab;
    [SerializeField] private int prewarmCount = 12;

    private readonly Stack<Coin> _free = new Stack<Coin>(16);
    private bool _prewarmed;

    public int ActiveCount { get; private set; }
    public int PrewarmCount => prewarmCount;

    public void Configure(Coin prefab, int count)
    {
        if (prefab != null) coinPrefab = prefab;
        if (count > prewarmCount) prewarmCount = count;
        Prewarm();
    }

    private void Start()
    {
        Prewarm();
    }

    public void Prewarm()
    {
        if (_prewarmed || coinPrefab == null) return;
        _prewarmed = true;

        for (int i = 0; i < prewarmCount; i++)
        {
            Coin item = Make();
            item.gameObject.SetActive(false);
            _free.Push(item);
        }
    }

    public Coin Rent(Vector3 position, Quaternion rotation)
    {
        if (!_prewarmed) Prewarm();

        Coin item = _free.Count > 0 ? _free.Pop() : Make();
        Transform t = item.transform;
        t.SetPositionAndRotation(position, rotation);

        ActiveCount++;
        item.gameObject.SetActive(true);
        return item;
    }

    public void Return(Coin item)
    {
        if (item == null || !item.gameObject.activeSelf) return;

        item.gameObject.SetActive(false);
        ActiveCount = Mathf.Max(0, ActiveCount - 1);
        _free.Push(item);
    }

    private Coin Make()
    {
        Coin item = Instantiate(coinPrefab, transform);
        item.BindPool(this);
        return item;
    }
}
