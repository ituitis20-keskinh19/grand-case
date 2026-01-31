using UnityEngine;
using System.Collections.Generic;

public class LeaderboardPooler : MonoBehaviour 
{
    [SerializeField] private LeaderboardEntry entryPrefab;
    
    private const int PoolSize = 14;
    
    private List<LeaderboardEntry> _pool = new List<LeaderboardEntry>();
    private List<PlayerData> _dataRef = new List<PlayerData>();
    
    private int _startIndex = -1;
    private int _endIndex = -1;
    private float _displacement = 0f;
    private float _entryHeight = 1f;

    public void Initialize(List<PlayerData> players)
    {
        _entryHeight = Constants.EntryHeight;
        _dataRef = players;
        for (int i = 0; i < PoolSize; i++)
        {
            LeaderboardEntry entry = Instantiate(entryPrefab, transform);
            float initialY = (i - (PoolSize / 2f)) * _entryHeight;
            entry.transform.localPosition = Vector3.up * initialY; //new Vector3(0, initialY, 0);
            _pool.Add(entry);
        }
    }
    
    public void SetAnimationState(int start, int end, float amount)
    {
        _startIndex = start;
        _endIndex = end;
        _displacement = amount;
    }

    public void UpdateLeaderboardData(List<PlayerData> entries)
    {
        _dataRef = entries;
    }
    
    public void UpdatePool(float currentScroll)
    {
        if (_dataRef == null || _dataRef.Count == 0) return;

        float clampedScroll = Mathf.Clamp(currentScroll, 3f, _dataRef.Count - 4f);
        transform.localPosition = Vector3.up * (clampedScroll * _entryHeight); //new Vector3(0, clampedScroll * Constants.EntryHeight, 0);

        for (int i = 0; i < _pool.Count; i++)
        {
            int offset = i - (PoolSize / 2); 
            int visualRankIndex = Mathf.RoundToInt(clampedScroll + offset);

            if (visualRankIndex >= 0 && visualRankIndex < _dataRef.Count)
            {
                _pool[i].gameObject.SetActive(true);
                _pool[i].Setup(_dataRef[visualRankIndex], visualRankIndex + 1);
                //_pool[i].UpdateDisplay(visualRankIndex + 1, _dataRef[visualRankIndex].score);

                if (_startIndex != -1 && visualRankIndex == _startIndex)
                {
                    _pool[i].gameObject.SetActive(false);
                    continue;
                }

                float localY = visualRankIndex * -_entryHeight;
                if (_displacement > 0)
                {
                    if (_endIndex < _startIndex)
                    {
                        if (visualRankIndex >= _endIndex && visualRankIndex < _startIndex)
                            localY -= (_displacement * _entryHeight);
                    }
                    else if (_endIndex > _startIndex)
                    {
                        if (visualRankIndex <= _endIndex && visualRankIndex > _startIndex)
                            localY += (_displacement * _entryHeight);
                    }
                }
                _pool[i].transform.localPosition = Vector3.up * localY; //new Vector3(0, localY, 0);
            }
            else _pool[i].gameObject.SetActive(false);
        }
    }
}