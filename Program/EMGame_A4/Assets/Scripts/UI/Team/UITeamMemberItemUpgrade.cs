using UnityEngine;
using UnityEngine.UI;
using System;
using System.Collections;
using System.Collections.Generic;
using LuaInterface;
using XL.Game.Language;

public class UITeamMemberItemUpgrade : MonoBehaviour
{
    private EMTeamMember _member;
    public Text _msg;
    public Button _finishButton;
    private EMDialogEvent _potentialComeEndDialogEvent, _potentialComeDialogEvent;

    void Awake()
    {
        _finishButton.OnClickWithAudio(AudioManager.Instance.PlayAudioEffectButtonEvent, AudioNameEnum.click1, OnClickFinishMsg);
    }

    public void Show(EMTeamMember member)
    {
        _member = member;
        Utility.SetActive(this.gameObject, false);
        if (!member.IsPlayerMember() || member.upgradeData.state == MemberUpgradeState.Failed || member.upgradeData.state == MemberUpgradeState.No)
        {
            return;
        }

        //正在突破
        if(member.upgradeData.state == MemberUpgradeState.Doing)
        {
            LuaManager.CfgTeamMemberClaim upgradeClaim = _member.GetUpgradeClaim();
            if (null != upgradeClaim)
            {
                Utility.SetActive(this.gameObject, true);
                _msg.text = upgradeClaim.GetDesc(_member._data.game,_member._data.nation);
                _finishButton.gameObject.SetActive(false);
            }
        }
        //完成突破
        else if(member.upgradeData.state == MemberUpgradeState.Success)
        {
            LuaManager.CfgTeamMemberClaim upgradeClaim = _member.GetUpgradeClaim();
            if (null != upgradeClaim)
            {
                _msg.text = upgradeClaim.GetDesc(_member._data.game, _member._data.nation);
                foreach (var data in GameManager.Instance._game._dialogEventManager._dialogEvents)
                {
                    if (data.senderID == _member._data.id && data.type == EMDialogDataType.PotentialComeEnd)
                    {
                        Utility.SetActive(this.gameObject, true);
                        _potentialComeEndDialogEvent = data;
                        _finishButton.gameObject.SetActive(true);
                    }
                }
            }
        }
    }

    void OnClickFinishMsg()
    {
        if (_potentialComeEndDialogEvent != null)
            UIManager.Instance.Command(UIOperation.Show, UIModelName.DialogSystem, UIManager.CanvasType.top, _potentialComeEndDialogEvent);
    }
}
