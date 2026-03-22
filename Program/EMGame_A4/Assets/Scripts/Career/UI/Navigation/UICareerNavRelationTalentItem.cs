using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.UI;

public class UICareerNavRelationTalentItem : MonoBehaviour
{
    public Image _heart;
    public Text _level;
    public Text _name;
    public Text _desc;

    public void Show(CfgCareerNPCRelationTalent relationTalent, int relationLevel)
    {
        _level.text = relationTalent._level.ToString();
        if(relationLevel < relationTalent._level)
        {
            _heart.color = Color.gray;
            _name.text = _desc.text = "???";
        }
        else
        {
            _heart.color = new Color(144f/255, 58f/255, 74f/255);

            if (null != relationTalent._talent)
            {
                CfgCareerTalent cfgTalent = GameManager.Instance._careerGame._talentManager.GetTalent(relationTalent._talent.ID);
                if (null != cfgTalent)
                {
                    _name.text = LanguageManager.Instance.GetText(cfgTalent._name) + "(" + LanguageManager.Instance.GetText("STRINGS.UI.CAREERUI.TEAMMEMBER.TALENT")+")";
                    _desc.text = EMCareerUtility.GetTalentDescription(cfgTalent);
                }
                else
                {
                    CfgCareerTalentSkillEffect cfgEffect = GameManager.Instance._careerGame._talentSkillEffectManager.GetSkillEffect(relationTalent._talent.ID);
                    if (null != cfgEffect)
                    {
                        _name.text = LanguageManager.Instance.GetText(cfgEffect._name)+"("+LanguageManager.Instance.GetText("STRINGS.UI.CAREERUI.RESEARCH.SKILLEFFECT")+")";
                        _desc.text = EMCareerUtility.GetTalentEffectDescription(cfgEffect);
                    }
                    else
                    {
                        _name.text = "???";
                        _desc.text = "null";
                    }
                }
            }
            else if(null != relationTalent._item)
            {
                _name.text = XL.Game.Language.Language.Instance.GetText("STRINGS.UI.CAREERUI.RELATION.ABILITY");
                _desc.text = EMCareerActionManager.GetActionDesc(relationTalent._item, true);
            }
        }
    }
}
