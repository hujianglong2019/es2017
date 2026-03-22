using UnityEngine;
using UnityEngine.UI;
using System;
using System.Collections;
using System.Collections.Generic;
using XL.Game.Language;

public class UIEmailItem : MonoBehaviour
{
    public Text _emailType;
    public Image _emailTypeColor;
    public Text _title;
    public Text _sender;
    public Text _date;
    public Image _bg;

    protected EmailData _data;
    protected UIEmail _uiEmail;

    public Color _normalColor;
    public Color _selectedColor;
    public Color _mustRespond;

    public Color _unreadTextColor;
    public Color _readTextColor;
    public Transform _contentTrans;

    void Awake()
    {
        this.GetComponent<Button>().OnClickWithAudio(AudioManager.Instance.PlayAudioEffectButtonEvent, AudioNameEnum.click1, OpenEmail);
    }

    public void Show(UIEmail UIEmail,EmailData data)
    {
        _data = data;
        _uiEmail = UIEmail;
        _title.ShowText(_data.GetTitle());

        if (_data.sender.StartsWith("Member"))
        {
            int id = 0;
            int.TryParse(_data.sender.Substring(6, _data.sender.Length - 6), out id);
            EMTeamMember member = GameManager.Instance._game.GetTeamMember(id);
            if (null != member)
            {
                _sender.ShowText(member._data.fullname);
            }
        }
        else if (_data.sender.StartsWith("Staff"))
        {
            int id = 0;
            int.TryParse(_data.sender.Substring(5, _data.sender.Length - 5), out id);
            EMStaff staff = GameManager.Instance._game.GetStaff(id);
            if (null != staff)
            {
                _sender.ShowText(staff._data.name);
            }
        }
        else if (_data.sender.StartsWith("Club"))
        {
            int id = 0;
            int.TryParse(_data.sender.Substring(4, _data.sender.Length - 4), out id);
            EMClub club = GameManager.Instance._game.GetClub(id);
            if(null != club)
            {
                _sender.ShowText(club._data.name);
            }
        }
        else if (_data.sender.Contains("SECRETARY") || string.IsNullOrEmpty(_data.sender))
        {
            _sender.ShowText(GameManager.Instance._game.Secretary._data.name);
        }
        else
        {
            _sender.ShowText(_data.sender);
        }

        if(data.time.Date == GameManager.Instance._game.CurrentDate.Date)
        {
            _date.ShowText("STRINGS.UI.EMAIL.COMMON.TODAY");
        }
        else
        {
            TimeSpan span = GameManager.Instance._game.CurrentDate.Subtract(data.time);
            int days = span.Days;
            string str = Language.Instance.GetText("STRINGS.UI.EMAIL.COMMON.DAYSAGO");
            str = string.Format(str, days.ToString());
            _date.ShowText(str);
        }

        if (_data.category== EmailCategory.All)
        {
            _emailType.gameObject.SetActive(false);
        }
        else
        {
            _emailType.gameObject.SetActive(true);
            _emailType.ShowText("STRINGS.UI.EMAIL.COMMON." + _data.category.ToString().ToUpper());
        }
        
        _emailTypeColor.color = UIEmail._emailTypeColor[(int)data.category];

        if(_uiEmail._selectedEmailData == _data)
        {
            _bg.color = _selectedColor;
        }
        else
        {
            _bg.color = _normalColor;
        }
          
        if (data.bMustResponed && !data.Responed)
        {
            _bg.color = _mustRespond;
        }

        if (_data.bRead)
        {
            _emailType.color = _readTextColor;
            _title.color = _readTextColor;
            _sender.color = _readTextColor;
            _date.color = _readTextColor;
        }
        else
        {
            _emailType.color = _unreadTextColor;
            _title.color = _unreadTextColor;
            _sender.color = _unreadTextColor;
            _date.color = _unreadTextColor;
        }
    }

    public void OpenEmail()
    {
        _uiEmail.LastOpenedEmail = _data;
        _uiEmail._content.ShowContent(_data);
        GameManager.Instance._game._emailManager.ReadEmail(_data);
        _uiEmail._selectedEmailData = _data;

        //先刷新，再赋予选择色
        _uiEmail.RefreshEmail();
        _bg.color = _selectedColor;
        //_contentTrans.localPosition = new Vector3(0, Math.Abs(this.transform.localPosition.y + _contentTrans.parent.parent.localPosition.y), 0);
        //_uiEmail.UpdateUnreadCount();
       
        if(_data.bMustResponed && !_data.Responed)
        {
            (UIManager.Instance.GetUI(UIModelName.GameMain, UIManager.CanvasType.normal) as UIGameMain).ShowContinue(true);
        }
        else
        {
            (UIManager.Instance.GetUI(UIModelName.GameMain, UIManager.CanvasType.normal) as UIGameMain).ShowContinue(false);
        }
    }

    void OnDisable()
    {
        if (null != _data && _data.bMustResponed && !_data.Responed)
        {
            UIBase main = UIManager.Instance.GetUI(UIModelName.GameMain, UIManager.CanvasType.normal);
            if(main==null)
            {
                main = UIManager.Instance.GetUI(UIModelName.GameMain, UIManager.CanvasType.top);
            }
            
            if(main!=null)
                (main as UIGameMain).ShowContinue(false);
        }
    }
}
