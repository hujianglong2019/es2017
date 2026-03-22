using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.UI;

public class UICareerSkillItem : MonoBehaviour
{
    public Image _icon;
    public Text _name;
    public Text _cost;
    public UICareerSkillHint _hint;

    public void Show(uint skill)
    {
        CfgCareerTalent cfg = GameManager.Instance._careerGame._talentManager.GetTalent(skill);
        if(null != cfg)
        {
            _icon.sprite = cfg._imageIcon;
            _name.text = XL.Game.Language.Language.Instance.GetText(cfg._name);

            if(null != _cost)
                _cost.text = XL.Game.Language.Language.Instance.GetText("STRINGS.UI.CAREERUI.STATUS.SPIRIT") + " " + cfg._cost;

            if (null != _hint)
                _hint.SetSkill(skill);
        }
    }
}
