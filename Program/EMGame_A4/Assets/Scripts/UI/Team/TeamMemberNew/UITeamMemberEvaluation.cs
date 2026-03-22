using UnityEngine;
using System.Collections.Generic;

public class UITeamMemberEvaluation : MonoBehaviour
{
    public UIScalePanel _scaleBtn;
    public RectTransform _content;
    public UIOverallStar _currentRating;
    public List<UITeamMemberEvaluationItem> _items;
    public GameObject _nopotential;

    private EMTeamMember _member;
    private RectTransform _currentRatingUnknown;

    public void Show(EMTeamMember member)
    {
        _member = member;

        foreach (var item in _items)
        {
            item.gameObject.SetActive(false);
        }

        if (null == _currentRatingUnknown)
        {
            _currentRatingUnknown = UIManager.Instance.GenerateTextUnknown(_currentRating.GetComponent<RectTransform>());
        }
        if (member.Knowledge == 1)
        {
            _currentRatingUnknown.gameObject.SetActive(false);
            _currentRating.gameObject.SetActive(true);
            _currentRating.Show(_member.Potential / 100, _member.Overall / 100);

            for (int i = 0; i < member._data.upgradeClaim.Length; i++)
            {
                GetItem().Show(member, i, true, true);
            }
        }
        else
        {
            if (member.Knowledge == 0)
            {
                _currentRatingUnknown.gameObject.SetActive(true);
                _currentRating.gameObject.SetActive(false);

                _nopotential.SetActive(false);
            }
            else
            {
                _currentRatingUnknown.gameObject.SetActive(false);
                _currentRating.gameObject.SetActive(true);
                _currentRating.Show(_member.Potential / 100, _member.Overall / 100);
            }

            for (int i = 0; i < member._data.upgradeClaim.Length; i++)
            {
                GetItem().Show(member, i, member.UpgradeClaimClear, member.UpgradeClearIndex.Contains(i));
            }
        }

        _nopotential.SetActive(member._data.upgradeClaim.Length == 0);
    }

    void Update()
    {
        if(_scaleBtn._heightShow != 37 + (int)_content.sizeDelta.y)
        {
            _scaleBtn._heightShow = 37 + (int)_content.sizeDelta.y;
            _scaleBtn.ReSetPanel();
        }
    }

    UITeamMemberEvaluationItem GetItem()
    {
        UITeamMemberEvaluationItem item = null;
        for (int i = 0; i < _items.Count; i++)
        {
            if (!_items[i].gameObject.activeSelf)
            {
                item = _items[i];
                break;
            }
        }
        if(item==null)
        {
            item = Instantiate(_items[0]);
            item.transform.SetParent(_items[0].transform.parent);
            item.transform.localScale = _items[0].transform.localScale;
            item.transform.localPosition = _items[0].transform.localPosition;
            _items.Add(item);
        }
        item.gameObject.SetActive(true);

        float y = 0;
        for(int i=0;i< _items.Count;i++)
        {
            Vector2 pos = _items[0].GetComponent<RectTransform>().anchoredPosition;
            Vector2 size = _items[0].GetComponent<RectTransform>().sizeDelta;
            _items[i].GetComponent<RectTransform>().anchoredPosition = new Vector2(pos.x, pos.y - size.y * i);

            if(_items[i].gameObject.activeSelf)
            {
                y += size.y;
            }
        }

        Vector2 s = _items[0].transform.parent.GetComponent<RectTransform>().sizeDelta;
        _items[0].transform.parent.GetComponent<RectTransform>().sizeDelta = new Vector2(s.x, y);
        return item;
    }
}
