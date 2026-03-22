using UnityEngine;
using UnityEngine.UI;
using System.Collections;

public class UITeamTacticFPSProperty : MonoBehaviour
{
    protected EMTeamMember _teamMember;

    public UITeamMemberItemBaseinfo _baseInfo;
    public UITeamMemberItemAttribute _attribute;

    public void Show(EMTeamMember teammember)
    {
        _teamMember = teammember;
        _baseInfo.Show(_teamMember);
        _attribute.Show(_teamMember);
    }
}
