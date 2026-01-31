using System;
using UnityEngine;
using TMPro;

public class LeaderboardEntry : MonoBehaviour
{
    [Header("Visual Components")]
    [SerializeField] private TextMeshPro rankText;
    [SerializeField] private TextMeshPro nicknameText;
    [SerializeField] private TextMeshPro scoreText;
    [SerializeField] private SpriteRenderer medalSpriteRenderer;

    [Header("Medal Sprites")] 
    [SerializeField] private Sprite goldMedalSprite;
    [SerializeField] private Sprite silverMedalSprite;
    [SerializeField] private Sprite bronzeMedalSprite;
    
    private int _rank = Int32.MaxValue;
    
    public void Setup(PlayerData data, int forceRank = -1)
    {
        _rank = forceRank == -1 ? data.rank : forceRank;
        rankText.text = _rank.ToString();
        nicknameText.text = data.nickname;
        scoreText.text = data.score.ToString("N0");
        SetMedalSprite();
    }

    // public void Setup(PlayerData data)
    // {
    //     _rank = data.rank;
    //     rankText.text = data.rank.ToString();
    //     nicknameText.text = data.nickname;
    //     scoreText.text = data.score.ToString("N0");
    //     SetMedalSprite();
    // }
    
    public void UpdateDisplay(int rank, int score)
    {
        _rank = rank;
        rankText.text = rank.ToString();
        scoreText.text = score.ToString("N0");
        SetMedalSprite();
    }

    private void SetMedalSprite()
    {
        if (_rank > 3)
        {
            medalSpriteRenderer.gameObject.SetActive(false);
            return;
        }

        medalSpriteRenderer.sprite = _rank switch
        {
            1 => goldMedalSprite,
            2 => silverMedalSprite,
            3 => bronzeMedalSprite,
            _ => medalSpriteRenderer.sprite
        };
        medalSpriteRenderer.gameObject.SetActive(true);
    }
}