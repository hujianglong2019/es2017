using UnityEngine;
using UnityEngine.UI;
using System.Collections;
using System.Collections.Generic;
using XL.Game.Language;
    

public class UITeamMemberBeforeListingOrFire : UIBase {

    public delegate void UIDialogCallBack(UIDialogBtnStat stat);

    protected UIDialogCallBack _callback;

    protected EMTeamMember _sellmember;
    protected List<EMTeamMember> _discontentPlayers;
    protected List<LuaManager.CfgTeamMemberClaim> _cfgTeamMemberClaim;

    public UIScrollViewLayoutGroup _discontentPlayersView;
    public Button _cancel;
    public Button _ok;

    protected override void Awake()
    {
        base.Awake();
        _cancel.OnClickWithAudio(AudioManager.Instance.PlayAudioEffectButtonEvent, AudioNameEnum.click1, OnCancel);
        _ok.OnClickWithAudio(AudioManager.Instance.PlayAudioEffectButtonEvent, AudioNameEnum.click1, OnOK);
    }

    bool UpdateItem(int index,GameObject item)
    {
        if(index>= _discontentPlayers.Count)
        return false;

        item.transform.GetChild(0).GetComponent<UITeamMemberItem>().Show(_discontentPlayers[index]);
        item.transform.GetChild(1).GetComponent<UIContractPlayerItem>().Show(_cfgTeamMemberClaim[index].GetDesc(_discontentPlayers[index]._data.game, _discontentPlayers[index]._data.nation),false);

        return true;
    }

    public void OnOK()
    {
        UIManager.Instance.Command(UIOperation.Hide, UIModelName.TeamMemberBeforeListingOrSell, UIManager.CanvasType.top);

        if (_callback != null)
            _callback(UIDialogBtnStat.ok);
    }

    public void OnCancel()
    { 
        UIManager.Instance.Command(UIOperation.Hide, UIModelName.TeamMemberBeforeListingOrSell, UIManager.CanvasType.top);

        if (_callback != null)
            _callback(UIDialogBtnStat.cancel);
    }

    public override void Open(params object[] argument)
    {
        base.Open(argument);

        _callback = argument[0] as UIDialogCallBack;
        _discontentPlayers = argument[1] as List<EMTeamMember>;
        _cfgTeamMemberClaim = argument[2] as List<LuaManager.CfgTeamMemberClaim>;
        _discontentPlayersView.Init(new UIScrollViewLayoutGroup.ItemUpdateDeleget(UpdateItem), _discontentPlayers.Count);

    }

}
