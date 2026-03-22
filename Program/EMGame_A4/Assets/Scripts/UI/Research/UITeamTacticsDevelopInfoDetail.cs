using UnityEngine;
using System.Collections.Generic;

public class UITeamTacticsDevelopInfoDetail : MonoBehaviour
{
    public List<UITeamTacticsDevelopInfoDetailItem> _items;

    bool _init;
    RectTransform _self;
    Transform _parent;

    void Init()
    {
        if(!_init)
        {
            _self = GetComponent<RectTransform>();
            _parent = _self.parent;
            _init = true;
        }
    }

	public void Show(Transform target, List<EMTeam> teams, List<int> rank, List<float> ability)
    {
        Init();

        List<int> realRank = new List<int>();
        for (int i = 1; i <= 12; i++)
        {
            realRank.Add(i);
        }
        for (int i = 1; i < ability.Count; i++)
        {
            if(ability[i] == ability[i - 1])
            {
                realRank[i] = realRank[i - 1];
            }
        }

        _self.SetParent(target);
        _self.anchoredPosition = Vector2.zero;
        _self.SetParent(_parent);

        for (int i = 0; i < teams.Count; i++)
        {
            if(i >= _items.Count)
            {
                UITeamTacticsDevelopInfoDetailItem item = Instantiate(_items[0]);
                RectTransform template = _items[0].GetComponent<RectTransform>();
                item.transform.SetParent(template.parent);
                item.transform.localScale = Vector3.one;
                item.transform.localPosition = Vector3.zero;
                //item.GetComponent<RectTransform>().anchoredPosition = new Vector2(template.anchoredPosition.x, template.anchoredPosition.y - template.sizeDelta.y * i);
                _items.Add(item);
            }

            _items[i].Show(teams[rank[i]], i, realRank[i]);
        }

        Utility.SetActive(gameObject, true);
    }

    public void Hide()
    {
        Utility.SetActive(gameObject, false);
    }
}
