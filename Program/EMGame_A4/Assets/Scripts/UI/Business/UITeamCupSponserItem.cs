using UnityEngine;
using UnityEngine.UI;
using System.Text;
using System;
using XL.Game.Language;

public class UITeamCupSponserItem : MonoBehaviour
{
    public Image _icon;
    public Text _name;
    public UIOverallStar _itemStar;
    public Text _timeCount;
    public Text[] _rankRequirement;
    public Text[] _pirze;
    public GameObject _item;
    public GameObject _select;
    public GameObject _askBtn;
    public GameObject _tipText;
    public GameObject _trueSponser;

    public GameObject _currentRegion;

    //private LuaManager.CfgCupSponser CupSponser;

    // Use this for initialization
    void Start()
    {

    }
    public void ShowItem(EMSponsorManager.CupSponsorData CupSponsorData, int cupRegion = 0)
    {
        LuaManager.CfgCupSponser sponsor = LuaManager.Instance._cupSponser[CupSponsorData.id];

        ShowItem(sponsor, cupRegion);

        if (null != _timeCount)
        {
            _timeCount.text = CupSponsorData._leftCount + Language.Instance.GetText("STRINGS.UI.SPONSOR.CUPTIMES");
        }
    }

    public void ShowItem(LuaManager.CfgCupSponser sponsor, int cupRegion = 0)
    {
        //CupSponser = new LuaManager.CfgCupSponser();
        //CupSponser = sponser;
        if(null != _icon)
            _icon.sprite = ResourceManager.FindSprite("UI/UISponsorLogo/SponsorLogo", sponsor.icon);

        if(null != _trueSponser)
        {
            if (sponsor.sponsorId > 100)
                Utility.SetActive(_trueSponser, true);
            else Utility.SetActive(_trueSponser, false);
        }

        if(null != _name)
            _name.ShowText(sponsor.name);

        if(null != _itemStar)
            _itemStar.Show(1,sponsor.level/5f,5);

        for (int i = 0; i < 4; i++)
        {
            _rankRequirement[i].ShowText(RequirementString(sponsor.requirment[i]));
            _pirze[i].text = Utility.GetMoneyWithSymbol(Convert.ToInt64(sponsor.prize[i]), GameConst.CurrencyType(), false);
        }

        if (null != _timeCount)
        {
            _timeCount.text = sponsor.time + Language.Instance.GetText("STRINGS.UI.SPONSOR.CUPTIMES");
        }

        if(null != _currentRegion)
        {
            if(cupRegion >= 1)
            {
                _currentRegion.SetActive(true);
                _currentRegion.transform.localPosition = _rankRequirement[cupRegion - 1].transform.parent.localPosition;
            }
            else
            {
                _currentRegion.SetActive(false);
            }
        }
    }

    string RequirementString(int req)
    {
        string str = "";
        if (req == 1)
            str = "STRINGS.UI.SPONSOR.CUP1ST";
        else if(req == 2)
            str = "STRINGS.UI.SPONSOR.CUP2ND";
        else if (req == 3)
            str = "STRINGS.UI.SPONSOR.CUP3RD";
        else if (req == 4)
            str = "STRINGS.UI.SPONSOR.CUP4TH";
        else if (req == 8)
            str = "STRINGS.UI.SPONSOR.CUP8TH";
        else if (req == 16)
            str = "STRINGS.UI.SPONSOR.CUP16TH";
        return str;
    }
}
