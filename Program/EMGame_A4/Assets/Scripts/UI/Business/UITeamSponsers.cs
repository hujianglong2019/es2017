using UnityEngine;
using UnityEngine.UI;
using System;
using XL.Game.Language;
using System.Collections.Generic;

public class UITeamSponsers : MonoBehaviour
{
    public UIOverallStar _cupStar;
    public UIOverallStar _leagueStar;
    public UITeamCupSponserItem[] _cupSponserItems;
    public Text[] _sponsorCount;
    public UITeamLeagueSponserItem _leagueSponserItem;

    public Button _askCupBtn1;
    public Button _askCupBtn2;
    public Button _askLeagueBtn;
 
    private int MyAttractLevel;
    private int MyIntergral;

    void Awake()
    {
        _askCupBtn1.OnClickWithAudio(AudioManager.Instance.PlayAudioEffectButtonEvent, AudioNameEnum.click1, delegate { ShowSponserSelect(1); });
        _askCupBtn2.OnClickWithAudio(AudioManager.Instance.PlayAudioEffectButtonEvent, AudioNameEnum.click1, delegate { ShowSponserSelect(2); });
    }

    public void Show()
    {
        MyIntergral = GameManager.Instance._game.GetCupSponsorScore(GameManager.Instance._game.CurrentDate);
        foreach (var item in LuaManager.Instance._cupIntergral)//通过三个月内的杯赛积分拿到对应的赞助吸引力等级
        {
            if (item.Value.inter[0] <= MyIntergral && MyIntergral <= item.Value.inter[1])
                MyAttractLevel = item.Key;
        }
        _cupStar.Show(1, MyAttractLevel / 5f,5);
        _leagueStar.Show(1, GameManager.Instance._game._sponsorManager.GetLeagueSponsorAttractive().attractive / 5f, 5);
        for (int i = 0; i < GameManager.Instance._game._sponsorManager._cupSponsors.Length; i++)
        {
            if (GameManager.Instance._game._sponsorManager._cupSponsors[i].id != 0)
            {
                _cupSponserItems[i].ShowItem(GameManager.Instance._game._sponsorManager._cupSponsors[i]);
                _cupSponserItems[i]._item.SetActive(true);
                _cupSponserItems[i]._askBtn.SetActive(false);
                _sponsorCount[i].transform.parent.gameObject.SetActive(false);
                _cupSponserItems[i]._tipText.SetActive(false);
            }
            else
            {
                _cupSponserItems[i]._item.SetActive(false);
                if (i == 0)//显示ITEM上的刷新赞助个数，小红点
                {
                    if (GameManager.Instance._game._sponsorManager._refreshCupsponsors1.Count > 0)//判断是否可选择，否则不必刷新小红点
                    {
                        _askCupBtn1.gameObject.SetActive(true);
                        _askCupBtn1.interactable = true;
                        _sponsorCount[i].transform.parent.gameObject.SetActive(true);
                        _sponsorCount[i].text = GameManager.Instance._game._sponsorManager._refreshCupsponsors1.Count.ToString();
                    }
                    else
                    {
                        _askCupBtn1.interactable = false;
                        _sponsorCount[i].transform.parent.gameObject.SetActive(false);
                    }
                }
                else
                {
                    if (GameManager.Instance._game._sponsorManager._refreshCupsponsors2.Count > 0)
                    {
                        _askCupBtn2.gameObject.SetActive(true);
                        _askCupBtn2.interactable = true;
                        _sponsorCount[i].transform.parent.gameObject.SetActive(true);
                        _sponsorCount[i].text = GameManager.Instance._game._sponsorManager._refreshCupsponsors2.Count.ToString();
                    }
                    else
                    {
                        _askCupBtn2.interactable = false;
                        _sponsorCount[i].transform.parent.gameObject.SetActive(false);
                    }
                }
                    
                if (GameManager.Instance._game.CurrentDate.Day >= 1 && GameManager.Instance._game.CurrentDate.Month > GameManager.Instance._game._sponsorManager._cupSponsors[i]._finishTime.Month)
                {
                    _cupSponserItems[i]._askBtn.SetActive(true);
                    _cupSponserItems[i]._tipText.SetActive(false);
                }
                //else
                //{
                //    if (!GameManager.Instance._game._sponsorManager._firstChooseCup[i])//第一次选择杯赛赞助做特殊处理。
                //    {
                //        _cupSponserItems[i]._askBtn.SetActive(false);
                //        _cupSponserItems[i]._tipText.SetActive(true);
                //    }
                //    else
                //    {
                //        _cupSponserItems[i]._askBtn.SetActive(true);
                //        _cupSponserItems[i]._tipText.SetActive(false);
                //    }
                //}
            }
            
        }


        //CheakLeagueSponsor();
        if (GameManager.Instance._game._sponsorManager._sponsorContractId != 0)
        {
            LuaManager.CfgSponsorContract contractData = LuaManager.Instance.GetSponsorContract(GameManager.Instance._game._sponsorManager._sponsorContractLevel, GameManager.Instance._game._sponsorManager._sponsorContractId);
            _leagueSponserItem.ShowItem(contractData);
            _leagueSponserItem._item.SetActive(true);
        }
        else
            _leagueSponserItem._item.SetActive(false);
    }

    void ShowSponserSelect(int btnType)
    {
        UIManager.Instance.Command(UIOperation.Show, UIModelName.TeamShowCupSponsers, UIManager.CanvasType.top, btnType);
    }

}