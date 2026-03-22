using UnityEngine;
using System.Collections;

public class UIHeroBanPickSelectSkill : MonoBehaviour
{
    public UIHeroSkillItem _skillInfo;
    public GameObject _selectBtn;

	public void Show(EMTeamMember.MemberSkill skill)
    {
        Utility.SetActive(gameObject, true);

        _skillInfo.Show(skill);

        Utility.SetActive(_selectBtn, UIHeroBanPick.BPManagerInstance.state == UIHeroBanPick.BPState.Finish);
    }

    public void Hide()
    {
        Utility.SetActive(gameObject, false);
    }
}
