using UnityEngine;
using UnityEngine.UI;
using UnityEngine.Events;
using UnityEngine.EventSystems;
using System;
using XL.Game.Language;

public class UICommunicationTrainItemTip : MonoBehaviour
{
    public Text _position;
    public Text _expLevel;
    public Image _expBg;
    public GameObject[] _skill;
    public UITeamTacticsDevelopHereIcon[] _skillIcon;
    public Text[] _skillLevel;
    public Image[] _skillLevelBg;

    public Text _positionTip;
    public Text _expTip;
    public Text[] _skillTip;
    public Text _tip;


    public void Show(int index, LuaManager.CfgCommunicationExp cfgExp, LuaManager.CfgCommunicationSkill cfgSkill)
    {
        string pos = GameManager.Instance._game.gameType.ToString().ToLower() + "." + (GameManager.Instance._game.gameType == EMGameType.MOBA ? Enum.GetNames(typeof(EMGamePositionMoba))[index] : Enum.GetNames(typeof(EMGamePositionFPS))[index]);
        pos = Language.Instance.GetText(pos);
        _position.ShowText(pos);

        ShowLevel(cfgExp.expLevel[index], _expLevel, _expBg);

        foreach (var item in _skill)
        {
            Utility.SetActive(item, false);
        }

        int num = 0;
        foreach (var item in cfgSkill.skillItems[index])
        {
            if(!item.type.Contains(EMMobaUnderstandType.NONE))
            {
                Utility.SetActive(_skill[num], false);
                ShowLevel(item.level[0], _skillLevel[num], _skillLevelBg[num]);
                _skillIcon[num].Show(new EMTeamMember.MemberSkillItem(item.type[0], 0, item.param[0]));

                string showTip = "";
                if (item.type.Contains(EMMobaUnderstandType.HeroCharacter))
                {
                    string heroname = Language.Instance.GetText("word.mcm_" + item.param[0].ToString());
                    string skillformat = Language.Instance.GetText("word.quicktraningfocushero{0:S}{1:S}");
                    showTip = string.Format(skillformat, heroname, GetShowLevelStr(item.level[0]));
                }
                else if (item.type.Contains(EMMobaUnderstandType.MeleeContinuous)
                    || item.type.Contains(EMMobaUnderstandType.MeleeBurst)
                    || item.type.Contains(EMMobaUnderstandType.RemotePoke)
                    || item.type.Contains(EMMobaUnderstandType.Support)
                    || item.type.Contains(EMMobaUnderstandType.Creeps)
                    || item.type.Contains(EMMobaUnderstandType.Harry))
                {
                    string skillname = Language.Instance.GetText("skillunderstand." + item.type[0].ToString());
                    string skillformat = Language.Instance.GetText("word.quicktraningfocusskill{0:S}{1:S}");
                    showTip = string.Format(skillformat, skillname, GetShowLevelStr(item.level[0]));
                }

                _skillTip[num].text = showTip;


                num++;
                if (num >= _skill.Length)
                    break;
            }
        }

 
        string expformat = Language.Instance.GetText("word.quicktraningfocusexp{0:S}{1:S}");
        expformat = string.Format(expformat, GetShowLevelStr(cfgExp.expLevel[index]), GetShowLevelStr2(cfgExp.expLevel[index]));
        _expTip.text = expformat;

        string positionPos = Language.Instance.GetText("word.quicktraningpositiontip{0:S}");
        positionPos = string.Format(positionPos, pos);
        _positionTip.text = positionPos;

        string focustip = Language.Instance.GetText("word.quicktraningfocustip{0:S}");
        focustip = string.Format(focustip, pos);
        _tip.text = focustip;
    }

    void ShowLevel(int level, Text text, Image bg)
    {
        switch(level)
        {
            case -1:
                text.ShowText("word.mcm_GoldNeedLow");
                bg.color = new Color(141 / 255f, 66 / 255f, 78 / 255f, 1);
                break;
            case 0:
                text.ShowText("word.mcm_GoldNeedMedium");
                bg.color = new Color(129 / 255f, 103 / 255f, 70 / 255f, 1);
                break;
            case 1:
                text.ShowText("word.mcm_GoldNeedHigh");
                bg.color = new Color(58 / 255f, 123 / 255f, 124 / 255f, 1);
                break;
        }
    }

    string GetShowLevelStr(int level)
    {
        switch (level)
        {
            case -1:
                return Language.Instance.GetText("word.mcm_GoldNeedLow");
            case 0:
                return Language.Instance.GetText("word.mcm_GoldNeedMedium");
            case 1:
                return Language.Instance.GetText("word.mcm_GoldNeedHigh");
        }

        return "";
    }

    string GetShowLevelStr2(int level)
    {
        switch (level)
        {
            case -1:
                return Language.Instance.GetText("word.outputlittle");
            case 0:
                return Language.Instance.GetText("word.outputnormal");
            case 1:
                return Language.Instance.GetText("word.outputhigh");
        }

        return "";
    }
}
