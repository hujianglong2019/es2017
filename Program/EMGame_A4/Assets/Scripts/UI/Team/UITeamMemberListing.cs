using UnityEngine;
using UnityEngine.UI;
using System.Collections;
using XL.Game.Language;
    

public class UITeamMemberListing : UIBase {

    public delegate void UIDialogCallBack(UIDialogBtnStat stat,long lisingPrice, int index);

    protected UIDialogCallBack _callback;
    protected EMTeamMember _member;
    protected long _inputValue;
    protected int _index;
    protected long[] _values;

    //public UIMoneyInputField _moneyInput;
    //public Text _tip;
    public Button _cancel;
    public Button _ok;
    public Button[] _listingValueBtns;

    private bool _init = false;

    protected override void Awake()
    {
        base.Awake();
        _cancel.OnClickWithAudio(AudioManager.Instance.PlayAudioEffectButtonEvent, AudioNameEnum.click1, OnCancel);
        _ok.OnClickWithAudio(AudioManager.Instance.PlayAudioEffectButtonEvent, AudioNameEnum.click1, OnOK);
    }

    public void ChangeListingValue(int index)
    {
        if (_init)
            AudioManager.Instance.PlayAudioEffect(AudioNameEnum.click1, false, 0);
        for (int i = 0; i < _listingValueBtns.Length; i++)
        {
            _listingValueBtns[i].interactable = index < 0 ? true : i != index;
        }

        if (index >= 0)
        {
            _inputValue = _values[index];
            _index = index;
        }
    }

    public void OnOK()
    {
        UIManager.Instance.Command(UIOperation.Hide, UIModelName.TeamMemberListing, UIManager.CanvasType.top);

        if (_callback != null)
            _callback(UIDialogBtnStat.ok, _inputValue, _index);
    }

    public void OnCancel()
    {
        UIManager.Instance.Command(UIOperation.Hide, UIModelName.TeamMemberListing, UIManager.CanvasType.top);

        if (_callback != null)
            _callback(UIDialogBtnStat.cancel,0, 0);
    }


    public override void Open(params object[] argument)
    {
        base.Open(argument);

        if(argument.Length>0 && argument[0] is UIDialogCallBack && argument[1] is EMTeamMember)
        {
            _callback = argument[0] as UIDialogCallBack;
            _member = argument[1] as EMTeamMember;
            _inputValue = _member.PlayerValue;


            float[] actor = LuaManager.Instance.GetTransferSetting("factorLisingPrice").value;

            _values = new long[actor.Length];
            for (int i = 0; i < _values.Length; i++)
            {
                _values[i] = System.Convert.ToInt64(_member.PlayerValue * actor[i]);
                _listingValueBtns[i].GetComponentInChildren<Text>().text = Utility.GetMoneyWithSymbolNoFormat(_values[i]);
            }

            _init = false;
            ChangeListingValue(0);
            _init = true;
        }
    }

}
