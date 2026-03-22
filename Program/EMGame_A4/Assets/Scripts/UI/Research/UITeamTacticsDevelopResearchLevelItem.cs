using UnityEngine;
using UnityEngine.UI;
using System.Collections;

public class UITeamTacticsDevelopResearchLevelItem : MonoBehaviour
{
    public Image _icon;
    public Text _levelText;
    public Image _levelBg;
    public GameObject _select, _locked;
    public Text _lockText;

    public void Show(int level, string hero, EMTeamMember member, bool selected)
    {
        Utility.SetActive(gameObject, true);
        Utility.SetActive(_select, selected);
        Utility.SetActive(_locked, false);

        int heroID = 0;

        if(int.TryParse(hero, out heroID))
        {
            ShowLevel(level);
            LuaManager.CfgChampions cfgHero = LuaManager.Instance._cfgGetHeroData(heroID);
            _icon.sprite = ResourceManager.GetherosHeadDataTexture("HerosData", cfgHero.image, Vector2.zero);
        }
        else
        {
            if(level <= 3)
            {
                ShowLevel(level);
                _icon.sprite = ResourceManager.FindSprite("skill", "icon_character_" + hero);
            }
            else
            {
                Utility.SetActive(gameObject, false);
                return;
            }
        }

        float requireStar = LuaManager.Instance.GetMobaSkillLevelStarLimit(level);
        if(member.OverallStar < requireStar)
        {
            Utility.SetActive(_locked, true);
            _lockText.text = string.Format(XL.Game.Language.Language.Instance.GetText("STRINGS.UI.RESEARCH.NEEDPLAYERSTAR"), requireStar.ToString());
        }
    }

    void ShowLevel(int level)
    {
        _levelText.ShowText("STRINGS.UI.MOBA_BP.HEROLEVEL" + level);
        _levelBg.color = UIHeroPoolItem.GetColorByHeroLevel(level);
    }
}
