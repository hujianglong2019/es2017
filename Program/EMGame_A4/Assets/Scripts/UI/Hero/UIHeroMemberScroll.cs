using UnityEngine;
using System.Collections.Generic;

public class UIHeroMemberScroll : MonoBehaviour
{
    public UIHeroMember _heroMember;

    public UIScalePanel _skillScalePanel;

    public List<UIHeroSkillItem> _heroSkills;

    public int heroID { get; private set; }

    public void Show(EMTeamMember member, int heroID, bool showSelect = false, UnityEngine.Events.UnityAction<int> selectCallback = null)
    {
        Utility.SetActive(gameObject, true);

        this.heroID = heroID;

        _heroMember.ShowHero(heroID);

        if (null != member)
        {
            List<EMTeamMember.MemberSkill> skills = member.IsPlayerMember() ? member.GetHeroSkill(heroID) : member.GetHeroSkillFade(heroID);

            for (int i = 0; i < skills.Count; i++)
            {
                if (i >= _heroSkills.Count)
                {
                    UIHeroSkillItem item = Instantiate(_heroSkills[0]);
                    item.transform.SetParent(_heroSkills[0].transform.parent);
                    item.transform.localScale = Vector3.one;
                    item.transform.localPosition = Vector3.zero;
                    item.rectTransform.anchoredPosition = _heroSkills[i - 1].rectTransform.anchoredPosition - new Vector2(0, _heroSkills[0].rectTransform.sizeDelta.y);
                    _heroSkills.Add(item);
                }

                _heroSkills[i].gameObject.SetActive(true);
                _heroSkills[i].Show(skills[i], showSelect, selectCallback, true);
            }

            for (int i = skills.Count; i < _heroSkills.Count; i++)
            {
                _heroSkills[i].gameObject.SetActive(false);
            }

            _skillScalePanel._heightShow = 30 + (int)_heroSkills[0].rectTransform.sizeDelta.y * _heroSkills.Count;
            _skillScalePanel.ReSetPanel();
        }
    }

    public void Hide()
    {
        Utility.SetActive(gameObject, false);
    }
}
