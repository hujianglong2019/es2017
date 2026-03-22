using UnityEngine;
using UnityEngine.UI;
using System.Collections;
using XL.Game.Language;

public class UITeamRelationActivity : MonoBehaviour
{
    public Text _name;
    public Image _icon, _typeIcon;
    public Text _type, _desc;
    public Text _request, _number, _time, _cost;
    public UICustomProgressBarSplit _effect, _risk;

    public GameObject _select;

    [HideInInspector]
    public LuaManager.CfgTeamBuilding _teamBuilding;

    public void Show(int id, bool resetSelect = false)
    {
        Show(LuaManager.Instance.GetCfgTeamBuilding(id), resetSelect);
    }

    public void Show(LuaManager.CfgTeamBuilding teamBuilding, bool resetSelect = false)
    {
        if(null != teamBuilding)
        {
            _teamBuilding = teamBuilding;

            if (null != _name)
                _name.ShowText(teamBuilding.name);

            if (null != _icon)
                _icon.sprite = ResourceManager.FindSprite("UI",teamBuilding.icon);

            if (null != _typeIcon)
                _typeIcon.sprite = ResourceManager.FindSprite("UI", "TeamBuildingType_" + teamBuilding.type);

            if (null != _type)
                _type.ShowText("teambuilding." + teamBuilding.type.ToString().ToLower());

            if (null != _desc)
                _desc.ShowText(teamBuilding.description);

            if(null != _request)
            {
                string request = "";
                if (teamBuilding.scope.Length == 5)
                {
                    request = Language.Instance.GetText("STRINGS.UI.BUSINESS.ALL");
                }
                else
                {
                    for (int i = 0; i < teamBuilding.scope.Length; i++)
                    {
                        request += Language.Instance.GetText("STRINGS.CONFIG.TEAM_RELATION." + ((RelationState)teamBuilding.scope[i]).ToString().ToUpper()) + (i == teamBuilding.scope.Length - 1 ? "" : ",");
                    }
                }
                _request.text = request;
            }

            if(null != _number)
            {
                if(teamBuilding.memberCount[0] == teamBuilding.memberCount[1])
                    _number.text = teamBuilding.memberCount[0].ToString();
                else
                    _number.text = teamBuilding.memberCount[0].ToString() + "-" + teamBuilding.memberCount[1].ToString();
            }

            if(null != _time)
            {
                _time.text = teamBuilding.time + Language.Instance.GetText("STRINGS.UI.BUSINESS.DAYS");
            }

            if(null != _cost)
            {
                _cost.text = Utility.GetMoneyWithSymbol(teamBuilding.cost, GameConst.CurrencyType(), false);
            }

            if(null != _effect)
            {
                _effect.Show(teamBuilding.effect / 5f);
            }

            if(null != _risk)
            {
                _risk.Show(teamBuilding.risk / 5f);
            }

            gameObject.SetActive(true);
        }   

        if(resetSelect)
        {
            if(null != _select)
            {
                _select.SetActive(false);
            }
        }
    }

    public UIStaffCoachTeamBuildingPanel _detailPanel;
    public RectTransform _infoRect;

    public void OnInfoEnter()
    {
        if (null != _detailPanel)
        { 
            _detailPanel.Show(_infoRect, _teamBuilding);
        }
    }

    public void OnInfoExit()
    {
        if(null != _detailPanel)
        {
            _detailPanel.Hide();
        }
    }
}
