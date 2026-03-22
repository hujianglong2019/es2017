using UnityEngine;
using UnityEngine.UI;
using System;
using System.Collections.Generic;

public class UITeamShowCupSponsers : UIBase
{
    public Button _confirmBtn,_closeBtn;
    public UIScrollView2 _contractItem;

    private int _selectIndex = 0;
    private int LastSelectIndex = 0;
    private GameObject LastItem;
    private List<LuaManager.CfgCupSponser> UseCupSponsers;//随机出来的可以使用的几个赞助。赞助个数由积分决定。
    private int CupSponsorType = 0;
    // Use this for initialization

    protected override void Awake()
    {
        base.Awake();
        _contractItem.Init(new UIScrollView2.ItemUpdateDeleget(OnContractItem));
        _confirmBtn.OnClickWithAudio(AudioManager.Instance.PlayAudioEffectButtonEvent, AudioNameEnum.click1, Confirm);
        _closeBtn.OnClickWithAudio(AudioManager.Instance.PlayAudioEffectButtonEvent, AudioNameEnum.click1, Close);
    }

    bool OnContractItem(bool init, int index, GameObject item)
    {
        if (init)
            return false;

        if (index >= UseCupSponsers.Count)
            return false;

        item.gameObject.name = index.ToString();

        item.GetComponent<UITeamCupSponserItem>()._select.SetActive(false);
        if (index == _selectIndex)
            Onclick(item);

        item.GetComponent<UITeamCupSponserItem>().ShowItem(UseCupSponsers[index]);
        item.GetComponent<Button>().OnClickWithAudio(AudioManager.Instance.PlayAudioEffectButtonEvent, AudioNameEnum.click1, delegate { Onclick(item); });
        return true;
    }

    public override void Open(params object[] argument)
    {
        base.Open(argument);

        int type = (int)argument[0];
        ShowCupSponsers(type);

        if (UseCupSponsers.Count == 0)
        {
            Close();
            return;
        }
        _contractItem.Reload(UseCupSponsers.Count);
    }

    void ShowCupSponsers(int btnType)
    {
        CupSponsorType = btnType;
        _selectIndex = 0;
        LastSelectIndex = 0;

        UseCupSponsers = new List<LuaManager.CfgCupSponser>();

        if (btnType == 1)
        {
            for (int i = 0; i < GameManager.Instance._game._sponsorManager._refreshCupsponsors1.Count; i++) //拿到manager中存好的刷新赞助
            {
                LuaManager.CfgCupSponser cup = LuaManager.Instance._cupSponser[GameManager.Instance._game._sponsorManager._refreshCupsponsors1[i]];
                UseCupSponsers.Add(cup);
            }
        }
        else
        {
            for (int i = 0; i < GameManager.Instance._game._sponsorManager._refreshCupsponsors2.Count; i++) //拿到manager中存好的刷新赞助
            {
                LuaManager.CfgCupSponser cup = LuaManager.Instance._cupSponser[GameManager.Instance._game._sponsorManager._refreshCupsponsors2[i]];
                UseCupSponsers.Add(cup);
            }
        }

    }

    void Onclick(GameObject go)
    {
        int index = int.Parse(go.name);
        _selectIndex = index;

        go.GetComponent<UITeamCupSponserItem>()._select.SetActive(true);
        if (LastSelectIndex != _selectIndex && LastItem != null)
            LastItem.GetComponent<UITeamCupSponserItem>()._select.SetActive(false);

        LastSelectIndex = _selectIndex;
        LastItem = go;
    }

    void Confirm()
    {
        if (CupSponsorType == 1)
        {
            GameManager.Instance._game._sponsorManager._cupSponsors[0].id = UseCupSponsers[_selectIndex].id;
            GameManager.Instance._game._sponsorManager._cupSponsors[0].level = UseCupSponsers[_selectIndex].region;
            GameManager.Instance._game._sponsorManager._cupSponsors[0]._leftCount = UseCupSponsers[_selectIndex].time;
            GameManager.Instance._game._sponsorManager._firstChooseCup[0] = false;
        }
        else
        {
            GameManager.Instance._game._sponsorManager._cupSponsors[1].id = UseCupSponsers[_selectIndex].id;
            GameManager.Instance._game._sponsorManager._cupSponsors[1].level = UseCupSponsers[_selectIndex].region;
            GameManager.Instance._game._sponsorManager._cupSponsors[1]._leftCount = UseCupSponsers[_selectIndex].time;
            GameManager.Instance._game._sponsorManager._firstChooseCup[1] = false;
        }


        Close();
        UIManager.Instance.GetUI(UIModelName.GameMain, UIManager.CanvasType.normal).GetComponent<UIGameMain>().CalculateSponsorCount();//刷新赞助按钮上的小红点
        UIManager.Instance.RefreshActiveUI();
    }

    void Close()
    {
        UIManager.Instance.Command(UIOperation.Hide, UIModelName.TeamShowCupSponsers, UIManager.CanvasType.top);
    }

}
