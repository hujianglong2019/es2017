using UnityEngine;
using UnityEngine.UI;
using System.Collections.Generic;

public class UICommunicationTradeItemAdd : UICommunicationTradeItemBase
{
    public Button _btnAddMoney;
    public Button _btnAddExp;
    public Button _btnAddSkill;

    private int _teamID1;
    private int _teamID2;
    private List<UICommunicationTrade.TradeData> _tradeList;

    void Awake()
    {
        _btnAddMoney.OnClickWithAudio(AudioManager.Instance.PlayAudioEffectButtonEvent, AudioNameEnum.click1, OnClickAddMoney);
        _btnAddExp.OnClickWithAudio(AudioManager.Instance.PlayAudioEffectButtonEvent, AudioNameEnum.click1, OnClickAddExp);
        _btnAddSkill.OnClickWithAudio(AudioManager.Instance.PlayAudioEffectButtonEvent, AudioNameEnum.click1, OnClickAddSkill);
    }

    void OnClickAddMoney()
    {
        UIManager.Instance.Command(UIOperation.ShowStack, UIModelName.CommunicationMoneyItemSelect, UIManager.CanvasType.normal, _teamID1, _teamID2, _tradeList);
    }

    void OnClickAddExp()
    {
        UIManager.Instance.Command(UIOperation.ShowStack, UIModelName.CommunicationExpItemSelect, UIManager.CanvasType.normal, _teamID1, _teamID2, _tradeList);
    }

    void OnClickAddSkill()
    {
        UIManager.Instance.Command(UIOperation.ShowStack, UIModelName.CommunicationSkillItemSelect, UIManager.CanvasType.normal, _teamID1, _teamID2, _tradeList);
    }

    public void Show(EMTeam t1,EMTeam t2, List<UICommunicationTrade.TradeData> tradeList)
    {
        Utility.SetActive(gameObject, true);
        _teamID1 = t1._data.id;
        _teamID2 = t2._data.id;
        _tradeList = tradeList;
    }
}
