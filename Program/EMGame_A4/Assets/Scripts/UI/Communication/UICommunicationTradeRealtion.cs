using UnityEngine;
using UnityEngine.UI;
using System.Collections;
using XL.Game.Language;
public class UICommunicationTradeRealtion : MonoBehaviour
{
    public Text _content;
    public GameObject _relation;
    public RectTransform _playerRelationPosition;

    private float _from, _to, _delta;

    public void Show(string club, float from, float to)
    {
        _from = from;
        _to = to;
        _delta = (to - from) / 60;

        if (to - from <= 0)
        {
            _content.text = Language.Instance.GetText("sent.teamcommunicationtradegivefail");
            Utility.SetActive(_relation, false);
        }
        else
        {
            _content.text = string.Format(Language.Instance.GetText("sent.teamcommunicationtradegivesuccess"), club);
            Utility.SetActive(_relation, true);
        }

        gameObject.SetActive(true);
    }

    void Update()
    {
        if (_from < _to)
        {
            _from += _delta;
            if(_from > _to)
                _from = _to;

            float position = _from / 150;
            if (position > 1) position = 1;
            if (position < -1) position = -1;
            _playerRelationPosition.anchoredPosition = new Vector2(position * 255, 0);
        }
    }
}
