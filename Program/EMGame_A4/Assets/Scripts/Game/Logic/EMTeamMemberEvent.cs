using System;
using System.Collections.Generic;

 
public partial class EMTeamMember
{
    /// <summary>
    /// 选手事件管理
    /// </summary>
    public EMEventManager _teamMemberEventManager;

    /// <summary>
    /// 选手相关事件
    /// </summary>
    /// <returns></returns>
    public bool ContinueEvent()
    {
        if (null == _teamMemberEventManager)
            _teamMemberEventManager = new EMEventManager();

        _teamMemberEventManager.ContinueMember(this);
        return true;
    }

    /// <summary>
    /// 触发事件
    /// </summary>
    /// <param name="eventData"></param>
    /// <returns></returns>
    public bool EventBegin(LuaManager.CfgEvent eventData)
    {
        if (eventData.effects.Count > 0 && eventData.effects[0].Count > 0 && Enum.IsDefined(typeof(EMDialogDataType), eventData.effects[0][0].para[0])) //是对话
        {
            List<LuaManager.CfgEvent.Effect> effects = eventData.GetEffect(0);
            foreach (var effect in effects)
            {
                if (effect == null || effect.para.Count <= 0)
                {
                    Utility.LogError("LuaManager.CfgEvent cfg error! ID ==" + eventData.id.ToString());
                    return false;
                }

                if (!Enum.IsDefined(typeof(EMDialogDataType), effect.para[0]))
                {
                    Utility.LogError("LuaManager.CfgEvent cfg error! EMDialogDataType no " + effect.para[0]);
                    return false;
                }

                EMDialogDataType diglogType = (EMDialogDataType)Enum.Parse(typeof(EMDialogDataType), effect.para[0]);

                //写入情绪系统
                EMTeamMember.EventEmotion eventEm = null;

                if (eventData.id == EMEventID.MemberSalaryLow)
                {
                    if (IsHaveDiscontent(EventEmotionType.Salary))
                        return false;
                    eventEm = GetDiscontent(EventEmotionType.Salary, 0);
                    eventEm.param = MinExpectSalary;
                    eventEm.dialogType = diglogType;
                    GameManager.Instance._game._dialogEventManager.SendEventEmotion(this._data.id, eventEm);
                }
                else if (eventData.id == EMEventID.MemberLowAppearance)
                {
                    if (IsHaveDiscontent(EventEmotionType.MatchAmount))
                        return false;
                    eventEm = GetDiscontent(EventEmotionType.MatchAmount, 0);
                    eventEm.dialogType = diglogType;
                    GameManager.Instance._game._dialogEventManager.SendEventEmotion(this._data.id, eventEm);
                }
                else if (eventData.id == EMEventID.MemberDisappointSellPlayer)
                {
                    eventEm = GetDiscontent(EventEmotionType.SellPlayer, 0);
                    List<LuaManager.CfgTeamMemberClaim> teamMemberClaim = new List<LuaManager.CfgTeamMemberClaim>();
                    for (int k = 0; k < _data.teamClaim.Length; k++)
                    {
                        LuaManager.CfgTeamMemberClaim claim = LuaManager.Instance.GetTeamMemberClaim(_data.teamClaim[k]);
                        if (claim.type == EMTeamMemberClaimType.TeamMember)
                            teamMemberClaim.Add(LuaManager.Instance.GetTeamMemberClaim(_data.teamClaim[k]));
                    }

                    foreach (var claim in teamMemberClaim)
                    {
                        if (!IsClaimAchieve(this, GetTeam(), claim))
                        {
                            eventEm.param = claim.id;
                            break;
                        }
                    }
                    eventEm.dialogType = diglogType;
                    GameManager.Instance._game._dialogEventManager.SendEventEmotion(this._data.id, eventEm);
                }
                else if (eventData.id == EMEventID.MemberPotentialCome)
                {
                    if(!_sendMsgStartUpgrade)
                    {
                        _sendMsgStartUpgrade = true;
                        GameManager.Instance._game._dialogEventManager.SendPotentialCome(this, LuaManager.Instance.GetTeamMemberClaim(_data.upgradeClaim[upgradeData.level]));
                    }
                      
                }
                else if (eventData.id == EMEventID.MemberPotentialComeEnd)
                {
                    if(!_sendMsgSucceedToUpgrade)
                    {
                        _sendMsgSucceedToUpgrade = true;
                        GameManager.Instance._game._dialogEventManager.SendPotentialComeEnd(this, LuaManager.Instance.GetTeamMemberClaim(_data.upgradeClaim[upgradeData.level]));
                    }

                }

                return true;
            }
        }
        else //邮件
        {
            _teamMemberEventManager.SendEventEmail(eventData);
            return true;
        }
        return false;
    }
}