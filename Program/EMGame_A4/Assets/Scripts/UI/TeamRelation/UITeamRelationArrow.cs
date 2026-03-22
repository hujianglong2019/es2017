using UnityEngine;
using UnityEngine.UI;
using System.Collections.Generic;

public class UITeamRelationArrow : MonoBehaviour
{
    public UITeamRelation _relation;

    public RectTransform _content;

    public List<RectTransform> _rects;

    public float _distance = 10f, _boundDis = 200f;

    public Vector2 _textPos;

    public Vector2 Show(int rectNum, float angle, RelationState state, UITeamRelationText text)
    {
        foreach (var item in _rects)
        {
            item.gameObject.SetActive(false);
        }

        _content.localEulerAngles = new Vector3(0, 0, angle);
        _content.sizeDelta = new Vector2(_distance * rectNum + 20, _content.sizeDelta.y);

        bool dual = rectNum % 2 == 0;
        for (int i = 0; i < rectNum; i++)
        {
            RectTransform rect = i < _rects.Count ? _rects[i] : NewRect();
            rect.GetComponent<Image>().color = _relation._relationArrowColor[(int)state + 2];

            if (dual)
            {
                if(i % 2 == 0)
                {
                    rect.anchoredPosition = new Vector2(_distance * (0.5f + i / 2), 0);
                }
                else
                {
                    rect.anchoredPosition = new Vector2(-_distance * (0.5f + i / 2), 0);
                }
            }
            else
            {
                if (i == 0)
                    rect.anchoredPosition = Vector2.zero;
                else
                {
                    if (i % 2 == 0)
                    {
                        rect.anchoredPosition = new Vector2(_distance * (i / 2), 0);
                    }
                    else
                    {
                        rect.anchoredPosition = new Vector2(-_distance * (i / 2 + 1), 0);
                    }
                }
            }

            rect.gameObject.SetActive(true);
        }

        float d = _content.sizeDelta.x + _boundDis;
        Vector2 target = new Vector2(d * Mathf.Cos(angle * Mathf.Deg2Rad), d * Mathf.Sin(angle * Mathf.Deg2Rad));

        _content.anchoredPosition = target / 2;

        text.Show(state, target + _textPos);

        gameObject.SetActive(true);
        return target;
    }

    RectTransform NewRect()
    {
        RectTransform rect = Instantiate(_rects[0]);
        rect.SetParent(_rects[0].parent);
        rect.localScale = Vector3.one;
        rect.localPosition = Vector3.zero;
        rect.localEulerAngles = Vector3.zero;
        _rects.Add(rect);
        return rect;
    }
}
