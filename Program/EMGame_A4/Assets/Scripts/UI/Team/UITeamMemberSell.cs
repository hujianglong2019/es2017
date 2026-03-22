using UnityEngine;
using UnityEngine.UI;
using System.Collections;
using XL.Game.Language;
    

public class UITeamMemberSell : UIBase {

    public delegate void UIDialogCallBack(UIDialogBtnStat stat);

    protected UIDialogCallBack _callback;
    protected EMTeamMember _member;
 
    public Button _cancel;
    public Button _ok;

    public Text _content;
    public Text _money;
    public Text _moneyTip;

    protected override void Awake()
    {
        base.Awake();
        _cancel.OnClickWithAudio(AudioManager.Instance.PlayAudioEffectButtonEvent, AudioNameEnum.click1, OnCancel);
        _ok.OnClickWithAudio(AudioManager.Instance.PlayAudioEffectButtonEvent, AudioNameEnum.click1, OnOK);
    }

    public void OnOK()
    {
        AudioManager.Instance.PlayAudioEffect(AudioNameEnum.click1, false, 0);
        UIManager.Instance.Command(UIOperation.Hide, UIModelName.TeamMemberSell, UIManager.CanvasType.top);

        if (_callback != null)
            _callback(UIDialogBtnStat.ok);
    }

    public void OnCancel()
    {
        AudioManager.Instance.PlayAudioEffect(AudioNameEnum.click1, false, 0);
        UIManager.Instance.Command(UIOperation.Hide, UIModelName.TeamMemberSell, UIManager.CanvasType.top);

        if (_callback != null)
            _callback(UIDialogBtnStat.cancel);
    }


    public override void Open(params object[] argument)
    {
        base.Open(argument);

        if(argument.Length>0 && argument[0] is UIDialogCallBack && argument[1] is EMTeamMember)
        {
            _callback = argument[0] as UIDialogCallBack;
            _member = argument[1] as EMTeamMember;

            string str = Language.Instance.GetText("sent.terminateplayer{0:s}");
            str = string.Format(str, Utility.GetMoneyWithSymbol(_member.GetPenatly(),GameConst.CurrencyType())) + "\n";
            _content.text = str;

            string str2 = Language.Instance.GetText("word.circulatingfundremaining:") + Utility.GetMoneyWithSymbol(GameManager.Instance._game._finance.CirculatingFund,GameConst.CurrencyType());
            _money.text = str2;

            if(_member.GetPenatly()> GameManager.Instance._game._finance.CirculatingFund)
            {
                _moneyTip.gameObject.SetActive(true);
                _ok.interactable = false;
            }
            else
            {
                _moneyTip.gameObject.SetActive(false);
                _ok.interactable = true;
            }
        }
    }

 
}
