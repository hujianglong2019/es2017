using UnityEngine;
using UnityEngine.UI;
using System;
using System.Collections.Generic;
using System.Collections;
using XL.Game.Language;
using TMPro;

public class UIEmailContentCupSponsorRemind : UIEmailContentItem
{
    public Text _infoText;
    public UIScrollViewLayoutGroup _contractItem;
    protected Button _choose;

    private List<int> CupSponsors;

    bool OnContractItem(int index, GameObject item)
    {
        if (index >= (CupSponsors.Count - 1) / 3 + 1)
            return false;

        item.gameObject.name = index.ToString();

        LuaManager.CfgCupSponser sponsor1 = LuaManager.Instance._cupSponser[CupSponsors[index*3]];
        GameObject sponserItem1 = item.transform.GetChild(0).gameObject;
        sponserItem1.GetComponent<Image>().sprite = ResourceManager.FindSprite("UI/UISponsorLogo/SponsorLogo", sponsor1.icon);
        sponserItem1.transform.GetChild(0).GetComponent<Text>().ShowText(sponsor1.name);
        if(sponsor1.sponsorId > 100)
        {
            Utility.SetActive(sponserItem1.transform.GetChild(1).gameObject,true);
        }
        else
        {
            Utility.SetActive(sponserItem1.transform.GetChild(1).gameObject, false);
        }

        LuaManager.CfgCupSponser sponsor2 = LuaManager.Instance._cupSponser[CupSponsors[index * 3 +1]];
        GameObject sponserItem2 = item.transform.GetChild(1).gameObject;
        sponserItem2.GetComponent<Image>().sprite = ResourceManager.FindSprite("UI/UISponsorLogo/SponsorLogo", sponsor2.icon);
        sponserItem2.transform.GetChild(0).GetComponent<Text>().ShowText(sponsor2.name);
        if (sponsor2.sponsorId > 100)
        {
            Utility.SetActive(sponserItem2.transform.GetChild(1).gameObject, true);
        }
        else
        {
            Utility.SetActive(sponserItem2.transform.GetChild(1).gameObject, false);
        }

        LuaManager.CfgCupSponser sponsor3 = LuaManager.Instance._cupSponser[CupSponsors[index * 3 +2]];
        GameObject sponserItem3 = item.transform.GetChild(2).gameObject;
        sponserItem3.GetComponent<Image>().sprite = ResourceManager.FindSprite("UI/UISponsorLogo/SponsorLogo", sponsor3.icon);
        sponserItem3.transform.GetChild(0).GetComponent<Text>().ShowText(sponsor3.name);
        if (sponsor3.sponsorId > 100)
        {
            Utility.SetActive(sponserItem3.transform.GetChild(1).gameObject, true);
        }
        else
        {
            Utility.SetActive(sponserItem3.transform.GetChild(1).gameObject, false);
        }

        return true;
    }

    public override void ShowContent(UIEmailContent baseContent, EmailData data)
    {
        base.ShowContent(baseContent,data);
 
        CupSponsors = _data.data as List<int>;
        _contractItem.Init(new UIScrollViewLayoutGroup.ItemUpdateDeleget(OnContractItem), (CupSponsors.Count -1) /3 +1);

        _choose = _baseContent.GetButton(1);
        _choose.onClick.RemoveAllListeners();
        _choose.OnClickWithAudio(AudioManager.Instance.PlayAudioEffectButtonEvent, AudioNameEnum.click1, Choose);
        _choose.transform.GetChild(0).GetComponent<Text>().ShowText("STRINGS.UI.EMAIL.SPONSOR.SPONSORSELECT");
        _infoText.ShowText(_data.content);

    }

 
    void Choose()
    {
        base.OnClickConfirm();
        UIManager.Instance.Command(UIOperation.ShowStack, UIModelName.Business, UIManager.CanvasType.normal);
    }
}
