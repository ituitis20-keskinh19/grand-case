using System.Collections.Generic;
using System.Linq;
using UnityEngine;
using DG.Tweening;
using Random = UnityEngine.Random;

public class LeaderboardManager : MonoBehaviour
{
    [SerializeField] private LeaderboardPooler pooler;
    [SerializeField] private LeaderboardEntry entryPrefab;
    [SerializeField] private UpdateButton updateButton;
    [SerializeField] private TextAsset jsonFile;
    
    [Header("Score Increase Settings")]
    [SerializeField] private int minOpponentScoreIncrease = 10;
    [SerializeField] private int maxOpponentScoreIncrease = 300;
    [SerializeField] private int minPlayerScoreIncrease = 10;
    [SerializeField] private int maxPlayerScoreIncrease = 300;
    
    [Header("Score Increase Probability (%)")]
    [SerializeField, Range(0f, 100f)] private float playerScoreIncreaseChance = 100f;
    [SerializeField, Range(0f, 100f)] private float opponentScoreIncreaseChance = 100f;

    private List<PlayerData> _allPlayers = new List<PlayerData>();
    private readonly List<PlayerData> _othersSorted = new List<PlayerData>();
    private readonly List<PlayerData> _tempSorted = new List<PlayerData>();
    private LeaderboardEntry _currentPlayerEntry;

    private bool _isAnimating;
    private float _animProgress;
    private float _currentScrollRank;
    private int _startIndex, _endIndex, _startScore, _endScore, _startRank, _endRank;
    private string _currentPlayerId;

    private void Awake()
    {
        //Application.targetFrameRate = 60;
        _currentPlayerId = Constants.CurrentPlayerID;
        _allPlayers = LeaderboardDataParser.ParseLeaderboardData(jsonFile.text);
        _allPlayers = _allPlayers.OrderByDescending(p => p.score).ToList();
        for (int i = 0; i < _allPlayers.Count; i++)
        {
            _allPlayers[i].rank = i + 1;
        }
        pooler.Initialize(_allPlayers);

        PlayerData currentPlayerData = _allPlayers.Find(p => p.id == _currentPlayerId);
        _currentPlayerEntry = Instantiate(entryPrefab, transform);
        _currentPlayerEntry.Setup(currentPlayerData);

        _currentScrollRank = _allPlayers.IndexOf(currentPlayerData);
        SyncView();
        
        updateButton.OnClick += OnUpdateClick;
        updateButton.ToggleButtonActivity(true);
    }

    private void OnDestroy()
    {
        updateButton.OnClick -= OnUpdateClick;
    }
    
    private void OnUpdateClick()
    {
        if (_isAnimating) return;

        PlayerData meData = null;
        for (int i = 0; i < _allPlayers.Count; i++)
        {
            if (_allPlayers[i].id == _currentPlayerId)
            {
                meData = _allPlayers[i];
                _startIndex = i;
                _startScore = meData.score;
                _startRank = meData.rank;
                break;
            }
        }

        IncreaseScoresRandomly();

        _tempSorted.Clear();
        _tempSorted.AddRange(_allPlayers);
        _tempSorted.Sort((a, b) =>
        {
            int scoreCompare = b.score.CompareTo(a.score);
            if (scoreCompare != 0)
                return scoreCompare;
            return string.CompareOrdinal(a.id, b.id);
        });

        for (int i = 0; i < _tempSorted.Count; i++)
        {
            if (_tempSorted[i].id == _currentPlayerId)
            {
                _endIndex = i;
                _endScore = _tempSorted[i].score;
                _endRank = i + 1;
                break;
            }
        }

        _othersSorted.Clear();
        for (int i = 0; i < _tempSorted.Count; i++)
        {
            if (_tempSorted[i].id != _currentPlayerId)
                _othersSorted.Add(_tempSorted[i]);
        }

        _othersSorted.Insert(_startIndex, meData);
        pooler.UpdateLeaderboardData(_othersSorted);

        StartAnimationSequence();
    }

    // todo: stabilize List.Sort and get rid of Linq
    // private void OnUpdateClick()
    // {
    //     if (_isAnimating) return;
    //
    //     PlayerData meData = _allPlayers.Find(p => p.id == Constants.CurrentPlayerID);
    //     _startIndex = _allPlayers.IndexOf(meData);
    //     _startScore = meData.score;
    //     _startRank = meData.rank;
    //
    //     IncreaseScoresRandomly();
    //
    //     _othersSorted = _allPlayers.Where(p => p.id != Constants.CurrentPlayerID)
    //         .OrderByDescending(p => p.score).ToList();
    //     
    //     List<PlayerData> fullSortedCheck = _allPlayers.OrderByDescending(p => p.score).ToList();
    //     _endIndex = fullSortedCheck.IndexOf(fullSortedCheck.Find(p => p.id == Constants.CurrentPlayerID));
    //     _endScore = fullSortedCheck[_endIndex].score;
    //     _endRank = _endIndex + 1;
    //
    //     _othersSorted.Insert(_startIndex, meData); 
    //     pooler.UpdateLeaderboardData(_othersSorted);
    //
    //     StartAnimationSequence();
    // }
    
    private void IncreaseScoresRandomly()
    {
        foreach (var p in _allPlayers)
        {
            if (p.id == _currentPlayerId)
            {
                if (RollChance(playerScoreIncreaseChance))
                {
                    p.score += Random.Range(minPlayerScoreIncrease, maxPlayerScoreIncrease);
                }
            }
            else
            {
                if (RollChance(opponentScoreIncreaseChance))
                {
                    p.score += Random.Range(minOpponentScoreIncrease, maxOpponentScoreIncrease);
                }
            }
        }
    }
    
    private bool RollChance(float chancePercent)
    {
        return Random.value * 100f <= chancePercent;
    }

    private void StartAnimationSequence()
    {
        _animProgress = 0;
        _isAnimating = true;
        updateButton.ToggleButtonActivity(false);
        
        float distance = Mathf.Abs(_endIndex - _startIndex);
        float duration = Mathf.Clamp(1f + (distance * 0.04f), 
            Constants.MinimumAnimationDuration, Constants.MaximumAnimationDuration);

        Sequence seq = DOTween.Sequence();
        seq.Append(_currentPlayerEntry.transform.DOScale(1.15f, 0.2f).SetEase(Ease.OutBack));

        seq.Append(DOTween.To(() => _animProgress, x => _animProgress = x, 1f, duration)
            .SetEase(Ease.InOutQuint)
            .OnUpdate(() => {
                _currentScrollRank = Mathf.Lerp(_startIndex, _endIndex, _animProgress);
                
                float distToTarget = Mathf.Abs(_currentScrollRank - _endIndex);
                float dAmount = (distToTarget <= 1.25f) ? 1f - (distToTarget / 1.25f) : 0f;
        
                pooler.SetAnimationState(_startIndex, _endIndex, dAmount);
                pooler.UpdatePool(_currentScrollRank);

                float clampedScroll = Mathf.Clamp(_currentScrollRank, 3f, _othersSorted.Count - 4f);
                float currentPlayerEntryY = (clampedScroll - _currentScrollRank) * Constants.EntryHeight;
                _currentPlayerEntry.transform.position = Vector3.up * currentPlayerEntryY; //new Vector3(0, currentPlayerEntryY, -1.0f);

                _currentPlayerEntry.UpdateDisplay(
                    Mathf.RoundToInt(Mathf.Lerp(_startRank, _endRank, _animProgress)),
                    Mathf.RoundToInt(Mathf.Lerp(_startScore, _endScore, _animProgress))); 
            }));

        seq.OnComplete(OnAnimationComplete);
    }

    private void OnAnimationComplete()
    {
        _isAnimating = false;
        updateButton.ToggleButtonActivity(true);
            
        // _allPlayers = _allPlayers.OrderByDescending(p => p.score).ToList();
        _allPlayers.Sort((a, b) =>
        {
            int scoreCompare = b.score.CompareTo(a.score);
            if (scoreCompare != 0)
                return scoreCompare;
            return string.CompareOrdinal(a.id, b.id);
        });
        for (int i = 0; i < _allPlayers.Count; i++)
            _allPlayers[i].rank = i + 1;

        pooler.UpdateLeaderboardData(_allPlayers);
        pooler.SetAnimationState(-1, -1, 0);
            
        _currentPlayerEntry.Setup(_allPlayers[_endIndex]);
        _currentPlayerEntry.transform.DOScale(1.0f, 0.2f);
        SyncView();
    }

    private void SyncView()
    {
        pooler.UpdatePool(_currentScrollRank);
        float clampedScroll = Mathf.Clamp(_currentScrollRank, 3f, _allPlayers.Count - 4f);
        float currentPlayerEntryY = (clampedScroll - _currentScrollRank) * Constants.EntryHeight;
        _currentPlayerEntry.transform.position = Vector3.up * currentPlayerEntryY; //new Vector3(0, currentPlayerEntryY, _currentPlayerEntry.transform.position.z);
    }
}