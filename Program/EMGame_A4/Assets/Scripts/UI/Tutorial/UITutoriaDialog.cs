using UnityEngine;
using UnityEngine.UI;
using UnityEngine.Events;
using System.Collections.Generic;
using XL.Game.Language;

public class UITutoriaDialog : UIBase {

    public Text _nameTxt;
    public UITextEffect _contentTxt;
    public Text _next_tip;

    public UIClubIcon _clubIcon;
    public Image _peopleImage;
    public Button _btnNext;
    public UnityAction OnClose;

    private List<string> _words;
    private string _wordFinishedFunction;//对话结束后的调用函数
    private GameObject _targetObj;
    private int _showIndex;

    protected override void Awake()
    {
        base.Awake();
        //_btnNext.OnClickWithAudio(AudioManager.Instance.PlayAudioEffectButtonEvent, AudioNameEnum.click1, OnNext);
    }

    public override void Open(params object[] argument)
    {
        base.Open(argument);

        _nameTxt.text = Language.Instance.GetText(GameManager.Instance._game.Secretary._data.name);
        int extensionIndex = GameManager.Instance._game.Secretary._data.head.LastIndexOf('.');
        if(extensionIndex>0)
        {
            string half = GameManager.Instance._game.Secretary._data.head.Substring(0, extensionIndex);
            half += "_halflength.png";
            _peopleImage.sprite = ResourceManager.GetPlayerLogo("SecretaryData", half);
        }
       
        if(_peopleImage.sprite==null)
        {
            _peopleImage.sprite = ResourceManager.GetPlayerLogo("SecretaryData", "secretary_1_halflength.png");
        }

        _words = argument[0] as List<string>;
        _clubIcon.ShowIcon(GameManager.Instance._game.GetPlayerClub());

        OnClose = null;
        if (argument.Length >= 2)
            OnClose = argument[1] as UnityAction;

        _wordFinishedFunction = "";
        if (argument.Length>=3)
            _wordFinishedFunction = argument[2] as string;

        _targetObj = null;
        if (argument.Length >= 4)
            _targetObj = argument[3] as GameObject;

        _showIndex = 0;

        OnNext();
    }

    protected override void Update()
    {
        base.Update();

        if (!_contentTxt.IsEnd)
        {
            _next_tip.color = new Color(_next_tip.color.r, _next_tip.color.g, _next_tip.color.b, 0f);
            return;
        }

        _next_tip.color = new Color(_next_tip.color.r, _next_tip.color.g, _next_tip.color.b, 1f);

        if (Input.anyKeyDown)
        {
            OnNext();
        }
        else if (Input.GetMouseButtonDown(0) || Input.GetMouseButtonDown(1))
        {
            OnNext();
        }
    }

    void OnNext()
    {
        if(_showIndex< _words.Count)
        {
            _contentTxt._textStr = Language.Instance.GetText(_words[_showIndex]);
            _contentTxt.ShowTypingEffect();
            _showIndex++;
        }
        else
        {
            CloseDialog();
        }
    }

    void CloseDialog()
    {
        UIManager.Instance.Command(UIOperation.Hide, this._modleName, this._canvasType);

        if (OnClose != null)
            OnClose();

        if(_targetObj!=null && _wordFinishedFunction != "" && _wordFinishedFunction!=null)
        {
            _targetObj.SendMessage(_wordFinishedFunction);
        }
    }

}
