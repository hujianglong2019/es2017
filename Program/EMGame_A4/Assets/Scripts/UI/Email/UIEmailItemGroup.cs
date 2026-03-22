using UnityEngine;
using UnityEngine.UI;
using System;
using System.Collections;
using System.Collections.Generic;

public class UIEmailItemGroup : MonoBehaviour
{
    public UIEmailItem _item;

    public Text _date;
    public Button _btnOpen;

    protected RectTransform _btnOpenImg;
    protected float _btnOpenImgZ;
    public bool _bOpen;

    public float _closeWidth;
    public float _openWidth;
    public float _currentWidth;

    protected UIEmail _uiEmail;
    protected List<EmailData> _emails;
    protected List<UIEmailItem> _emailItemList;

    private const float _gap = 5f;

    void Awake()
    {
        _btnOpen.OnClickWithAudio(AudioManager.Instance.PlayAudioEffectButtonEvent, AudioNameEnum.click1, OnOpenGroup);
    }


    public void OpenGroup()
    {
        _bOpen = true;
        _btnOpenImgZ = 0;
        _currentWidth = _openWidth;
    }

    public void CloseGroup()
    {
        _bOpen = false;
        _btnOpenImgZ = 90;
        _currentWidth = _closeWidth;
    }

    public float GetEmailHeight(EmailData edata)
    {
        for (int i = 0; i < _emails.Count; i++)
        {
            if (_emails[i] == edata && _emailItemList.Count > i)
            {
               return  (_item.GetComponent<RectTransform>().sizeDelta.y + _gap) * (i);
            }
        }

        return 0;
    }

    void OnOpenGroup()
    {
        if(_bOpen)
        {
            _bOpen = false;
            _btnOpenImgZ = 90;
            _currentWidth = _closeWidth;
        }
        else
        {
            _bOpen = true;
            _btnOpenImgZ = 0;
            _currentWidth = _openWidth;
        }
    }

    public void OpenEmail(EmailData edata)
    {
        for (int i=0;i<_emails.Count;i++)
        {
            if(_emails[i] == edata && _emailItemList.Count > i)
            {
                _emailItemList[i].OpenEmail();
                break;
            }
        }
    }

    public void Show(UIEmail.EmailGroupType type,bool init,UIEmail UIEmail, List<EmailData> emails)
    {
        _uiEmail = UIEmail;
        _emails = emails;
        _date.ShowText("STRINGS.UI.EMAIL.COMMON." + type.ToString().ToUpper());

        if (_emailItemList == null)
            _emailItemList = new List<UIEmailItem>();

        if (init)
        {
            _bOpen = true;
            _btnOpenImg = _btnOpen.transform.GetChild(0).GetComponent<RectTransform>();
            _btnOpenImg.localEulerAngles = new Vector3(0, 0, 90);
            _btnOpenImgZ = 0;

            float h = _btnOpen.GetComponent<RectTransform>().sizeDelta.y;
            _closeWidth = h;

            for (int i = 0; i < emails.Count; i++)
            {
                UIEmailItem itme = null;
                if (i >= _emailItemList.Count)
                {
                    itme = GameObject.Instantiate(_item);
                    _emailItemList.Add(itme);
                }
                else
                {
                    itme = _emailItemList[i];
                }

                itme.transform.SetParent(this.transform, false);

                Vector2 p = _item.GetComponent<RectTransform>().anchoredPosition;
                Vector2 rect = _item.GetComponent<RectTransform>().sizeDelta;
                itme.GetComponent<RectTransform>().anchoredPosition = new Vector2(p.x, p.y - i * (rect.y + _gap));

                h += (rect.y + _gap);
            }

            _openWidth = h;
            _currentWidth = h;

            Vector2 size = this.GetComponent<RectTransform>().sizeDelta;
            this.GetComponent<RectTransform>().sizeDelta = new Vector2(size.x, h);

            _item.gameObject.SetActive(false);
        }

        foreach (var it in _emailItemList)
        {
            it.gameObject.SetActive(false);
        }

        for (int i = 0; i < emails.Count; i++)
        {
            if (i < _emailItemList.Count)
            {
                UIEmailItem itme = _emailItemList[i];
                itme.Show(UIEmail, emails[i]);
                itme.gameObject.SetActive(true);
            }
        }

    }

    void Update()
    {
        Vector2 size = this.GetComponent<RectTransform>().sizeDelta;
        Vector2 v = Vector2.MoveTowards(size, new Vector2(size.x, _currentWidth),100f);
        this.GetComponent<RectTransform>().sizeDelta = v;

        if(null != _btnOpenImg)
            _btnOpenImg.localEulerAngles = new Vector3(0, 0, _btnOpenImgZ);
    }
}
