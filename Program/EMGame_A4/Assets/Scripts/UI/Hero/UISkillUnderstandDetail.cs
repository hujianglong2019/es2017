using UnityEngine;
using UnityEngine.UI;
using System.Collections;
using TMPro;

public class UISkillUnderstandDetail : UIAnchoredPanel
{
    public RectTransform _rectTransform;
    public UITeamTacticsDevelopHereIcon _skillItem;
    public Text _type;
    public Text _name;
    public Text _desc;
    public UIHeroMember _hero;

    public void Show(EMTeamMember.MemberSkillItem skillItem, RectTransform target)
    {
        if (null == _self)
            _self = GetComponent<RectTransform>();

        _target = target;

        _skillItem.Show(skillItem);

        _type.text = skillItem.GetTypeName();
        _name.text = skillItem.GetName();
        _desc.text = skillItem.GetDesc();

        if(skillItem.type == EMMobaUnderstandType.HeroSpecified)
        {
            Utility.SetActive(_hero.gameObject, true);
            _hero.ShowHero(int.Parse(skillItem.param));
            _rectTransform.sizeDelta = new Vector2(_rectTransform.sizeDelta.x, 500);
        }
        else
        {
            Utility.SetActive(_hero.gameObject, false);
            _rectTransform.sizeDelta = new Vector2(_rectTransform.sizeDelta.x, 260);
        }
    }
}
