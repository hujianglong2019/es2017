using UnityEngine;
using UnityEngine.UI;
using System;
using System.Collections;
using System.Collections.Generic;

 
public class CSUIGameController : MonoBehaviour  {

    public Button _play;
    public Button _speed;
    public Button _lastRound;
    public Button _nextRound;
    public Button _lastMatch;
    public Button _nextMatch;

    public Text _roundTimer, _speedText;

    [NonSerialized]
    public bool _bPlay = true;

    private int _speedScale = 1;

    public void Play()
    {
        _bPlay = !_bPlay;
        if(_bPlay)
            _play.image.sprite = ResourceManager.FindSprite("UI/fps", "btn_pause");
        else
            _play.image.sprite = ResourceManager.FindSprite("UI/fps", "btn_play");
        CSGameManager.Instance.BtnPlay(_bPlay);
    }

    public void Speed()
    {
        _speedScale = _speedScale % 4 + 1;
        CSGameManager.Instance.BtnSpeed(_speedScale);
        _speedText.text = "X" + _speedScale;
    }

    public void LastRound()
    {

    }
     
    public void NextRound()
    {
        CSGameManager.Instance.BtnNextRound();
    }

    public void LastMatch()
    {

    }

    public void NextMatch()
    {

    }

    void Update()
    {
        if (CSGameManager.Exists && CSGameManager.Instance._game != null)
        {
            int m = CSGameManager.Instance._game._stat.FakeCurrentRountTime / 60;
            int s = CSGameManager.Instance._game._stat.FakeCurrentRountTime - m * 60;
            _roundTimer.text = m.ToString("D2") + ":" + s.ToString("D2");
        }
    }
}
