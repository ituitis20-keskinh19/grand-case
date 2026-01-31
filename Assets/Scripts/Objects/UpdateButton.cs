using UnityEngine;
using TMPro;
using DG.Tweening;
using System;

public class UpdateButton : MonoBehaviour
{
    [SerializeField] private SpriteRenderer background;
    private readonly Color _hoverColor = Color.gray;
    private readonly Color _originalColor = Color.white;
    private bool _isActive;
    private Camera _mainCamera;

    public Action OnClick;

    public void ToggleButtonActivity(bool value)
    {
        _isActive = value;
        background.color = _isActive ? _originalColor : _hoverColor;
    }

    private void Awake()
    {
        _mainCamera = Camera.main;
    }

    private void Update()
    {
        if (!_isActive) return;

#if UNITY_EDITOR || UNITY_STANDALONE
        if (Input.GetMouseButtonDown(0))
        {
            HandlePointer(Input.mousePosition);
        }
#else
    if (Input.touchCount > 0 && Input.GetTouch(0).phase == TouchPhase.Began)
    {
        HandlePointer(Input.GetTouch(0).position);
    }
#endif
    }

    private void HandlePointer(Vector2 screenPos)
    {
        Vector2 worldPos = _mainCamera.ScreenToWorldPoint(screenPos);
        RaycastHit2D hit = Physics2D.Raycast(worldPos, Vector2.zero);

        if (hit.collider != null && hit.transform == transform)
        {
            transform.DOKill();
            transform.DOScale(0.9f, 0.1f).SetLoops(2, LoopType.Yoyo);
            OnClick?.Invoke();
        }
    }

    // private void OnMouseDown()
    // {
    //     if (!_isActive) 
    //         return;
    //     
    //     transform.DOScale(0.9f, 0.1f).SetLoops(2, LoopType.Yoyo);
    //     OnClick?.Invoke();
    // }

    //private void OnMouseEnter() => background.color = _hoverColor;
    //private void OnMouseExit() => background.color = _originalColor;
}