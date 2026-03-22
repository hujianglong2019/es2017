using UnityEngine;
using UnityEngine.UI;
using System.Collections;
using System.Collections.Generic;
using XL.Game.Language;

public class UIEmailContent : MonoBehaviour
{
    public enum ButtonColor
    {
        Normal,
        Red,
        Blue,
    }

    protected UICenter _center;
    protected EmailData _data;

    public RectTransform _content;

    public UIEmailSender _sender;
    public GameObject _btnPanel;
    protected Button _btnConfirm;
    protected List<Button> _btnConfirmList;

    protected Dictionary<EmailType, UIEmailContentItem> _contentItems;

    /// <summary>
    /// 初始化，载入邮件模板
    /// </summary>
    void Awake()
    {
        _center = GameObject.Instantiate(Resources.Load("UIPrefabs/Base/UICenter") as GameObject).GetComponent<UICenter>();
        _center.GetComponent<RectTransform>().SetParent(this.GetComponent<RectTransform>(), false);
        _center.GetComponent<RectTransform>().SetAsFirstSibling();
        _center.GetComponent<RectTransform>().localPosition = Vector3.zero;
        _center._close.OnClickWithAudio(AudioManager.Instance.PlayAudioEffectButtonEvent, AudioNameEnum.click1, BtnClose);
        _center._title.ShowText("STRINGS.UI.EMAIL.COMMON.EMAILCONTENT");
        _center.ShowTime(false);
        _center._titleRect.gameObject.SetActive(false);

        _contentItems = new Dictionary<EmailType, UIEmailContentItem>();

        GameObject contentRoot = Resources.Load("UIPrefabs/Email/Email_Content") as GameObject;

        for(int i=0;i< contentRoot.transform.childCount; i++)
        {
            RectTransform item = GameObject.Instantiate(contentRoot.transform.GetChild(i)).GetComponent<RectTransform>();
            item.GetComponent<RectTransform>().SetParent(_content,false);
            item.GetComponent<RectTransform>().localScale = Vector3.one;
            item.GetComponent<RectTransform>().localPosition = Vector3.zero;
            item.gameObject.SetActive(false);
            item.name = contentRoot.transform.GetChild(i).name;

            Component[] citems = item.GetComponents(typeof(UIEmailContentItem));
            if (citems == null)
                continue;

            foreach (var c in citems)
            {
                UIEmailContentItem it = (c as UIEmailContentItem);
                _contentItems.Add(it.type, it);
            }
        }

        _content.GetComponent<UIContentResize>().Init();
        _btnConfirm = _btnPanel.transform.GetChild(0).GetComponent<Button>();
        _btnConfirmList = new List<Button>();
        _btnConfirmList.Add(_btnConfirm);
    }


    /// <summary>
    /// 关闭邮件显示
    /// </summary>
    void BtnClose()
    {
        UIManager.Instance.Command(UIOperation.HideStack, UIModelName.Email, UIManager.CanvasType.normal);
    }

    void SetButtonColor(Button button, ButtonColor color)
    {
        Image buttonImage = button.GetComponent<Image>();
        if (null == buttonImage)
            return;

        switch (color)
        {
            case ButtonColor.Normal:
                buttonImage.color = new Color(1, 177f/255, 131f/255);
                break;
            case ButtonColor.Red:
                buttonImage.color = new Color(216f/255, 83f / 255, 83f / 255);
                break;
            case ButtonColor.Blue:
                buttonImage.color = new Color(148f / 255, 157f / 255, 173f / 255);
                break;
        }
    }

    /// <summary>
    /// 得到邮件按钮
    /// </summary>
    /// <param name="index"></param>
    /// <returns></returns>
    public Button GetButton(int index, ButtonColor color = ButtonColor.Normal)
    {
        if(index<0)
        {
            foreach(var bt in _btnConfirmList)
            {
                Utility.SetActive(bt.gameObject, false);
            }
            return null;
        }

        for ( int i = index+1;i < _btnConfirmList.Count;i++)
        {
            Utility.SetActive(_btnConfirmList[index].gameObject, false);
        }

        if (index < _btnConfirmList.Count)
        {
            Utility.SetActive(_btnConfirmList[index].gameObject, true);
            _btnConfirmList[index].interactable = true;
            _btnConfirmList[index].transform.GetChild(1).gameObject.SetActive(false);

            SetButtonColor(_btnConfirmList[index], color);

            return _btnConfirmList[index];
        }
          
        Button b = GameObject.Instantiate(_btnConfirm);
        b.GetComponent<RectTransform>().SetParent(_btnConfirm.transform.parent);
        b.GetComponent<RectTransform>().localPosition = Vector3.zero;
        b.GetComponent<RectTransform>().localScale = Vector3.one;
        b.GetComponent<RectTransform>().localRotation = _btnConfirm.GetComponent<RectTransform>().localRotation;
        Utility.SetActive(b.gameObject, true);

        SetButtonColor(b, color);

        Vector2 pos = new Vector2(_btnConfirm.GetComponent<RectTransform>().anchoredPosition.x - _btnConfirmList.Count * (_btnConfirm.GetComponent<RectTransform>().sizeDelta.x + 30), _btnConfirm.GetComponent<RectTransform>().anchoredPosition.y);
        b.GetComponent<RectTransform>().anchoredPosition = pos;
        b.interactable = true;
        _btnConfirmList.Add(b);
        b.transform.GetChild(1).gameObject.SetActive(false);
        return b;
    }

    /// <summary>
    /// 显示邮件内容
    /// </summary>
    /// <param name="argument"></param>
    public void ShowContent(params object[] argument)
    {
        this.gameObject.SetActive(true);

        if (argument.Length <= 0)
            return;

        if(argument[0] is EmailData)
        {
            _data = argument[0] as EmailData;

            foreach(var it in _contentItems)
            {
                it.Value.gameObject.SetActive(false);
                it.Value.enabled = false;
            }

            _contentItems[_data.tpye].ShowContent(this,_data);
            _content.anchoredPosition = Vector2.zero;
        }
    }


    /// <summary>
    /// 得到邮件 显示模板
    /// </summary>
    /// <param name="argument"></param>
    public UIEmailContentItem GetContentItem(EmailType type)
    {
        return _contentItems[type];
    }
}
