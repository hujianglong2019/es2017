using UnityEngine;
using UnityEngine.UI;
using System.Collections;
using TMPro;
using XL.Game.Language;

public class UIMapSkillFpsItem : MonoBehaviour
{
    public Text _name;
    public UICustomProgressBarSplit _level;
    public Image _icon;
    public Image _map;

    public GameObject _select;
    public GameObject _confict;

    public void Show(EMTeamMember.FpsSkill skill)
    {
        LuaManager.CfgPlayerFpsSkill cfg = LuaManager.Instance.GetFPSSkill(skill.skillID);
        Show(cfg);

        if(_map!=null)
        {
            if (GameManager.Instance._game.FpsMapDatas.ContainsKey(skill.mapID))
            {
                _map.sprite = GameManager.Instance._game.FpsMapDatas[skill.mapID].mapSprite;
            }
            else
            {
                _map.sprite =  ResourceManager.FindSprite("UI/common2", "icon_picture");
            }
        }
    }

    public void Show(LuaManager.CfgPlayerFpsSkill cfg)
    {
        if (null != _name)
            _name.ShowText(cfg.name);

        if (_level != null)
            _level.Show((float)cfg.level / 5f);

        if(_icon!=null)
        {
            Sprite ic = ResourceManager.FindSprite("UI/fps", cfg.icon.Replace(".png", ""));
            if(ic==null)
                ic = ResourceManager.FindSprite("UI/common2","icon_picture");
            _icon.sprite = ic;
        }

        Utility.SetActive(gameObject, true);
    }

    public void Select(bool value)
    {
        if (_select != null)
            Utility.SetActive(_select, value);
    }

    public void Confict(bool value)
    {
        if (_confict != null)
            Utility.SetActive(_confict, value);
    }

}
