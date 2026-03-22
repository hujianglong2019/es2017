using UnityEngine;
using UnityEngine.UI;
using System;
using System.Collections;
using System.Collections.Generic;
using TMPro;
 
public class CSUIGameLogger : MonoBehaviour  {

    public ScrollRect _scrollRect;
    public Text _logger;
    public TMPro.TMP_Text _loggerPro;
    public Color _nomalTextColor = new Color(255, 255, 255);
    public Color _timeTextColor = new Color(193,131,100);
    public Color _nameTextColor = new Color(64, 237, 66);

    RectTransform _panel, _log;

    void Awake()
    {
        _log = _loggerPro.transform.GetComponent<RectTransform>();
        _panel = _loggerPro.transform.parent.transform.GetComponent<RectTransform>();
    }

    void Update()
    {
        if(CSGameManager.Exists && _logger.text.Length != CSGameManager.Instance._loggerText.Length)
        {
            _loggerPro.text = CSGameManager.Instance._loggerText;
            _panel.sizeDelta = new Vector2(_panel.sizeDelta.x, _log.sizeDelta.y);
            if(! CSGameManager.Instance.IsPuase())
                _scrollRect.verticalNormalizedPosition = 0f;
        }

        if(_panel.sizeDelta.y!= _log.sizeDelta.y)
        {
            _panel.sizeDelta = new Vector2(_panel.sizeDelta.x, _log.sizeDelta.y);
            if (! CSGameManager.Instance.IsPuase())
                _scrollRect.verticalNormalizedPosition = 0f;
        }
    }
     
}
