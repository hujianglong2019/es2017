using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.UI;

public class UIBlackScreen : MonoBehaviour
{
    public Image _black;

    public float _tweenInTime = 0.5f, _tweenOutTime = 0.5f;

    private float _tweenInTimer, _tweenOutTimer;

    public void Show()
    {
        _tweenInTimer = _tweenOutTimer = 0;
        _black.color = new Color(0, 0, 0, 0);
        gameObject.SetActive(true);
    }

    public void Hide()
    {
        _tweenInTimer = _tweenInTime;
        _tweenOutTimer = _tweenOutTime;
    }

    void Update()
    {
        if(_tweenInTimer < _tweenInTime)
        {
            _tweenInTimer += Time.deltaTime;
            _black.color = new Color(0, 0, 0, _tweenInTimer / _tweenInTime);
        }

        if(_tweenOutTimer > 0)
        {
            _tweenOutTimer -= Time.deltaTime;
            _black.color = new Color(0, 0, 0, _tweenOutTimer / _tweenOutTime);
            if (_tweenOutTimer <= 0)
                gameObject.SetActive(false);
        }
    }
}
