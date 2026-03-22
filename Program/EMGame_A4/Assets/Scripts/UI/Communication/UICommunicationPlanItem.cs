using UnityEngine;
using UnityEngine.UI;
using System;
using System.Collections;

public class UICommunicationPlanItem : MonoBehaviour
{
    public GameObject _money, _exp, _skill;
    public Text _expPosition;
    public Text _skillPosition;
    //public Image _skillIcon;
    public UITeamTacticsDevelopHereIcon _skillIcon;

    public void Show(ClubCommunicationInterest interest)
    {
        _money.SetActive(false);
        _exp.SetActive(false);
        _skill.SetActive(false);

        switch(interest.type)
        {
            case CommunicationResourceType.Money:
                _money.SetActive(true);
                break;
            case CommunicationResourceType.Exp:
                _exp.SetActive(true);
                _expPosition.ShowText(GameManager.Instance._game.gameType.ToString().ToLower() + "." + (GameManager.Instance._game.gameType == EMGameType.MOBA ? Enum.GetNames(typeof(EMGamePositionMoba))[interest.index] : Enum.GetNames(typeof(EMGamePositionFPS))[interest.index]));
                break;
            case CommunicationResourceType.Skill:
                _skill.SetActive(true);
                _skillPosition.ShowText(GameManager.Instance._game.gameType.ToString().ToLower() + "." + (GameManager.Instance._game.gameType == EMGameType.MOBA ? Enum.GetNames(typeof(EMGamePositionMoba))[interest.index] : Enum.GetNames(typeof(EMGamePositionFPS))[interest.index]));
                string[] param = interest.param.Split('_');
                EMMobaUnderstandType type = (EMMobaUnderstandType)Enum.Parse(typeof(EMMobaUnderstandType), param[0]);
                _skillIcon.Show(new EMTeamMember.MemberSkillItem(type, 0, param.Length > 1 ? param[1] : null));
                //if(type == EMMobaUnderstandType.HeroCharacter)
                //{
                //    _skillIcon.sprite = ResourceManager.FindSprite("skill", "icon_character_" + param[1]);
                //}
                //else if(type == EMMobaUnderstandType.HeroSpecified)
                //{
                //    LuaManager.CfgChampions hero = LuaManager.Instance._cfgGetHeroData(int.Parse(param[1]));
                //    _skillIcon.sprite = ResourceManager.GetherosHeadDataTexture("HerosData", hero.image,Vector2.zero);
                //}
                //else
                //{
                //    _skillIcon.sprite = ResourceManager.FindSprite("skill", "icon_skill_" + type.ToString());
                //}
                break;
        }
    }
}
