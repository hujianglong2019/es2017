using UnityEngine;
using System.Collections;

public class UICommunicationTradeSkill : MonoBehaviour
{
    public UITeamTacticsDevelopHereIcon _skillIcon;
    public GameObject _add, _delete; 

    public void Show(EMTeamMember.MemberSkillItem skillItem, bool up, bool add)
    {
        Utility.SetActive(gameObject, true);

        if(add)
        {
            Utility.SetActive(_add, true);
            Utility.SetActive(_skillIcon.gameObject, false);
        }
        else
        {
            Utility.SetActive(_add, false);
            Utility.SetActive(_skillIcon.gameObject, true);

            _skillIcon.Show(skillItem);
            Utility.SetActive(_delete, !up);
        }
    }
}
