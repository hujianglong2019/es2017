using UnityEngine;
using UnityEngine.UI;
using System.Collections;
using XL.Game.Language;

public class UIMultilayerTag : MonoBehaviour
{
    public Button[] _tags;

    private RectTransform _thisRect;
    private bool _open;

    public string[] text
    {
        set
        {
            for (int i = 0; i < _tags.Length; i++)
            {
                if (value == null ||  i >= value.Length)
                {
                    _tags[i].gameObject.SetActive(false);
                    continue;
                }

                if(i < value.Length)
                {
                    if(_tags[i].transform.childCount > 0)
                        _tags[i].transform.GetChild(0).GetComponent<Text>().ShowText(value[i]);
                    _tags[i].gameObject.SetActive(true);
                }
                    
            }
        }
    }


    public bool _bShowHint;
    public string[] hint;
    
    void Awake()
    {
        _thisRect = this.GetComponent<RectTransform>();

        EventTriggerListener.Get(this.gameObject).onEnter = OnEnter;
        EventTriggerListener.Get(this.gameObject).onExit = OnExit;

        for(int i=0;i<_tags.Length;i++)
        {
            this._tags[i].gameObject.name = i.ToString();
            EventTriggerListener.Get(this._tags[i].gameObject).onEnter = OnTagEnter;
            EventTriggerListener.Get(this._tags[i].gameObject).onExit = OnTagExit;
        }
    }

    void Update()
    {
        _thisRect.sizeDelta = new Vector2(0, _thisRect.sizeDelta.y);

        float w = 0;
        for (int i=0;i< _tags.Length;i++)
        {
            if (!_tags[i].gameObject.activeSelf)
                continue;

            RectTransform rect = _tags[i].GetComponent<RectTransform>();

            w = rect.localPosition.x + rect.rect.width / 2;
        }

        _thisRect.sizeDelta = new Vector2(w, _thisRect.sizeDelta.y);


        if (_open)
        {
            for (int i = 1; i < _tags.Length; i++)
            {
                if (!_tags[i].gameObject.activeSelf)
                    continue;

                RectTransform p0 = _tags[0].GetComponent<RectTransform>();
                RectTransform rect = _tags[i].GetComponent<RectTransform>();

                Vector3 targetP = new Vector3(p0.localPosition.x + rect.rect.width, p0.localPosition.y, p0.localPosition.z);
                rect.localPosition = Vector3.Lerp(rect.localPosition, targetP, 0.1f);
            }
        }
        else
        {
            for (int i = 1; i < _tags.Length; i++)
            {
                if (!_tags[i].gameObject.activeSelf)
                    continue;

                RectTransform p0 = _tags[0].GetComponent<RectTransform>();
                RectTransform rect = _tags[i].GetComponent<RectTransform>();

                Vector3 targetP = new Vector3(p0.localPosition.x + 2, p0.localPosition.y -2 , p0.localPosition.z);
                rect.localPosition = Vector3.Lerp(rect.localPosition, targetP, 0.1f);
            }

        }
    }

    void OnEnter(GameObject obj)
    {
        this.transform.SetAsLastSibling();
        _open = true;
    }

    void OnExit(GameObject obj)
    {
        _open = false;
    }

    void OnTagEnter(GameObject obj)
    {
        if(_bShowHint)
        {
            int index = int.Parse(obj.name);
            if(hint!=null && index < hint.Length)
                UIManager.Instance.ShowHint(hint[index], obj);
        }
       
    }

    void OnTagExit(GameObject obj)
    {
        if (_bShowHint)
        {
            UIManager.Instance.ShowHint("", obj);
        }
    }

}
