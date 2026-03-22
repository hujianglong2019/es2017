using UnityEngine;
using UnityEngine.UI;
using System.Collections;

public class UIHeroUnderstandItem : MonoBehaviour
{
    public Image _hero;
    public Text _number;

    public UIHeroUnderstandDetailHint _hint;

    public void Show(EMTeamMember.MemberSkillItem skillItem)
    {
        Show(skillItem.param);
    }

    public void Show(string hero)
    {
        int heroID = 0;
        if(int.TryParse(hero, out heroID))
        {
            LuaManager.CfgChampions cfg = LuaManager.Instance._cfgGetHeroData(heroID);
            _hero.sprite = ResourceManager.GetherosHeadDataTexture("HerosData", cfg.image, Vector2.zero);
        }
        else
        {
            _hero.sprite = ResourceManager.FindSprite("skill", "icon_character_" + hero);
        }

        if(null != _hint)
        {
            if(heroID > 0)
            {
                _hint.SetHero(heroID);
                Utility.SetActive(_hint.gameObject, true);
            }
            else
            {
                Utility.SetActive(_hint.gameObject, false);
            }       
        }
    }

    public void ShowNumber(int num)
    {
        if (null != _number)
            _number.text = num.ToString();
    }
}
