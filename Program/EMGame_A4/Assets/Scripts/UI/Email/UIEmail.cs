using UnityEngine;
using UnityEngine.UI;
using System;
using System.Collections;
using System.Collections.Generic;
using System.Linq;
using XL.Game.Language;

public class UIEmail : UIBase
{
    public UIEmailContent _content;

    public Button _btnClose;

    public Text _unreadEmailCount;
    public Dropdown _emailType;
    protected EmailCategory _currentEmailCategory;
    public Color[] _emailTypeColor;
    public UIScrollViewFixed _emails;
    public Text _noMsg;

    public enum EmailGroupType
    {
        ThisWeek,
        PreviousWeek,
        ThisMonth,
        Count
    }

    protected Dictionary<EmailGroupType, UIEmailItemGroup> _emailItemGroups;
    protected List<EmailData> _emailsData;
    protected List<EmailData> _emailsDataThisWeek;
    protected List<EmailData> _emailsDataPerviousWeek;
    protected List<EmailData> _emailsDataThisMonth;

    private EmailData _lastOpenedEmail = null;

    public EmailData LastOpenedEmail
    {
        get
        {
            return _lastOpenedEmail;
        }

        set
        {
            _lastOpenedEmail = value;

            EmailGroupType type = GetEmailGroupType(_lastOpenedEmail);
            _emailItemGroups[type].OpenGroup();

            float totalHeight = 0;
            float currentHeight = 0;
            for(int i=0;i< (int)EmailGroupType.Count;i++)
            {
                EmailGroupType t = (EmailGroupType)i;

                if (i == (int)type)
                {
                    currentHeight = totalHeight;
                    currentHeight += _emailItemGroups[t]._closeWidth;
                    currentHeight += _emailItemGroups[t].GetEmailHeight(_lastOpenedEmail);
                }

                totalHeight += _emailItemGroups[t]._currentWidth;

                if(i<(int)(int)EmailGroupType.Count-1)
                {
                    totalHeight += _emails._itemGap;
                }
            }


            float contentHeight = _emails.GetComponent<ScrollRect>().content.sizeDelta.y * _emails.GetComponent<ScrollRect>().verticalScrollbar.size;
            totalHeight -= _emails.GetComponent<ScrollRect>().content.sizeDelta.y * _emails.GetComponent<ScrollRect>().verticalScrollbar.size;

            if (currentHeight > totalHeight)
                currentHeight = totalHeight;

            if(currentHeight > _emails.GetComponent<ScrollRect>().content.anchoredPosition.y && currentHeight < _emails.GetComponent<ScrollRect>().content.anchoredPosition.y + contentHeight)
            {

            }
            else
            {
                _emails.SetPosition(new Vector2(0, 1f - currentHeight / totalHeight));
            }
            
        }
    }

    public EmailData _selectedEmailData;

    protected override void Awake()
    {
        base.Awake();

        _btnClose.OnClickWithAudio(AudioManager.Instance.PlayAudioEffectButtonEvent, AudioNameEnum.click1, BtnClose);
        _emails.Init(OnEmailItemUpdate);
    }
   
    public void BtnClose()
    {
        UIManager.Instance.Command(UIOperation.HideStack, UIModelName.Email, UIManager.CanvasType.normal);
    }

    public void UpdateUnreadCount()
    {
        _unreadEmailCount.text = GameManager.Instance._game._emailManager.GetEmailUnreadCount().ToString();

        _emailsDataThisWeek = new List<EmailData>();
        _emailsDataPerviousWeek = new List<EmailData>();
        _emailsDataThisMonth = new List<EmailData>();

        DateTime currentData = GameManager.Instance._game.CurrentDate;
        DayOfWeek dayOfWeek = currentData.DayOfWeek;
        int thisWeekDay = (int)dayOfWeek;
        DateTime thisWeekStartDay = currentData.AddDays(-thisWeekDay);
        DateTime perivateWeekStartDay = thisWeekStartDay.AddDays(-7);

        for (int i=0;i< _emailsData.Count;i++)
        {
            if( _emailsData[i].time > thisWeekStartDay)
            {
                _emailsDataThisWeek.Add(_emailsData[i]);
            }
            else if(_emailsData[i].time > perivateWeekStartDay)
            {
                _emailsDataPerviousWeek.Add(_emailsData[i]);
            }
            else
            {
                _emailsDataThisMonth.Add(_emailsData[i]);
            }
        }
    }

    EmailGroupType GetEmailGroupType(EmailData e)
    {
        DateTime currentData = GameManager.Instance._game.CurrentDate;
        DayOfWeek dayOfWeek = currentData.DayOfWeek;
        int thisWeekDay = (int)dayOfWeek;
        DateTime thisWeekStartDay = currentData.AddDays(-thisWeekDay);
        DateTime perivateWeekStartDay = thisWeekStartDay.AddDays(-7);

      
        if (e.time > thisWeekStartDay)
        {
            return EmailGroupType.ThisWeek;
        }
        else if (e.time > perivateWeekStartDay)
        {
            return EmailGroupType.PreviousWeek;
        }

        return EmailGroupType.ThisMonth;
   
    }

    void onEmailTypeValueChanged(int index)
    {
        AudioManager.Instance.PlayAudioEffect(AudioNameEnum.click1, false, 0);
        _currentEmailCategory = (EmailCategory)index;
        UpdateEmail();
        OpenLastEmail();
    }

    bool OnEmailItemUpdate(bool init,int index,GameObject obj)
    {
        if (index >= (int)EmailGroupType.Count)
            return false;

        UIEmailItemGroup group = obj.GetComponent<UIEmailItemGroup>();

        EmailGroupType type = (EmailGroupType)index;
        if (type == EmailGroupType.ThisWeek)
            group.Show( EmailGroupType.ThisWeek,init,this, _emailsDataThisWeek);
        else if (type == EmailGroupType.PreviousWeek)
            group.Show(EmailGroupType.PreviousWeek, init, this, _emailsDataPerviousWeek);
        else if (type == EmailGroupType.ThisMonth)
            group.Show(EmailGroupType.ThisMonth, init, this, _emailsDataThisMonth);

        if (_emailItemGroups.ContainsKey(type))
        {
            _emailItemGroups[type] = group;
        }
        else
        {
            _emailItemGroups.Add(type, group);
        }
        return true;
    }

    EmailData OpenLastEmail()
    {
        EmailData em = null;
        //foreach (var e in _emailsData)
        //{
        //    if (!e.bRead)
        //    {
        //        em = e;
        //        break;
        //    }
        //    if (em != null)
        //        break;
        //}

        for (int i = 0; i< _emailsData.Count ; i++)
        {
            if (!_emailsData[i].bRead)
            {
                em = _emailsData[i];
                break;
            }
        }

        if(em != null)
            _emailItemGroups[GetEmailGroupType(em)].OpenEmail(em);

        return em;
    }

    EmailData OpenUnRespondEmail()
    {
        EmailData em = null;
        foreach (var e in GameManager.Instance._game._emailManager._email)
        {
            if (!e.Responed && e.bMustResponed)
            {
                em = e;
                break;
            }
            if (em != null)
                break;
        }

        if(em!=null)
            _emailItemGroups[GetEmailGroupType(em)].OpenEmail(em);

        return em;
    }

    public void OpenEmail(EmailData emailData)
    {
        if(_emailsData.Contains(emailData))
        {
            _emailItemGroups[GetEmailGroupType(emailData)].OpenEmail(emailData);
        }
        else
        {
            _emailType.value = 0;
            if (_emailsData.Contains(emailData))
                _emailItemGroups[GetEmailGroupType(emailData)].OpenEmail(emailData);
        }
    }

    public override void Reopen()
    {
        base.Reopen();

        UpdateEmail(false);

        if (null != _lastOpenedEmail)
        {
            _emailItemGroups[GetEmailGroupType(_lastOpenedEmail)].OpenEmail(_lastOpenedEmail);
        }
    }

    public void RefreshEmail()
    {
        _emails.Refresh();
    }

    public override void Close(params object[] argument)
    {
        base.Close(argument);
        _emailType.value = 0;
        EMEmail.EmailChangeDelegte = (Action)Delegate.Remove(EMEmail.EmailChangeDelegte, new Action(this.UpdateUnreadCount));
    }

    public override void Open(params object[] argument)
    {
        base.Open(argument);

        EMEmail.EmailChangeDelegte = (Action)Delegate.Remove(EMEmail.EmailChangeDelegte, new Action(this.UpdateUnreadCount));
        EMEmail.EmailChangeDelegte = (Action)Delegate.Combine(EMEmail.EmailChangeDelegte, new Action(this.UpdateUnreadCount));

        //email type
        Dropdown.OptionDataList dropData = new Dropdown.OptionDataList();
        dropData.options = new List<Dropdown.OptionData>();

        foreach (string s in Enum.GetNames(typeof(EmailCategory)))
        {
            string name = Language.Instance.GetText("STRINGS.UI.EMAIL.EMAILTYPE." + s.ToUpper());
            dropData.options.Add(new Dropdown.OptionData(name));
        }
        _emailType.ClearOptions();
        _emailType.AddOptions(dropData.options);
        _emailType.onValueChanged.AddListener(onEmailTypeValueChanged);
        _emailType.value = 0;
        _currentEmailCategory = (EmailCategory)_emailType.value;
        _emailItemGroups = new Dictionary<EmailGroupType, UIEmailItemGroup>();

        UpdateEmail();
    }

    void UpdateEmail(bool autoOpen = true)
    {
        _emailsData = GameManager.Instance._game._emailManager._email;

        if (_currentEmailCategory != EmailCategory.All)
        {
            _emailsData = new List<EmailData>();
            foreach (var item in GameManager.Instance._game._emailManager._email)
            {
                List<EmailData> emails = new List<EmailData>();
                if (item.category == _currentEmailCategory)
                {
                    _emailsData.Add(item);
                }
            }
        }

        UpdateUnreadCount();

        //email thisweek,previousweek,thismonth
        _emails.Reload((int)EmailGroupType.Count);

        if (_emailsData.Count > 0)
            _noMsg.gameObject.SetActive(false);
        else _noMsg.gameObject.SetActive(true);

        if (autoOpen)
        {
            //open last unread emial
            if (GameManager.Instance._game._emailManager.GetEmailUnreadCount() > 0)
            {
                _lastOpenedEmail = OpenLastEmail();
            }
            else if (GameManager.Instance._game._emailManager.GetEmaiUnRespondCount() > 0)
            {
                _lastOpenedEmail = OpenUnRespondEmail();
            }
            else
            {
                if (_emailsData.Count > 0)
                {
                    _emailItemGroups[GetEmailGroupType(_emailsData[0])].OpenEmail(_emailsData[0]);
                    _lastOpenedEmail = _emailsData[0];
                }
                else
                {
                    _lastOpenedEmail = null;
                }
            }
        }
    }
}
