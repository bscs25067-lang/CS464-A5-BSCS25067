using System.Text;
using TMPro;
using Unity.Profiling;
using UnityEngine;

[DisallowMultipleComponent]
public class FrameStats : MonoBehaviour
{
    private const float RefreshInterval = 0.25f; // 4 labels a second
    private const int WarmupFrames = 30;

    [SerializeField] private TMP_Text label;

    private ProfilerRecorder _batches;
    private ProfilerRecorder _gcAlloc;

    private readonly StringBuilder _sb = new StringBuilder(128);

    private float _refreshTimer;
    private int _frameCount;
    private int _measuredFrames;
    private double _totalMs;
    private float _worstMs;
    private long _windowPeakGc;
    private bool _skipNextGcSample;
    private int _ignoreFrames;

    private void Awake()
    {
        if (label == null)
        {
            label = GetComponentInChildren<TMP_Text>();
        }
    }

    private void OnApplicationFocus(bool hasFocus)
    {
        if (hasFocus)
        {
            _ignoreFrames = 3;
        }
    }

    private void OnApplicationPause(bool pauseStatus)
    {
        if (!pauseStatus)
        {
            _ignoreFrames = 3;
        }
    }

    private void OnEnable()
    {
        _batches = ProfilerRecorder.StartNew(ProfilerCategory.Render, "Batches Count");
        _gcAlloc = ProfilerRecorder.StartNew(ProfilerCategory.Memory, "GC Allocated In Frame");
        ResetStats();
    }

    private void OnDisable()
    {
        if (_batches.Valid) _batches.Dispose();
        if (_gcAlloc.Valid) _gcAlloc.Dispose();
    }

    public void ResetStats()
    {
        _refreshTimer = 0f;
        _frameCount = 0;
        _measuredFrames = 0;
        _totalMs = 0d;
        _worstMs = 0f;
        _windowPeakGc = 0L;
        _skipNextGcSample = true;
        _ignoreFrames = 0;
    }

    private void Update()
    {
        if (Input.GetKeyDown(KeyCode.F9))
        {
            ResetStats();
        }

        if (!Application.isFocused) return;
        if (_ignoreFrames > 0)
        {
            _ignoreFrames--;
            return;
        }

        float frameMs = Time.unscaledDeltaTime * 1000f;
        _frameCount++;

        if (_frameCount > WarmupFrames)
        {
            _measuredFrames++;
            _totalMs += frameMs;
            if (frameMs > _worstMs)
            {
                _worstMs = frameMs;
            }
        }

        if (_gcAlloc.Valid)
        {
            if (_skipNextGcSample)
            {
                _skipNextGcSample = false;
            }
            else if (_frameCount > WarmupFrames)
            {
                long gcBytes = _gcAlloc.LastValue;
                if (gcBytes > _windowPeakGc)
                {
                    _windowPeakGc = gcBytes;
                }
            }
        }

        _refreshTimer += Time.unscaledDeltaTime;
        if (_refreshTimer < RefreshInterval) return;
        _refreshTimer -= RefreshInterval;

        if (label == null) return;

        float avgMs = _measuredFrames > 0 ? (float)(_totalMs / _measuredFrames) : frameMs;
        long batchCount = _batches.Valid ? _batches.LastValue : 0L;
        long gcDisplay = _windowPeakGc;
        _windowPeakGc = 0L;

        _sb.Clear();
        _sb.Append("Frame: ");
        AppendTenths(_sb, frameMs);
        _sb.Append(" ms (avg ");
        AppendTenths(_sb, avgMs);
        _sb.Append(" / worst ");
        AppendTenths(_sb, _worstMs);
        _sb.Append(")\nBatches: ");
        _sb.Append(batchCount);
        _sb.Append("\nGC Alloc: ");
        _sb.Append(gcDisplay);
        _sb.Append(" B");

        label.SetText(_sb);
        _skipNextGcSample = true;
    }

    private static void AppendTenths(StringBuilder sb, float value)
    {
        int tenths = Mathf.RoundToInt(value * 10f);
        if (tenths < 0)
        {
            sb.Append('-');
            tenths = -tenths;
        }
        sb.Append(tenths / 10);
        sb.Append('.');
        sb.Append(tenths % 10);
    }
}
