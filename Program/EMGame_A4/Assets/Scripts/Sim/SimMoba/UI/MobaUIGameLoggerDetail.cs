using UnityEngine;
using UnityEngine.UI;
using System;
using System.Collections;
using System.Collections.Generic;
using XL.Game.Language;
using TMPro;

public class MobaUIGameLoggerDetail : MonoBehaviour  {

    public Button _close;
    public MobaUIGameLogger _logger;

    public RectTransform _playerBg;
    public Toggle _playerToggle;

    public RectTransform _eventBg;
    public Toggle _eventToggle;

    public RectTransform _detailBg;
    public Toggle _detailToggle;

    protected List<Toggle> _players = new List<Toggle>();
    protected List<Toggle> _events = new List<Toggle>();
    protected List<Toggle> _details = new List<Toggle>();

    void Awake()
    {
        _close.OnClickWithAudio(AudioManager.Instance.PlayAudioEffectButtonEvent, AudioNameEnum.click1, Close);

        if (_details == null || _details.Count <= 0)
        {
            _details = new List<Toggle>();
            _details.Add(_detailToggle);

            for (int i = 1; i < (int)MobaLogData.DetailLevel.Count; i++)
            {
                Toggle t = GameObject.Instantiate(_detailToggle);
                t.transform.SetParent(_detailToggle.transform.parent);
                t.transform.localScale = Vector3.one;
                Vector2 pos = _detailToggle.GetComponent<RectTransform>().anchoredPosition;
                pos.y -= _detailToggle.GetComponent<RectTransform>().sizeDelta.y * i;
                t.GetComponent<RectTransform>().anchoredPosition = pos;
                _details.Add(t);
            }

            for (int i = 0; i < (int)MobaLogData.DetailLevel.Count; i++)
            {
                _details[i].isOn = false;
                _details[i].onValueChanged.AddListener(OnValueChanged);
                _details[i].transform.GetChild(1).gameObject.GetComponent<Text>().ShowText("word." + ((MobaLogData.DetailLevel)i).ToString());
            }

            float height = Mathf.Abs( _details[_details.Count - 1].GetComponent<RectTransform>().anchoredPosition.y) + _details[_details.Count - 1].GetComponent<RectTransform>().sizeDelta.y;
            _detailBg.sizeDelta = new Vector2(_detailBg.sizeDelta.x,height);

            _details[0].isOn = true;
        }

        if (_events == null || _events.Count <= 0)
        {
            _events = new List<Toggle>();
            _events.Add(_eventToggle);

            for (int i = 1; i < (int)MobaLogData.LogType.Count; i++)
            {
                Toggle t = GameObject.Instantiate(_eventToggle);
                t.transform.SetParent(_eventToggle.transform.parent);
                t.transform.localScale = Vector3.one;
                Vector2 pos = _eventToggle.GetComponent<RectTransform>().anchoredPosition;
                pos.y -= _eventToggle.GetComponent<RectTransform>().sizeDelta.y * i;
                t.GetComponent<RectTransform>().anchoredPosition = pos;
                _events.Add(t);
            }

            for (int i = 0; i < (int)MobaLogData.LogType.Count; i++)
            {
                _events[i].isOn = true;
                _events[i].onValueChanged.AddListener(OnValueChanged);
                _events[i].transform.GetChild(1).gameObject.GetComponent<Text>().ShowText("word." + ((MobaLogData.LogType)i).ToString());
            }

            float height = Mathf.Abs(_events[_events.Count - 1].GetComponent<RectTransform>().anchoredPosition.y) + _events[_events.Count - 1].GetComponent<RectTransform>().sizeDelta.y;
            _eventBg.sizeDelta = new Vector2(_eventBg.sizeDelta.x, height);

            _events[0].isOn = true;
        }

        if (_players == null || _players.Count <= 0)
        {
            _players = new List<Toggle>();
            _players.Add(_playerToggle);

            for (int i = 1; i < 10; i++)
            {
                Toggle t = GameObject.Instantiate(_playerToggle);
                t.transform.SetParent(_playerToggle.transform.parent);
                t.transform.localScale = Vector3.one;
                Vector2 pos = _playerToggle.GetComponent<RectTransform>().anchoredPosition;
                pos.y -= _playerToggle.GetComponent<RectTransform>().sizeDelta.y * i;
                t.GetComponent<RectTransform>().anchoredPosition = pos;
                _players.Add(t);
            }

            for (int i = 0; i < 10; i++)
            {
                _players[i].isOn = true;
                _players[i].onValueChanged.AddListener(OnValueChanged);
            }

            float height = Mathf.Abs(_players[_players.Count - 1].GetComponent<RectTransform>().anchoredPosition.y) + _players[_players.Count - 1].GetComponent<RectTransform>().sizeDelta.y;
            _playerBg.sizeDelta = new Vector2(_playerBg.sizeDelta.x, height);

            _players[0].isOn = true;
        }
    }

    public void OnValueChanged(bool value)
    {
        List<int> playerFilter = new List<int>();
        for (int i = 0; i < _players.Count; i++)
        {
            if(_players[i].isOn)
            {
                playerFilter.Add(i);
            }
        }

        List<MobaLogData.LogType> logTypeFilter = new List<MobaLogData.LogType>();
        for (int i = 0; i < _events.Count; i++)
        {
            if (_events[i].isOn)
            {
                logTypeFilter.Add((MobaLogData.LogType)i);
            }
        }

        MobaLogData.DetailLevel detailLevel = MobaLogData.DetailLevel.LogDefault;
        for (int i = 0; i < _details.Count; i++)
        {
            if (_details[i].isOn)
            {
                detailLevel = (MobaLogData.DetailLevel)i;
            }
        }

        if (MobaGame.Exists && MobaGame.Instance._mobaLogger!=null)
        {
            MobaGame.Instance._mobaLogger._playerIndexFilter = playerFilter;
            MobaGame.Instance._mobaLogger._logTypeFilter = logTypeFilter;
            MobaGame.Instance._mobaLogger._detailLevel = detailLevel;
            _logger.UpdateLogger();
        }
    }

    public void Open()
    {
        this.gameObject.SetActive(true);
        MobaGame.Instance.ShowBlurEffect(true);
        _logger.UpdateLogger();

        for (int i = 0; i < 10; i++)
        {
            _players[i].isOn = true;
            string name = MobaGame.Instance.GetPlayer(i / 5, i % 5).GetPlayerNameWithPosition();
            _players[i].transform.GetChild(1).gameObject.GetComponent<Text>().ShowText(name);
        }

        for (int i = 0; i < (int)MobaLogData.LogType.Count; i++)
        {
            _events[i].isOn = true;
        }

        _details[0].isOn = true;
    }

    public void Close()
    {
        this.gameObject.SetActive(false);
        MobaGame.Instance.ShowBlurEffect(false);
        MobaGame.Instance._mobaLogger.ResetFilter();
        UITeamDetailsDynamicManager.Instance.Close();
    }
}
