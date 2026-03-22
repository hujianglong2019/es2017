using UnityEngine;
using UnityEngine.UI;
using System;
using System.Collections;
using System.Collections.Generic;
using TMPro;

public class MobaUIGameLogger : MonoBehaviour {

    public ScrollRect _scrollRect;
    public TextMeshProUGUI _logger;
    public TextMeshProUGUI _loggerSimple;

    void Start()
    {
        MobaGame.Instance.OnMobaLoggerUpdate += UpdateLogger;
        UpdateLogger();
    }

    void OnEnable()
    {
        if (MobaGame.Exists)
            UpdateLogger();
    }

    public void Clear()
    {
        _logger.SetText("\n");
    } 

    public void UpdateLogger()
    {
        if (MobaGame.Instance._mobaLogger == null)
            return;

        string loggerText = MobaGame.Instance._mobaLogger.ToString();

        if (MobaGame.Exists)
        {
            _logger.text = loggerText;
            float y = _logger.GetComponent<RectTransform>().sizeDelta.y;
            _logger.transform.parent.GetComponent<RectTransform>().sizeDelta = new Vector2(_logger.transform.parent.GetComponent<RectTransform>().sizeDelta.x,y);
            _scrollRect.verticalNormalizedPosition = 0f;
        }

        if (null != _loggerSimple)
        {
            int count = MobaGame.Instance._mobaLogger._logData.Count;
            if (count > 0)
                _loggerSimple.text = MobaGame.Instance._mobaLogger._logData[count - 1].ToString();
            else
                _loggerSimple.text = "";
        }
    }

    void Update()
    {
        if (_logger.gameObject.activeInHierarchy && _logger.transform.parent.transform.GetComponent<RectTransform>().sizeDelta.y != _logger.transform.GetComponent<RectTransform>().sizeDelta.y)
        {
            _logger.transform.parent.transform.GetComponent<RectTransform>().sizeDelta = new Vector2(_logger.transform.parent.transform.GetComponent<RectTransform>().sizeDelta.x, _logger.transform.GetComponent<RectTransform>().sizeDelta.y);
            _scrollRect.verticalNormalizedPosition = 0f;
        }
    }

}
