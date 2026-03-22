using UnityEngine;
using UnityEngine.UI;
using UnityEngine.SceneManagement;
using System;
using System.Collections;
using XL.Game.Language;
using System.Collections.Generic;


public class UICareerLoadingGame : UICareerBase
{
    public Text _tip;
    public RectTransform _process;
    public RectTransform _wait;
    public Text _waitValue;

    private int _tipNum;

    private float _processTotalWidth;
    private bool _newGame, _finish;
    private float _currentProcess = 0;

    protected override void Update()
    {
        _currentProcess += Time.deltaTime * 20;
        if (_currentProcess > 100)
            _currentProcess = 100;

        _wait.Rotate(new Vector3(0, 0, 1), -10f);
        _process.sizeDelta = Vector2.MoveTowards(_process.sizeDelta, new Vector2(_processTotalWidth * _currentProcess / 100, _process.sizeDelta.y), 10);
        _waitValue.text = (int)(_process.sizeDelta.x / _processTotalWidth * 100) + "%";
    }

    public override void Open(params object[] argument)
    {
        base.Open(argument);
        _newGame = (bool)argument[0];
        _processTotalWidth = this.GetComponent<RectTransform>().rect.width;
        _process.sizeDelta = new Vector2(0, _process.sizeDelta.y);
        _finish = false;
        _currentProcess = 0;
        StopCoroutine("Loading");
        StartCoroutine("Loading");

        RenderSettings.ambientSkyColor = new Color(0.7913603F, 0.875F, 0.7913603F, 0.2F);

        _tip.ShowText("STRINGS.CONFIG.LOGIN_TIP_CAREER.TIPS" + UnityEngine.Random.Range(1, 6));

        if (!_newGame)
        {
            GameManager.Instance._saveSystemCareer.OnLoadComplete = OnLoadComplete;
        }
    }

    protected override void ShowBottomBar()
    {
    }

    protected override void ShowExtroBottomButtons()
    {
    }

    void OnLoadComplete()
    {
        _finish = true;
    }

    IEnumerator Loading()
    {
        while (_currentProcess<100)
        {
            yield return null;
        }

        AudioManager.Instance.StopAllAudioResource();
        AudioManager.Instance.StopAllMusic(true);

        while (true)
        {
            yield return new WaitForSeconds(0.2f);

            if (_newGame)
            {
                GameManager.Instance.NewCareerGame();
                break;
            }

            if (_finish)
            {
                GameManager.Instance.LoadCareerGame(GameManager.Instance._saveSystemCareer._loadGame);
                break;
            }
        }
        UIManager.Instance.Command(UIOperation.Hide, UIModelName.CareerLoadingGame, this._canvasType);
    }
}
